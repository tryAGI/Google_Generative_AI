using System.Buffers;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Google.Gemini.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task EditImageTo_BorrowedInput_SendsExactInlineData()
    {
        // Not a multiple of 3 and larger than the 48 KiB encode chunk, so
        // the streamed base64 spans chunks and ends with padding. The input
        // is a segment of a larger rented-style buffer, as a lease would
        // hand it over.
        var backing = new byte[200_011];
        for (var i = 0; i < backing.Length; i++)
        {
            backing[i] = (byte)(i * 17 % 241);
        }

        ReadOnlyMemory<byte> image = backing.AsMemory(7, 150_001);
        var payload = new byte[] { 1, 2, 3, 4, 5 };
        string? requestedBody = null;
        long? requestedLength = null;
        using var transport = new HttpClient(new SinkStubHandler(async request =>
        {
            requestedLength = request.Content!.Headers.ContentLength;
            requestedBody = await request.Content.ReadAsStringAsync();
            return ChunkedJsonResponse(
                $$$"""{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"image/jpeg","data":"{{{Convert.ToBase64String(payload)}}}"}}]}}]}""",
                chunkSize: 1024);
        }));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.EditImageToAsync("make it blue", image, destination);

        Assert.AreEqual(payload.Length, result.BytesWritten);
        CollectionAssert.AreEqual(payload, destination.WrittenSpan.ToArray());
        Assert.IsNotNull(requestedBody);
        Assert.AreEqual(Encoding.UTF8.GetByteCount(requestedBody), requestedLength);
        using var document = JsonDocument.Parse(requestedBody);
        var parts = document.RootElement
            .GetProperty("contents")[0]
            .GetProperty("parts");
        Assert.AreEqual("make it blue", parts[0].GetProperty("text").GetString());
        var inlineData = parts[1].GetProperty("inlineData");
        Assert.AreEqual("image/png", inlineData.GetProperty("mimeType").GetString());
        CollectionAssert.AreEqual(
            image.ToArray(),
            Convert.FromBase64String(inlineData.GetProperty("data").GetString()!));
    }

    [TestMethod]
    public async Task GenerateImageWithReferencesTo_BorrowedInputs_SendExactInlineDataInOrder()
    {
        var first = new byte[1_000];
        var second = new byte[999];
        for (var i = 0; i < first.Length; i++)
        {
            first[i] = (byte)(i % 251);
        }

        for (var i = 0; i < second.Length; i++)
        {
            second[i] = (byte)(255 - i % 251);
        }

        string? requestedBody = null;
        using var transport = new HttpClient(new SinkStubHandler(async request =>
        {
            requestedBody = await request.Content!.ReadAsStringAsync();
            return ChunkedJsonResponse(
                """{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"image/png","data":"AQID"}}]}}]}""",
                chunkSize: 1024);
        }));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var result = await client.GenerateImageWithReferencesToAsync(
            "combine",
            [(first, "image/png"), (second, "image/jpeg")],
            destination);

        Assert.AreEqual(3, result.BytesWritten);
        Assert.IsNotNull(requestedBody);
        using var document = JsonDocument.Parse(requestedBody);
        var parts = document.RootElement
            .GetProperty("contents")[0]
            .GetProperty("parts");
        CollectionAssert.AreEqual(
            first,
            Convert.FromBase64String(
                parts[1].GetProperty("inlineData").GetProperty("data").GetString()!));
        CollectionAssert.AreEqual(
            second,
            Convert.FromBase64String(
                parts[2].GetProperty("inlineData").GetProperty("data").GetString()!));
        Assert.AreEqual(
            "image/jpeg",
            parts[2].GetProperty("inlineData").GetProperty("mimeType").GetString());
    }

    [TestMethod]
    public async Task Transcribe_BorrowedInput_SendsExactInlineDataAndReturnsText()
    {
        var audio = new byte[5_001];
        for (var i = 0; i < audio.Length; i++)
        {
            audio[i] = (byte)(i * 13 % 239);
        }

        string? requestedBody = null;
        using var transport = new HttpClient(new SinkStubHandler(async request =>
        {
            requestedBody = await request.Content!.ReadAsStringAsync();
            return ChunkedJsonResponse(
                """{"candidates":[{"content":{"parts":[{"text":"hello world"}]}}]}""",
                chunkSize: 64);
        }));
        using var client = new GeminiClient("test-key", transport);

        var text = await client.TranscribeAsync(
            audio.AsMemory(), "audio/wav");

        Assert.AreEqual("hello world", text);
        Assert.IsNotNull(requestedBody);
        using var document = JsonDocument.Parse(requestedBody);
        var inlineData = document.RootElement
            .GetProperty("contents")[0]
            .GetProperty("parts")[0]
            .GetProperty("inlineData");
        Assert.AreEqual("audio/wav", inlineData.GetProperty("mimeType").GetString());
        CollectionAssert.AreEqual(
            audio,
            Convert.FromBase64String(inlineData.GetProperty("data").GetString()!));
    }

    [TestMethod]
    public async Task EditImageTo_BorrowedInput_ErrorResponse_ThrowsApiException()
    {
        using var transport = new HttpClient(new SinkStubHandler(async request =>
        {
            _ = await request.Content!.ReadAsStringAsync();
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("""{"error":"bad image"}"""),
            };
        }));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        var exception = await Assert.ThrowsExactlyAsync<ApiException>(() =>
            client.EditImageToAsync(
                "make it blue", new byte[] { 9, 9, 9 }.AsMemory(), destination));

        Assert.AreEqual(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.AreEqual(0, destination.WrittenCount);
    }

    [TestMethod]
    public async Task EditImageTo_BorrowedInput_AllocationGuard_OneMiB()
    {
        var image = new byte[1024 * 1024];
        for (var i = 0; i < image.Length; i++)
        {
            image[i] = (byte)(i % 251);
        }

        long receivedBytes = 0;
        using var transport = new HttpClient(new SinkStubHandler(async request =>
        {
            // Consume the body the way a socket transport would:
            // CopyToAsync serializes the content straight into the stream.
            // (ReadAsStreamAsync would buffer the whole body first, which
            // is exactly the copy this guard exists to catch.)
            await request.Content!.CopyToAsync(new CountingStream(
                count => receivedBytes += count));

            return ChunkedJsonResponse(
                """{"candidates":[{"content":{"parts":[{"inlineData":{"mimeType":"image/png","data":"AQID"}}]}}]}""",
                chunkSize: 1024);
        }));
        using var client = new GeminiClient("test-key", transport);
        var destination = new ArrayBufferWriter<byte>();

        // Warm up JIT, pools and the serializer, then measure steady state.
        for (var i = 0; i < 3; i++)
        {
            destination.Clear();
            await client.EditImageToAsync("warm", image.AsMemory(), destination);
        }

        const int iterations = 10;
        var before = GC.GetTotalAllocatedBytes(precise: true);
        for (var i = 0; i < iterations; i++)
        {
            destination.Clear();
            await client.EditImageToAsync("warm", image.AsMemory(), destination);
        }

        var allocatedPerOp = (GC.GetTotalAllocatedBytes(precise: true) - before) / iterations;
        Console.WriteLine(
            $"EditImageTo borrowed 1 MiB input: {allocatedPerOp} B/op, " +
            $"body bytes per op: {receivedBytes / (iterations + 3)}");
        // The old path materialized a ~1.4 MB base64 string plus the whole
        // JSON body string and its UTF-8 copy; the borrowed path must stay
        // far below the payload size.
        Assert.IsLessThan(64 * 1024, allocatedPerOp);
    }

    private sealed class CountingStream(Action<long> onWrite) : Stream
    {
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
            => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count)
            => onWrite(count);

        public override void Write(ReadOnlySpan<byte> buffer)
            => onWrite(buffer.Length);

        public override ValueTask WriteAsync(
            ReadOnlyMemory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            onWrite(buffer.Length);
            return ValueTask.CompletedTask;
        }
    }
}
