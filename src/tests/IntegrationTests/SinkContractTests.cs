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
