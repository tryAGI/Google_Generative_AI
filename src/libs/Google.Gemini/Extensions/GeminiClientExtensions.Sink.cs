using System.Buffers;
using System.Text;
using System.Text.Json;

namespace Google.Gemini;

/// <summary>
/// Metadata of an inline-data payload that was written to a caller-provided
/// <see cref="IBufferWriter{T}"/> instead of being materialized as a
/// <see cref="byte"/> array by the SDK.
/// </summary>
public record GeminiInlineDataResult
{
    /// <summary>Number of payload bytes written to the destination.</summary>
    public long BytesWritten { get; init; }

    /// <summary>MIME type of the payload (the last inline-data part wins).</summary>
    public string? MimeType { get; init; }

    /// <summary>Concatenated text parts of the response, if any.</summary>
    public string? TextResponse { get; init; }

    /// <summary>The model version reported by the server, or the requested model id.</summary>
    public string? ModelId { get; init; }

    /// <summary>Whether any payload bytes were written.</summary>
    public bool HasData => BytesWritten > 0;
}

public sealed partial class GeminiClient
{
    private static readonly EndPointSecurityRequirement[] s_generateContentToSecurityRequirements =
    [
        new EndPointSecurityRequirement
        {
            Authorizations =
            [
                new EndPointAuthorizationRequirement
                {
                    Type = "ApiKey",
                    SchemeId = "ApikeyKey",
                    Location = "Query",
                    Name = "key",
                    FriendlyName = "ApiKeyInQuery",
                },
            ],
        },
    ];

    /// <summary>
    /// Calls <c>models/{modelsId}:generateContent</c> and writes every
    /// <c>inlineData.data</c> payload of the response, base64-decoded, directly
    /// into <paramref name="destination"/> in response order.
    /// </summary>
    /// <remarks>
    /// Unlike <see cref="ModelsGenerateContentAsync(string, GenerateContentRequest, AutoSDKRequestOptions, CancellationToken)"/>,
    /// the response is never deserialized into a model, so no payload
    /// <see cref="byte"/> array is allocated by the SDK: the JSON body is scanned
    /// incrementally from the response stream with a rented read buffer and each
    /// base64 quantum is decoded straight into a span obtained from
    /// <paramref name="destination"/>. Only small metadata (MIME type, model
    /// version, text parts) is materialized as strings.
    /// The request itself is serialized exactly like the generated method
    /// (including any inline input media already held by
    /// <paramref name="request"/>), and the same authorization, client/request
    /// headers and query parameters, timeout, hooks and
    /// <c>Prepare*</c>/<c>Process*</c> partial methods apply. Automatic retries
    /// do not: once payload bytes may have reached the destination a retry could
    /// duplicate them, so this method always makes a single attempt and the
    /// caller retries the whole call with a fresh destination if needed.
    /// If the call fails after some payload was decoded, the destination may
    /// already contain a partial payload.
    /// </remarks>
    /// <param name="modelsId">The model id, without the <c>models/</c> prefix.</param>
    /// <param name="request">The generate-content request.</param>
    /// <param name="destination">Receives the decoded inline-data payload bytes.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout. Retry options are ignored, see remarks.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <returns>Payload metadata; <see cref="GeminiInlineDataResult.BytesWritten"/> is 0 when the response carries no inline data.</returns>
    /// <exception cref="ApiException">The server returned a non-success status code.</exception>
    /// <exception cref="InvalidDataException">The response body is not well-formed JSON or its inline data is not valid base64.</exception>
    public Task<GeminiInlineDataResult> ModelsGenerateContentToAsync(
        string modelsId,
        GenerateContentRequest request,
        IBufferWriter<byte> destination,
        AutoSDKRequestOptions? requestOptions = default,
        CancellationToken cancellationToken = default)
        => ModelsGenerateContentToCoreAsync(
            modelsId,
            request,
            destination,
            onChunkWritten: null,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Calls <c>models/{modelsId}:generateContent</c> and writes every
    /// <c>inlineData.data</c> payload of the response, base64-decoded, directly
    /// into <paramref name="destination"/> in response order, reporting each
    /// written chunk to <paramref name="onChunkWritten"/> as soon as it has
    /// been advanced into the destination.
    /// </summary>
    /// <remarks>
    /// Same allocation, retry and partial-write semantics as
    /// <see cref="ModelsGenerateContentToAsync(string, GenerateContentRequest, IBufferWriter{byte}, AutoSDKRequestOptions, CancellationToken)"/>,
    /// plus incremental delivery: <paramref name="onChunkWritten"/> is invoked
    /// after payload bytes have been advanced into
    /// <paramref name="destination"/> and is awaited before any further
    /// response bytes are read or decoded, so it also applies backpressure.
    /// Invocations are strictly sequential, never concurrent, and in write
    /// order. The first argument is the total number of payload bytes advanced
    /// into the destination so far (including this chunk), the second is the
    /// number of bytes advanced since the previous invocation, and the third
    /// is the effective cancellation token (the caller's token, linked with
    /// any request timeout). The new bytes are therefore exactly the
    /// destination-owned range
    /// <c>[totalBytesWritten - chunkBytes, totalBytesWritten)</c>: a caller
    /// that owns the destination buffer (for example a rented lease exposed as
    /// an <see cref="IBufferWriter{T}"/>) can deliver that range incrementally
    /// without the SDK copying it, and the SDK never overwrites bytes it has
    /// already advanced. Consecutive internal advances that happen before the
    /// callback can run may be reported as one invocation whose chunk is their
    /// sum; the reported ranges are always contiguous and together cover
    /// exactly the bytes advanced so far. The callback is never invoked with a
    /// zero chunk, and never invoked at all when the response carries no
    /// inline data.
    /// If the callback throws, the operation aborts with that exception: the
    /// chunk it was reporting stays advanced in the destination, no further
    /// bytes are read or written, and the callback is not invoked again. If
    /// the call itself fails (non-success status, malformed JSON or base64,
    /// transport error, cancellation) after some chunks were reported, those
    /// chunks stay in the destination and the destination may additionally
    /// contain advanced bytes beyond the last reported total; as with the
    /// overload without a callback, the caller should discard the partial
    /// payload when this method throws. Cancellation is observed between
    /// chunks and while reading the response; the callback receives the
    /// effective token and should observe it while it runs.
    /// </remarks>
    /// <param name="modelsId">The model id, without the <c>models/</c> prefix.</param>
    /// <param name="request">The generate-content request.</param>
    /// <param name="destination">Receives the decoded inline-data payload bytes.</param>
    /// <param name="onChunkWritten">
    /// Invoked and awaited after each chunk is advanced into
    /// <paramref name="destination"/>, with
    /// <c>(totalBytesWritten, chunkBytes, cancellationToken)</c>.
    /// </param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout. Retry options are ignored, see remarks.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <returns>Payload metadata; <see cref="GeminiInlineDataResult.BytesWritten"/> is 0 when the response carries no inline data.</returns>
    /// <exception cref="ApiException">The server returned a non-success status code.</exception>
    /// <exception cref="InvalidDataException">The response body is not well-formed JSON or its inline data is not valid base64.</exception>
    public Task<GeminiInlineDataResult> ModelsGenerateContentToAsync(
        string modelsId,
        GenerateContentRequest request,
        IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask> onChunkWritten,
        AutoSDKRequestOptions? requestOptions = default,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(onChunkWritten);

        return ModelsGenerateContentToCoreAsync(
            modelsId,
            request,
            destination,
            onChunkWritten,
            requestOptions,
            cancellationToken);
    }

    internal async Task<GeminiInlineDataResult> ModelsGenerateContentToCoreAsync(
        string modelsId,
        GenerateContentRequest request,
        IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask>? onChunkWritten,
        AutoSDKRequestOptions? requestOptions,
        CancellationToken cancellationToken,
        IReadOnlyList<ReadOnlyMemory<byte>>? borrowedInlineData = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelsId);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(destination);

        PrepareArguments(client: HttpClient);
        PrepareModelsGenerateContentArguments(
            httpClient: HttpClient,
            modelsId: ref modelsId,
            request: request);

        var authorizations = EndPointSecurityResolver.ResolveAuthorizations(
            availableAuthorizations: Authorizations,
            securityRequirements: s_generateContentToSecurityRequirements,
            operationName: nameof(ModelsGenerateContentToAsync));

        using var timeoutCancellationTokenSource = AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
            clientOptions: Options,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken);
        var effectiveCancellationToken = timeoutCancellationTokenSource?.Token ?? cancellationToken;

        var pathBuilder = new PathBuilder(
            path: $"/models/{modelsId}:generateContent",
            baseUri: HttpClient.BaseAddress);
        foreach (var authorization in authorizations)
        {
            if (authorization.Type == "ApiKey" &&
                authorization.Location == "Query")
            {
                pathBuilder = pathBuilder.AddRequiredParameter(authorization.Name, authorization.Value);
            }
        }

        var path = AutoSDKRequestOptionsSupport.AppendQueryParameters(
            path: pathBuilder.ToString(),
            clientParameters: Options.QueryParameters,
            requestParameters: requestOptions?.QueryParameters);

        using var httpRequest = new HttpRequestMessage(
            method: HttpMethod.Post,
            requestUri: new Uri(path, UriKind.RelativeOrAbsolute))
        {
            Version = System.Net.HttpVersion.Version11,
            VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
            // With borrowed inline data the request is a skeleton whose
            // inline-data values are empty placeholders; the borrowed
            // memory is spliced in as streamed base64 instead of the whole
            // body (and its base64 text) being materialized as a string.
            Content = borrowedInlineData is null
                ? new StringContent(
                    content: request.ToJson(JsonSerializerContext),
                    encoding: Encoding.UTF8,
                    mediaType: "application/json")
                : new BorrowedBase64JsonContent(
                    skeleton: JsonSerializer.SerializeToUtf8Bytes(
                        request, typeof(GenerateContentRequest), JsonSerializerContext),
                    placeholder: "\"data\":\"\"",
                    inputs: borrowedInlineData,
                    prefixes: borrowedInlineData
                        .Select(static _ => "\"data\":\""u8.ToArray())
                        .ToList(),
                    suffix: "\""u8.ToArray()),
        };
        AutoSDKRequestOptionsSupport.ApplyHeaders(
            request: httpRequest,
            clientHeaders: Options.Headers,
            requestHeaders: requestOptions?.Headers);
        PrepareRequest(
            client: HttpClient,
            request: httpRequest);
        PrepareModelsGenerateContentRequest(
            httpClient: HttpClient,
            httpRequestMessage: httpRequest,
            modelsId: modelsId,
            request: request);

        AutoSDKHookContext HookContext(HttpResponseMessage? response, Exception? exception, string retryReason) =>
            AutoSDKRequestOptionsSupport.CreateHookContext(
                operationId: "ModelsGenerateContent",
                methodName: nameof(ModelsGenerateContentToAsync),
                pathTemplate: "/models/{modelsId}:generateContent",
                httpMethod: "POST",
                baseUri: BaseUri,
                request: httpRequest,
                response: response,
                exception: exception,
                clientOptions: Options,
                requestOptions: requestOptions,
                attempt: 1,
                maxAttempts: 1,
                willRetry: false,
                retryDelay: null,
                retryReason: retryReason,
                cancellationToken: effectiveCancellationToken);

        await AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
            clientOptions: Options,
            context: HookContext(response: null, exception: null, retryReason: string.Empty)).ConfigureAwait(false);

        HttpResponseMessage httpResponse;
        try
        {
            httpResponse = await HttpClient.SendAsync(
                request: httpRequest,
                completionOption: HttpCompletionOption.ResponseHeadersRead,
                cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
        }
#pragma warning disable CA1031 // The hook must observe every send failure; the original exception is rethrown.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                clientOptions: Options,
                context: HookContext(response: null, exception: exception, retryReason: "exception")).ConfigureAwait(false);
            throw;
        }

        using (httpResponse)
        {
            ProcessResponse(
                client: HttpClient,
                response: httpResponse);
            ProcessModelsGenerateContentResponse(
                httpClient: HttpClient,
                httpResponseMessage: httpResponse);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorBody = httpResponse.Content is null
                    ? null
                    : await httpResponse.Content.ReadAsStringAsync(effectiveCancellationToken).ConfigureAwait(false);
                await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                    clientOptions: Options,
                    context: HookContext(response: httpResponse, exception: null, retryReason: string.Empty)).ConfigureAwait(false);
                throw ApiException.Create(
                    statusCode: httpResponse.StatusCode,
                    message: errorBody is { Length: > 0 } ? errorBody : httpResponse.ReasonPhrase ?? string.Empty,
                    innerException: null,
                    responseBody: errorBody,
                    responseHeaders: httpResponse.Headers.ToDictionary(
                        h => h.Key,
                        h => h.Value));
            }

            await AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                clientOptions: Options,
                context: HookContext(response: httpResponse, exception: null, retryReason: string.Empty)).ConfigureAwait(false);

            var scanner = new InlineDataJsonScanner(onChunkWritten is not null);
            if (httpResponse.Content is not null)
            {
                var stream = await httpResponse.Content.ReadAsStreamAsync(effectiveCancellationToken).ConfigureAwait(false);
                await using (stream.ConfigureAwait(false))
                {
                    var buffer = ArrayPool<byte>.Shared.Rent(64 * 1024);
                    try
                    {
                        int read;
                        while ((read = await stream.ReadAsync(
                            buffer.AsMemory(),
                            effectiveCancellationToken).ConfigureAwait(false)) > 0)
                        {
                            // Process pauses after a chunk has been advanced
                            // into the destination so the callback can be
                            // awaited before more of the response is decoded.
                            var offset = 0;
                            while (offset < read)
                            {
                                effectiveCancellationToken.ThrowIfCancellationRequested();
                                offset += scanner.Process(
                                    buffer.AsSpan(offset, read - offset),
                                    destination);
                                if (onChunkWritten is not null)
                                {
                                    await scanner.DeliverPendingChunkAsync(
                                        onChunkWritten,
                                        effectiveCancellationToken).ConfigureAwait(false);
                                }
                            }
                        }
                    }
                    finally
                    {
                        ArrayPool<byte>.Shared.Return(buffer);
                    }
                }
            }

            scanner.Complete();
            return new GeminiInlineDataResult
            {
                BytesWritten = scanner.BytesWritten,
                MimeType = scanner.MimeType,
                TextResponse = scanner.TextResponse,
                ModelId = scanner.ModelId ?? modelsId,
            };
        }
    }

    /// <summary>
    /// Incremental JSON scanner that extracts <c>inlineData.data</c> payloads
    /// without ever buffering a whole string token: base64 characters are
    /// decoded quantum by quantum into the destination as they arrive, so the
    /// memory used is independent of the payload size. Only property names and
    /// small metadata strings are captured, as raw UTF-8, and unescaped when
    /// the string closes.
    /// </summary>
    private sealed class InlineDataJsonScanner(bool reportChunks)
    {
        private enum CaptureKind
        {
            None,
            PropertyName,
            Data,
            MimeType,
            ModelId,
            Text,
        }

        private sealed class Frame
        {
            public bool IsObject { get; init; }
            public bool IsInlineData { get; init; }
            public string? Property { get; set; }
            public bool ExpectingValue { get; set; }
        }

        private readonly List<Frame> _frames = [];
        private readonly List<byte> _capture = [];
        private readonly StringBuilder _text = new();
        private CaptureKind _captureKind = CaptureKind.None;
        private bool _inString;
        private bool _escaped;
        private bool _inPrimitive;
        private bool _sawAnyToken;

        private readonly int[] _quantum = new int[4];
        private int _quantumCount;
        private int _quantumPadding;

        public long BytesWritten { get; private set; }

        // Bytes advanced into the destination, and how many of them the
        // chunk callback has already been told about. BytesWritten counts
        // decoded bytes, including ones still buffered in the output cursor
        // and not yet advanced.
        private long _advancedBytes;
        private long _reportedBytes;
        public string? MimeType { get; private set; }
        public string? ModelId { get; private set; }
        public string? TextResponse => _text.Length > 0 ? _text.ToString() : null;

        private ref struct OutputCursor(InlineDataJsonScanner scanner, IBufferWriter<byte> writer)
        {
            private Span<byte> _span;
            private int _written;

            public void WriteByte(byte value)
            {
                if (_written == _span.Length)
                {
                    Flush();
                    _span = writer.GetSpan(16 * 1024);
                    if (_span.IsEmpty)
                    {
                        throw new InvalidOperationException("The destination IBufferWriter returned an empty span.");
                    }
                }

                _span[_written++] = value;
            }

            public void Flush()
            {
                if (_written > 0)
                {
                    var count = _written;
                    _written = 0;
                    _span = default;
                    writer.Advance(count);
                    scanner._advancedBytes += count;
                }
                else
                {
                    _span = default;
                }
            }
        }

        /// <summary>
        /// Processes <paramref name="chunk"/> and returns how many bytes were
        /// consumed. When chunk reporting is on, processing pauses as soon as
        /// payload bytes have been advanced into the destination (the buffered
        /// remainder is flushed first), so the caller can await the chunk
        /// callback before the rest of the chunk is decoded; the caller then
        /// resumes with the unconsumed remainder. Always consumes at least one
        /// byte of a non-empty chunk.
        /// </summary>
        public int Process(ReadOnlySpan<byte> chunk, IBufferWriter<byte> destination)
        {
            var output = new OutputCursor(this, destination);
            try
            {
                for (var i = 0; i < chunk.Length; i++)
                {
                    ProcessByte(chunk[i], ref output);
                    if (reportChunks && _advancedBytes > _reportedBytes)
                    {
                        return i + 1;
                    }
                }

                return chunk.Length;
            }
            finally
            {
                output.Flush();
            }
        }

        /// <summary>
        /// Reports the bytes advanced since the previous invocation, if any,
        /// and awaits the callback. The reported total only moves after the
        /// callback completes, so a throwing callback leaves the chunk
        /// reported-to-the-caller but not marked as delivered.
        /// </summary>
        public async ValueTask DeliverPendingChunkAsync(
            Func<long, int, CancellationToken, ValueTask> onChunkWritten,
            CancellationToken cancellationToken)
        {
            var chunkBytes = _advancedBytes - _reportedBytes;
            if (chunkBytes <= 0)
            {
                return;
            }

            await onChunkWritten(
                _advancedBytes,
                checked((int)chunkBytes),
                cancellationToken).ConfigureAwait(false);
            _reportedBytes = _advancedBytes;
        }

        public void Complete()
        {
            if (!_sawAnyToken)
            {
                return;
            }

            if (_inString || _frames.Count > 0)
            {
                throw new InvalidDataException("The generateContent response ended in the middle of a JSON value.");
            }
        }

        private void ProcessByte(byte current, ref OutputCursor output)
        {
            if (_inString)
            {
                ProcessStringByte(current, ref output);
                return;
            }

            if (_inPrimitive)
            {
                if (current is (byte)',' or (byte)'}' or (byte)']' ||
                    current is (byte)' ' or (byte)'\t' or (byte)'\n' or (byte)'\r')
                {
                    _inPrimitive = false;
                    CompleteValue();
                    // Fall through and process the delimiter itself.
                }
                else
                {
                    return;
                }
            }

            switch (current)
            {
                case (byte)' ' or (byte)'\t' or (byte)'\n' or (byte)'\r':
                    break;
                case (byte)'{':
                    _sawAnyToken = true;
                    _frames.Add(new Frame
                    {
                        IsObject = true,
                        IsInlineData = _frames.Count > 0 &&
                                       _frames[^1].IsObject &&
                                       _frames[^1].ExpectingValue &&
                                       _frames[^1].Property == "inlineData",
                    });
                    break;
                case (byte)'[':
                    _sawAnyToken = true;
                    _frames.Add(new Frame { IsObject = false });
                    break;
                case (byte)'}':
                    PopFrame(isObject: true);
                    break;
                case (byte)']':
                    PopFrame(isObject: false);
                    break;
                case (byte)':':
                    if (_frames.Count > 0 && _frames[^1].IsObject)
                    {
                        _frames[^1].ExpectingValue = true;
                    }

                    break;
                case (byte)',':
                    if (_frames.Count > 0 && _frames[^1].IsObject)
                    {
                        _frames[^1].Property = null;
                        _frames[^1].ExpectingValue = false;
                    }

                    break;
                case (byte)'"':
                    _sawAnyToken = true;
                    _inString = true;
                    _escaped = false;
                    _capture.Clear();
                    _captureKind = ClassifyString();
                    break;
                default:
                    // Number, true, false or null: skip until a delimiter.
                    _sawAnyToken = true;
                    _inPrimitive = true;
                    break;
            }
        }

        private CaptureKind ClassifyString()
        {
            if (_frames.Count == 0 || !_frames[^1].IsObject)
            {
                return CaptureKind.None;
            }

            var frame = _frames[^1];
            if (!frame.ExpectingValue)
            {
                return CaptureKind.PropertyName;
            }

            return frame.Property switch
            {
                "data" when frame.IsInlineData => CaptureKind.Data,
                "mimeType" when frame.IsInlineData => CaptureKind.MimeType,
                "modelVersion" => CaptureKind.ModelId,
                "text" when !frame.IsInlineData => CaptureKind.Text,
                _ => CaptureKind.None,
            };
        }

        private void ProcessStringByte(byte current, ref OutputCursor output)
        {
            if (_escaped)
            {
                _escaped = false;
                if (_captureKind == CaptureKind.Data)
                {
                    // Base64 needs no JSON escapes; feed the escaped character
                    // itself (for example "\/" decodes to '/').
                    FeedBase64(current, ref output);
                }
                else if (_captureKind != CaptureKind.None)
                {
                    _capture.Add((byte)'\\');
                    _capture.Add(current);
                }

                return;
            }

            switch (current)
            {
                case (byte)'\\':
                    _escaped = true;
                    break;
                case (byte)'"':
                    _inString = false;
                    CompleteString(ref output);
                    break;
                default:
                    if (_captureKind == CaptureKind.Data)
                    {
                        FeedBase64(current, ref output);
                    }
                    else if (_captureKind != CaptureKind.None)
                    {
                        _capture.Add(current);
                    }

                    break;
            }
        }

        private void CompleteString(ref OutputCursor output)
        {
            switch (_captureKind)
            {
                case CaptureKind.PropertyName:
                    if (_frames.Count > 0)
                    {
                        _frames[^1].Property = DecodeCapture();
                    }

                    break;
                case CaptureKind.Data:
                    FlushQuantum(ref output);
                    CompleteValue();
                    break;
                case CaptureKind.MimeType:
                    MimeType = DecodeCapture();
                    CompleteValue();
                    break;
                case CaptureKind.ModelId:
                    ModelId = DecodeCapture();
                    CompleteValue();
                    break;
                case CaptureKind.Text:
                    _text.Append(DecodeCapture());
                    CompleteValue();
                    break;
                default:
                    CompleteValue();
                    break;
            }

            _captureKind = CaptureKind.None;
            _capture.Clear();
        }

        private string DecodeCapture()
        {
            // Re-quote the raw captured bytes and let Utf8JsonReader unescape.
            var quoted = new byte[_capture.Count + 2];
            quoted[0] = (byte)'"';
            _capture.CopyTo(quoted, 1);
            quoted[^1] = (byte)'"';
            var reader = new Utf8JsonReader(quoted);
            return reader.Read() ? reader.GetString() ?? string.Empty : string.Empty;
        }

        private void PopFrame(bool isObject)
        {
            if (_frames.Count == 0 || _frames[^1].IsObject != isObject)
            {
                throw new InvalidDataException("The generateContent response is not well-formed JSON.");
            }

            _frames.RemoveAt(_frames.Count - 1);
            CompleteValue();
        }

        private void CompleteValue()
        {
            if (_frames.Count > 0 && _frames[^1].IsObject)
            {
                _frames[^1].Property = null;
                _frames[^1].ExpectingValue = false;
            }
        }

        private void FeedBase64(byte current, ref OutputCursor output)
        {
            if (current is (byte)' ' or (byte)'\t' or (byte)'\n' or (byte)'\r')
            {
                return;
            }

            if (current == (byte)'=')
            {
                if (_quantumCount < 2)
                {
                    throw new InvalidDataException("Inline data base64 has invalid padding.");
                }

                _quantum[_quantumCount++] = 0;
                _quantumPadding++;
            }
            else
            {
                if (_quantumPadding > 0)
                {
                    throw new InvalidDataException("Inline data base64 continues after padding.");
                }

                _quantum[_quantumCount++] = current switch
                {
                    >= (byte)'A' and <= (byte)'Z' => current - (byte)'A',
                    >= (byte)'a' and <= (byte)'z' => current - (byte)'a' + 26,
                    >= (byte)'0' and <= (byte)'9' => current - (byte)'0' + 52,
                    (byte)'+' => 62,
                    (byte)'/' => 63,
                    _ => throw new InvalidDataException(
                        $"Inline data is not valid base64: unexpected character '{(char)current}'."),
                };
            }

            if (_quantumCount == 4)
            {
                EmitQuantum(byteCount: 3 - _quantumPadding, ref output);
            }
        }

        private void FlushQuantum(ref OutputCursor output)
        {
            // Tolerate unpadded base64 at the end of the string.
            switch (_quantumCount)
            {
                case 0:
                    break;
                case 2:
                    EmitQuantum(byteCount: 1, ref output);
                    break;
                case 3:
                    EmitQuantum(byteCount: 2, ref output);
                    break;
                default:
                    throw new InvalidDataException("Inline data base64 has an incomplete final quantum.");
            }
        }

        private void EmitQuantum(int byteCount, ref OutputCursor output)
        {
            if (byteCount is < 1 or > 3)
            {
                throw new InvalidDataException("Inline data base64 has invalid padding.");
            }

            output.WriteByte((byte)((_quantum[0] << 2) | (_quantum[1] >> 4)));
            if (byteCount > 1)
            {
                output.WriteByte((byte)((_quantum[1] << 4) | (_quantum[2] >> 2)));
            }

            if (byteCount > 2)
            {
                output.WriteByte((byte)((_quantum[2] << 6) | _quantum[3]));
            }

            BytesWritten += byteCount;
            _quantumCount = 0;
            _quantumPadding = 0;
        }
    }
}
