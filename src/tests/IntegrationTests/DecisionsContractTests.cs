using System.Text.Json;
using Google.Gemini.NextGen;

namespace Google.Gemini.IntegrationTests;

public partial class Tests
{
    private const string DecisionResponseJson = """
        {"answers":{
          "urgent":{"type":"noul","noul":0.93,"confidence":0.86},
          "team":{"type":"choice","choice":"billing","probabilities":{"billing":0.9,"support":0.1},"confidence":0.8},
          "calm":{"type":"score","score":0.4,"probabilities":{"0":0.6,"1":0.4},"legend":{"0":"tense","1":"calm"},"confidence":0.2}
        }}
        """;

    [TestMethod]
    public async Task Decisions_SendsEveryModalityAndReadsEveryAnswer()
    {
        Uri? uri = null;
        string? body = null;
        using var transport = new HttpClient(new CaptureHandler(async request =>
        {
            uri = request.RequestUri;
            body = await request.Content!.ReadAsStringAsync();
            return JsonResponse(DecisionResponseJson);
        }));
        using var client = new GeminiNextGenClient("test-key", transport);

        var response = await client.Decisions.DecideAsync(
            [
                DecisionInputs.Text("A support call."),
                DecisionInputs.Image([1], ImageContentMimeType.ImageWebp, MediaResolution.UltraHigh),
                DecisionInputs.Audio([2], AudioContentMimeType.AudioWav),
                DecisionInputs.Video(new Uri("https://www.youtube.com/watch?v=test"), resolution: MediaResolution.Low),
                DecisionInputs.Pdf([3], MediaResolution.High),
            ],
            new Dictionary<string, Question>
            {
                ["urgent"] = DecisionQuestions.Noul("Is it urgent?", whenTrue: "Needs action today"),
                ["team"] = DecisionQuestions.Choice("Who owns it?", new Dictionary<string, string>
                {
                    ["billing"] = "Payments", ["support"] = "Everything else",
                }),
                ["calm"] = DecisionQuestions.Score("How calm is the voice?", "tense", "calm"),
            });

        Assert.AreEqual("/v1beta/decisions", uri?.AbsolutePath);
        using var payload = JsonDocument.Parse(body!);
        var root = payload.RootElement;
        Assert.AreEqual("gemini-decision-2", root.GetProperty("model").GetString());
        var input = root.GetProperty("input");
        CollectionAssert.AreEqual(
            new[] { "text", "image", "audio", "video", "document" },
            input.EnumerateArray().Select(x => x.GetProperty("type").GetString()).ToArray());
        Assert.AreEqual("ultra_high", input[1].GetProperty("resolution").GetString());
        Assert.AreEqual("image/webp", input[1].GetProperty("mime_type").GetString());
        Assert.AreEqual("Ag==", input[2].GetProperty("data").GetString());
        Assert.AreEqual("audio/wav", input[2].GetProperty("mime_type").GetString());
        Assert.AreEqual("https://www.youtube.com/watch?v=test", input[3].GetProperty("uri").GetString());
        Assert.AreEqual("application/pdf", input[4].GetProperty("mime_type").GetString());
        var questions = root.GetProperty("questions");
        Assert.AreEqual("noul", questions.GetProperty("urgent").GetProperty("type").GetString());
        Assert.AreEqual("Is it urgent?", questions.GetProperty("urgent").GetProperty("instructions").GetString());
        Assert.AreEqual("Needs action today", questions.GetProperty("urgent").GetProperty("criteria")
            .GetProperty("true_description").GetString());
        Assert.AreEqual("Payments", questions.GetProperty("team").GetProperty("criteria").GetProperty("billing").GetString());
        Assert.AreEqual("calm", questions.GetProperty("calm").GetProperty("criteria")[1].GetString());

        Assert.AreEqual(0.93, response.GetNoul("urgent").Noul, 1e-9);
        Assert.AreEqual("billing", response.GetChoice("team").Choice);
        Assert.AreEqual("tense", response.GetScore("calm").Legend["0"]);
        Assert.ThrowsExactly<InvalidOperationException>(() => response.GetNoul("team"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => response.GetNoul("missing"));
    }

    [TestMethod]
    public async Task Decisions_RejectsInvalidRequestsBeforeSending()
    {
        using var transport = new HttpClient(new CaptureHandler(_ => throw new AssertFailedException("No request expected.")));
        using var client = new GeminiNextGenClient("test-key", transport);
        var noul = DecisionQuestions.Noul("Is it urgent?");

        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            client.Decisions.DecideAsync("text", new Dictionary<string, Question>()));
        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            client.Decisions.DecideAsync("text", new Dictionary<string, Question> { ["bad name"] = noul }));
        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            client.Decisions.DecideAsync([], new Dictionary<string, Question> { ["ok"] = noul }));
        Assert.ThrowsExactly<ArgumentException>(() => DecisionQuestions.Score("Rate it.", "only"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DecisionInputs.Pdf([1], MediaResolution.UltraHigh));
        Assert.ThrowsExactly<ArgumentException>(() => DecisionInputs.Audio([], AudioContentMimeType.AudioWav));
    }

    [TestMethod]
    public async Task Decisions_FromFile_ChoosesTypeFromExtension()
    {
        var directory = Directory.CreateTempSubdirectory("gemini-decisions");
        try
        {
            async Task<DecisionInputContent> Load(string name)
            {
                var path = Path.Combine(directory.FullName, name);
                await System.IO.File.WriteAllBytesAsync(path, [1, 2, 3]);
                return await DecisionInputs.FromFileAsync(path);
            }

            Assert.AreEqual(ImageContentMimeType.ImageJpeg, (await Load("a.JPG")).Image?.MimeType);
            Assert.AreEqual(AudioContentMimeType.AudioM4a, (await Load("a.m4a")).Audio?.MimeType);
            Assert.AreEqual(VideoContentMimeType.VideoMov, (await Load("a.mov")).Video?.MimeType);
            Assert.AreEqual(DocumentContentMimeType.ApplicationPdf, (await Load("a.pdf")).Document?.MimeType);
            await Assert.ThrowsExactlyAsync<NotSupportedException>(() => Load("a.xyz"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
