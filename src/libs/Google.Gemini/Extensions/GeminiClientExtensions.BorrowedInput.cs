using System.Buffers;
using System.Buffers.Text;

namespace Google.Gemini;

/// <summary>
/// An <see cref="HttpContent"/> that streams a small JSON skeleton with
/// caller-owned (borrowed) binary inputs spliced in as base64, without
/// copying an input into a <see cref="byte"/> array or materializing the
/// whole JSON body (or its base64 text) as a string.
/// </summary>
/// <remarks>
/// The skeleton is the request serialized with each borrowed input present
/// as an empty placeholder value; every placeholder occurrence is replaced,
/// in order, by <c>prefix + base64(input) + suffix</c> written straight to
/// the transport stream in rented chunks. The content length is known up
/// front. The borrowed memory is only read while the content is being
/// serialized, is never retained or copied by this content, and
/// serialization can be repeated over the same memory (for example by a
/// fresh content instance on a retry attempt), so the caller must keep the
/// memory alive and unmodified until the whole operation, including any
/// retries, has completed.
/// </remarks>
internal sealed class BorrowedBase64JsonContent : HttpContent
{
    private const int InputChunkSize = 48 * 1024; // multiple of 3: no mid-stream padding

    private readonly byte[] _skeleton;
    private readonly IReadOnlyList<ReadOnlyMemory<byte>> _inputs;
    private readonly IReadOnlyList<byte[]> _prefixes;
    private readonly byte[] _suffix;
    private readonly (int Offset, int Length)[] _segments;
    private readonly long _length;

    public BorrowedBase64JsonContent(
        byte[] skeleton,
        string placeholder,
        IReadOnlyList<ReadOnlyMemory<byte>> inputs,
        IReadOnlyList<byte[]> prefixes,
        byte[] suffix)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentException.ThrowIfNullOrEmpty(placeholder);
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(prefixes);
        ArgumentNullException.ThrowIfNull(suffix);
        if (prefixes.Count != inputs.Count)
        {
            throw new ArgumentException(
                "One prefix is required per borrowed input.", nameof(prefixes));
        }

        _skeleton = skeleton;
        _inputs = inputs;
        _prefixes = prefixes;
        _suffix = suffix;

        var placeholderBytes = System.Text.Encoding.UTF8.GetBytes(placeholder);
        var segments = new List<(int Offset, int Length)>(inputs.Count + 1);
        var searchFrom = 0;
        for (var i = 0; i < inputs.Count; i++)
        {
            var at = skeleton.AsSpan(searchFrom).IndexOf(placeholderBytes);
            if (at < 0)
            {
                throw new InvalidOperationException(
                    $"The serialized request skeleton does not contain placeholder " +
                    $"{i + 1} of {inputs.Count} ('{placeholder}'); the borrowed " +
                    "input cannot be spliced in.");
            }

            at += searchFrom;
            segments.Add((searchFrom, at - searchFrom));
            searchFrom = at + placeholderBytes.Length;
        }

        if (skeleton.AsSpan(searchFrom).IndexOf(placeholderBytes) >= 0)
        {
            throw new InvalidOperationException(
                $"The serialized request skeleton contains more '{placeholder}' " +
                "placeholders than borrowed inputs.");
        }

        segments.Add((searchFrom, skeleton.Length - searchFrom));
        _segments = [.. segments];

        long length = 0;
        foreach (var segment in _segments)
        {
            length += segment.Length;
        }

        for (var i = 0; i < inputs.Count; i++)
        {
            // GetMaxEncodedToUtf8Length is exact for base64 (4 * ceil(n / 3)).
            length += prefixes[i].Length + suffix.Length +
                Base64.GetMaxEncodedToUtf8Length(inputs[i].Length);
        }

        _length = length;
        Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _length;
        return true;
    }

    protected override Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context)
        => SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override async Task SerializeToStreamAsync(
        Stream stream,
        System.Net.TransportContext? context,
        CancellationToken cancellationToken)
    {
        var rented = ArrayPool<byte>.Shared.Rent(InputChunkSize / 3 * 4);
        try
        {
            for (var i = 0; i < _inputs.Count; i++)
            {
                await WriteSegmentAsync(stream, _segments[i], cancellationToken).ConfigureAwait(false);
                await stream.WriteAsync(_prefixes[i], cancellationToken).ConfigureAwait(false);

                var input = _inputs[i];
                var offset = 0;
                while (offset < input.Length)
                {
                    var take = Math.Min(InputChunkSize, input.Length - offset);
                    var isFinal = offset + take == input.Length;
                    var status = Base64.EncodeToUtf8(
                        input.Span.Slice(offset, take),
                        rented,
                        out var consumed,
                        out var written,
                        isFinalBlock: isFinal);
                    if (status != OperationStatus.Done || consumed != take)
                    {
                        throw new InvalidOperationException(
                            $"Base64 encoding of a borrowed input failed with status {status}.");
                    }

                    await stream.WriteAsync(rented.AsMemory(0, written), cancellationToken)
                        .ConfigureAwait(false);
                    offset += take;
                }

                await stream.WriteAsync(_suffix, cancellationToken).ConfigureAwait(false);
            }

            await WriteSegmentAsync(stream, _segments[_inputs.Count], cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }

    private ValueTask WriteSegmentAsync(
        Stream stream,
        (int Offset, int Length) segment,
        CancellationToken cancellationToken)
        => segment.Length == 0
            ? ValueTask.CompletedTask
            : stream.WriteAsync(_skeleton.AsMemory(segment.Offset, segment.Length), cancellationToken);
}
