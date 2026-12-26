using System.Buffers;
using System.Net;
using System.Text;

namespace Google.Gemini.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task SpeakTo_WritesExactPayloadAcrossChunkBoundaries()
    {
        // Larger than the 64 KiB read buffer, and not a multiple of 3, so the
        // base64 string ends with padding and spans many stream reads.
        var payload = new byte[100_003];
        for (var i = 0; i < payload.Length; i++)
        {
            payload[i] = (byte)(i * 31 % 251);
        }

        Uri? requestedUri = null;
        string? requestedBody = null;
        using var transport = new HttpClient(new SinkStubHandler(async request =>
        {
            requestedUri = request.RequestUri;
            requestedBody = await request.Content!.ReadAsStringAsync();
            var json = $$$"""
                {"modelVersion":"gemini-tts-test","candidates":[{"content":{"parts":[{"text":"spoken"},{"inlineData":{"mimeType":"audio/L16;codec=pcm;rate=24000","data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}
                """;
            return ChunkedJsonResponse(json, chunkSize: 7);
        }));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.SpeakToAsync("Hello.", destination);

        Assert.AreEqual(payload.Length, result.BytesWritten);
        Assert.IsTrue(result.HasData);
        Assert.AreEqual("audio/L16;codec=pcm;rate=24000", result.MimeType);
        Assert.AreEqual("spoken", result.TextResponse);
        Assert.AreEqual("gemini-tts-test", result.ModelId);
        CollectionAssert.AreEqual(payload, destination.WrittenSpan.ToArray());
        Assert.IsNotNull(requestedUri);
        StringAssert.Contains(requestedUri.AbsolutePath, ":generateContent");
        StringAssert.Contains(requestedUri.Query, "key=test-key");
        StringAssert.Contains(requestedBody, "Hello.");
    }

    [TestMethod]
    public async Task GenerateImageTo_WritesExactPayload()
    {
        var payload = "fake-png-bytes"u8.ToArray();
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"data":"{{{Convert.ToBase64String(payload)}}}","mimeType":"image/png"}}]}}]}""",
                chunkSize: 3))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.GenerateImageToAsync("a cat", destination);

        Assert.AreEqual(payload.Length, result.BytesWritten);
        Assert.AreEqual("image/png", result.MimeType);
        CollectionAssert.AreEqual(payload, destination.WrittenSpan.ToArray());
    }

    [TestMethod]
    public async Task EditImageTo_WritesExactPayload()
    {
        var payload = new byte[] { 1, 2, 3, 4, 5 };
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"image/jpeg","data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}""",
                chunkSize: 1024))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.EditImageToAsync("make it blue", [9, 9, 9], destination);

        Assert.AreEqual(payload.Length, result.BytesWritten);
        Assert.AreEqual("image/jpeg", result.MimeType);
        CollectionAssert.AreEqual(payload, destination.WrittenSpan.ToArray());
    }

    [TestMethod]
    public async Task SpeakTo_ConcatenatesMultipleInlineDataParts()
    {
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                """{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"audio/wav","data":"AQID"}},{"inlineData":{"mimeType":"audio/wav","data":"BAU="}}]}}]}""",
                chunkSize: 5))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.SpeakToAsync("Hello.", destination);

        Assert.AreEqual(5, result.BytesWritten);
        CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5 }, destination.WrittenSpan.ToArray());
    }

    [TestMethod]
    public async Task SpeakTo_EmptyResponse_WritesNothing()
    {
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse("""{"candidates":[]}""", chunkSize: 4))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.SpeakToAsync("Hello.", destination);

        Assert.AreEqual(0, result.BytesWritten);
        Assert.IsFalse(result.HasData);
        Assert.AreEqual(0, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_ErrorResponse_ThrowsApiExceptionAndWritesNothing()
    {
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("""{"error":{"message":"bad request"}}""", Encoding.UTF8, "application/json"),
            })));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var exception = await Assert.ThrowsExactlyAsync<ApiException>(
            () => client.SpeakToAsync("Hello.", destination));

        Assert.AreEqual(HttpStatusCode.BadRequest, exception.StatusCode);
        StringAssert.Contains(exception.ResponseBody, "bad request");
        Assert.AreEqual(0, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_InvalidBase64_ThrowsInvalidDataException()
    {
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                """{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"audio/wav","data":"not!base64"}}]}}]}""",
                chunkSize: 1024))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        await Assert.ThrowsExactlyAsync<InvalidDataException>(
            () => client.SpeakToAsync("Hello.", destination));
    }


    [TestMethod]
    public async Task SpeakTo_Callback_ReportsChunksInOrderByteExact()
    {
        var payload = new byte[100_003];
        for (var i = 0; i < payload.Length; i++)
        {
            payload[i] = (byte)(i * 31 % 251);
        }

        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"audio/L16;codec=pcm;rate=24000","data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}""",
                chunkSize: 7))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        var chunks = new List<(long Total, int Chunk)>();
        var inCallback = false;

        var result = await client.SpeakToAsync(
            "Hello.",
            destination,
            async (totalBytesWritten, chunkBytes, cancellationToken) =>
            {
                // Invocations are sequential and awaited: no second callback
                // may start while this one runs, and no bytes beyond the
                // reported total may have been advanced yet.
                Assert.IsFalse(inCallback);
                inCallback = true;
                try
                {
                    Assert.IsGreaterThan(0, chunkBytes);
                    Assert.AreEqual(totalBytesWritten, destination.WrittenCount);
                    var previousTotal = chunks.Count == 0 ? 0 : chunks[^1].Total;
                    Assert.AreEqual(totalBytesWritten - previousTotal, chunkBytes);
                    // The new bytes are readable incrementally from the
                    // destination-owned range, without a copy by the SDK.
                    CollectionAssert.AreEqual(
                        payload.AsSpan((int)previousTotal, chunkBytes).ToArray(),
                        destination.WrittenSpan.Slice((int)previousTotal, chunkBytes).ToArray());
                    chunks.Add((totalBytesWritten, chunkBytes));
                    await Task.Yield();
                    cancellationToken.ThrowIfCancellationRequested();
                }
                finally
                {
                    inCallback = false;
                }
            });

        Assert.AreEqual(payload.Length, result.BytesWritten);
        Assert.IsGreaterThan(1, chunks.Count);
        Assert.AreEqual(payload.Length, chunks[^1].Total);
        Assert.AreEqual(payload.Length, chunks.Sum(static chunk => (long)chunk.Chunk));
        CollectionAssert.AreEqual(payload, destination.WrittenSpan.ToArray());
    }

    [TestMethod]
    public async Task GenerateImageTo_Callback_ReportsChunksByteExact()
    {
        var payload = new byte[10_001];
        for (var i = 0; i < payload.Length; i++)
        {
            payload[i] = (byte)(i % 251);
        }

        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}""",
                chunkSize: 1024))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        var totals = new List<long>();

        var result = await client.GenerateImageToAsync(
            "a cat",
            destination,
            (totalBytesWritten, chunkBytes, _) =>
            {
                Assert.AreEqual(totalBytesWritten, destination.WrittenCount);
                Assert.IsGreaterThan(0, chunkBytes);
                totals.Add(totalBytesWritten);
                return ValueTask.CompletedTask;
            });

        Assert.AreEqual(payload.Length, result.BytesWritten);
        Assert.IsGreaterThan(1, totals.Count);
        Assert.AreEqual(payload.Length, totals[^1]);
        CollectionAssert.AreEqual(payload, destination.WrittenSpan.ToArray());
    }

    [TestMethod]
    public async Task SpeakTo_Callback_EmptyResponse_NeverInvoked()
    {
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse("""{"candidates":[]}""", chunkSize: 4))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        var calls = 0;

        var result = await client.SpeakToAsync(
            "Hello.",
            destination,
            (_, _, _) =>
            {
                calls++;
                return ValueTask.CompletedTask;
            });

        Assert.AreEqual(0, result.BytesWritten);
        Assert.AreEqual(0, calls);
        Assert.AreEqual(0, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_Callback_ErrorBeforeData_NeverInvoked()
    {
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(
                    """{"error":{"message":"bad request"}}""", Encoding.UTF8, "application/json"),
            })));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        var calls = 0;

        await Assert.ThrowsExactlyAsync<ApiException>(() => client.SpeakToAsync(
            "Hello.",
            destination,
            (_, _, _) =>
            {
                calls++;
                return ValueTask.CompletedTask;
            }));

        Assert.AreEqual(0, calls);
        Assert.AreEqual(0, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_Callback_ErrorAfterPartialChunks_KeepsReportedPrefix()
    {
        var payload = new byte[10_000];
        for (var i = 0; i < payload.Length; i++)
        {
            payload[i] = (byte)(i % 251);
        }

        // Valid base64 for a while, then an invalid character: chunks before
        // the failure must already have been reported, in order.
        var data = Convert.ToBase64String(payload) + "!";
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"audio/wav","data":"{{{data}}}"}}]}}]}""",
                chunkSize: 256))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        var chunks = new List<(long Total, int Chunk)>();

        await Assert.ThrowsExactlyAsync<InvalidDataException>(() => client.SpeakToAsync(
            "Hello.",
            destination,
            (totalBytesWritten, chunkBytes, _) =>
            {
                chunks.Add((totalBytesWritten, chunkBytes));
                return ValueTask.CompletedTask;
            }));

        Assert.IsGreaterThan(1, chunks.Count);
        for (var i = 1; i < chunks.Count; i++)
        {
            Assert.IsGreaterThan(chunks[i - 1].Total, chunks[i].Total);
            Assert.AreEqual(chunks[i].Total - chunks[i - 1].Total, chunks[i].Chunk);
        }

        // The reported prefix is byte-exact; the destination may hold
        // additional unreported partial bytes, to be discarded by the caller.
        var reported = (int)chunks[^1].Total;
        CollectionAssert.AreEqual(
            payload.AsSpan(0, reported).ToArray(),
            destination.WrittenSpan.Slice(0, reported).ToArray());
        Assert.IsGreaterThanOrEqualTo(reported, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_Callback_ThrowingCallback_AbortsWithThatException()
    {
        var payload = new byte[10_000];
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"audio/wav","data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}""",
                chunkSize: 256))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        var calls = 0;
        long reportedTotal = 0;

        var exception = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => client.SpeakToAsync(
                "Hello.",
                destination,
                (totalBytesWritten, _, _) =>
                {
                    calls++;
                    reportedTotal = totalBytesWritten;
                    throw new InvalidOperationException("consumer failed");
                }));

        Assert.AreEqual("consumer failed", exception.Message);
        Assert.AreEqual(1, calls);
        // The chunk the callback was reporting stays advanced, nothing more.
        Assert.AreEqual(reportedTotal, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_Callback_Cancellation_StopsAfterCurrentChunk()
    {
        var payload = new byte[100_000];
        using var transport = new HttpClient(new SinkStubHandler(_ =>
            Task.FromResult(ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"audio/wav","data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}""",
                chunkSize: 1024))));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();
        using var cancellation = new CancellationTokenSource();
        var calls = 0;
        long reportedTotal = 0;

        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            () => client.SpeakToAsync(
                "Hello.",
                destination,
                (totalBytesWritten, _, _) =>
                {
                    calls++;
                    reportedTotal = totalBytesWritten;
                    cancellation.Cancel();
                    return ValueTask.CompletedTask;
                },
                cancellationToken: cancellation.Token));

        Assert.AreEqual(1, calls);
        Assert.AreEqual(reportedTotal, destination.WrittenCount);
    }

    [TestMethod]
    public async Task SpeakTo_Callback_NullCallback_Throws()
    {
        using var client = new GeminiClient("test-key");

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => client.SpeakToAsync(
            "Hello.",
            new ArrayBufferWriter<byte>(),
            (Func<long, int, CancellationToken, ValueTask>)null!));
    }

    private static HttpResponseMessage ChunkedJsonResponse(string json, int chunkSize)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StreamContent(new ChunkedStream(Encoding.UTF8.GetBytes(json), chunkSize)),
        };
    }

    private sealed class SinkStubHandler(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => respond(request);
    }

    /// <summary>Returns at most <c>chunkSize</c> bytes per read, to exercise incremental parsing.</summary>
    private sealed class ChunkedStream(byte[] data, int chunkSize) : Stream
    {
        private int _position;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => data.Length;

        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            var read = Math.Min(Math.Min(count, chunkSize), data.Length - _position);
            Array.Copy(data, _position, buffer, offset, read);
            _position += read;
            return read;
        }

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var read = Math.Min(Math.Min(buffer.Length, chunkSize), data.Length - _position);
            data.AsSpan(_position, read).CopyTo(buffer.Span);
            _position += read;
            return ValueTask.FromResult(read);
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
