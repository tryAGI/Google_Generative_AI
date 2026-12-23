# Recent Gemini API releases

The package contains two clients because Google currently publishes two API
contracts. `GeminiClient` covers the GenerateContent, Files, and Live APIs from
the [Discovery document](https://generativelanguage.googleapis.com/$discovery/rest?version=v1beta).
`GeminiNextGenClient` covers the [official Interactions OpenAPI
document](https://ai.google.dev/static/api/interactions.openapi.json), including
Voices, Interactions, agents, triggers, webhooks, credentials, and environments.
Both clients are generated into this package and accept the same API key.

| Release | SDK surface |
| --- | --- |
| Gemini 3.8 Flash and Flash-Lite TTS | `SpeakAsync` defaults to Flash-Lite; `SpeakAdvancedAsync` selects either model, style, voice ID or key, and audio format. The generated `SpeechConfig` and `SpeechMetadata` types cover multi-speaker turns. |
| Voice design, replication, and Extended Voice Library | `GeminiNextGenClient.Voices` supports create, list with filters and pagination, get, and delete. `CreateVoiceRequest.Store` controls persistent and stateless replication modes. |
| Gemini 3.8 Live and Live Extended Thinking | `GeminiLiveModelCatalog` and `ConnectLiveAsync` select the models and validate thinking configuration. |
| Gemini 3.8 Live Avatar | `GeminiCloudLiveClient` connects to the regional Google Cloud Live WebSocket with OAuth, configures prebuilt or custom avatars, and exposes MP4 chunks through `LiveServerContent.GetVideoChunks()`. |
| Gemini 3.8 Flash | Pass `gemini-3.8-flash` to GenerateContent or use `NextGen.Model.Gemini38Flash` with Interactions. |
| Gemini Decision 1 and 2 | `GeminiNextGenClient.Decisions` answers typed yes/no, choice, and score questions about text, images, audio, video, and PDFs. See [Decisions](#decisions). |
| Lyria 3.5 and Gemini Omni Flash | Use `GeminiNextGenClient.Interactions`. The generated Interactions models cover audio and video inputs and output controls. Model IDs remain open strings, so newly released IDs work without a package update. |
| Gemini 3.5 Transcribe and Transcribe Live | Use `Transcribe35FileAsync` or `Transcribe35Async` for unary audio and `gemini-3.5-transcribe-live` with `ConnectLiveAsync` for live audio. Generated `AudioTranscriptionConfig` exposes language, vocabulary, timestamp, diarization, and mode controls. |
| Antigravity Agent and platform events | `GeminiNextGenClient.Agents`, `.Interactions`, `.Triggers`, `.Webhooks`, `.Credentials`, and `.Environments` expose the published typed operations. |

See Google's [release notes](https://ai.google.dev/gemini-api/docs/changelog)
for model availability, restrictions, and migration notes. Model releases that
only add an ID can be used immediately because model parameters are not closed
enums.

## Example: design and use a voice

```csharp
using Google.Gemini;
using Google.Gemini.NextGen;

using var voicesClient = new GeminiNextGenClient(apiKey);
var voice = await voicesClient.Voices.CreateAsync(new CreateVoiceRequest
{
    Store = true,
    Voice = new Voice
    {
        Type = VoiceType.Prompted,
        Prompted = new PromptedVoice { Input = "A gentle, thoughtful narrator" },
    },
});

using var ttsClient = new GeminiClient(apiKey);
var audio = await ttsClient.SpeakAdvancedAsync(
    "Welcome to the story.", voiceName: voice.Id!,
    modelId: "gemini-3.8-flash-tts", style: "warm and clear");
audio.WriteWavFile("narration.wav");
```

Voice replication requires a reference recording and a separate consent
recording in `ReplicatedVoice.SourceAudio` and `ConsentAudio`. The API validates
consent during creation; the SDK forwards those fields without synthesizing
consent or storing recordings locally.

## Decisions

The [Decisions API](https://ai.google.dev/gemini-api/docs/decisions) returns
probabilities instead of prose. One request combines any mix of text, image,
audio, video, and PDF inputs with 1 to 1,000 named questions.

```csharp
using Google.Gemini.NextGen;

using var client = new GeminiNextGenClient(apiKey);
var decision = await client.Decisions.DecideAsync(
    [
        DecisionInputs.Text("Customer plan: Pro"),
        await DecisionInputs.FromFileAsync("voicemail.m4a"),
        await DecisionInputs.FromFileAsync("invoice.pdf", MediaResolution.High),
    ],
    new Dictionary<string, Question>
    {
        ["urgent"] = DecisionQuestions.Noul("Does the caller need help today?"),
        ["team"] = DecisionQuestions.Choice("Who should handle it?", new Dictionary<string, string>
        {
            ["billing"] = "Charges, refunds or invoices",
            ["technical"] = "A product fault",
        }),
        ["calm"] = DecisionQuestions.Score("How calm does the voice sound?", "Tense", "Neutral", "Calm"),
    });

if (decision.GetNoul("urgent").Noul > 0.8)
{
    Console.WriteLine(decision.GetChoice("team").Choice);
}
```

- Audio is judged directly, so questions about tone, pacing, or background sound
  need no transcript.
- `MediaResolution.UltraHigh` is for images only; video and PDFs go up to `High`.
- Use `ImageUri`, `AudioUri`, `VideoUri`, and `PdfUri` for Files API or HTTPS
  URLs. `VideoUri` also takes YouTube links.
- Decision 2 is the default. Recalibrate thresholds that were tuned on Decision 1:
  the two models distribute probabilities differently.

## Live Avatar on Google Cloud

Live Avatar uses the [Google Cloud Live API](https://docs.cloud.google.com/gemini-enterprise-agent-platform/models/live-api/configure-live-avatars),
which requires a Google Cloud project, a regional endpoint, and an OAuth 2.0
access token. It is separate from the API-key `GeminiClient.ConnectLiveAsync`
connection. Obtain the token through your server's Google Cloud credentials;
do not send it to a browser or mobile client.

```csharp
using Google.Gemini;

var setup = GeminiCloudLiveClient.CreateAvatarSetup("Ben", "Puck");
await using var session = await GeminiCloudLiveClient.ConnectAsync(
    projectId, location, accessToken, setup);

await session.SendTextAsync("Say hello to the audience.");
await using var video = File.Create("avatar.mp4");
await foreach (var message in session.ReadEventsAsync())
{
    if (message.ServerContent is not { } content)
    {
        continue;
    }

    foreach (var chunk in content.GetVideoChunks())
    {
        await video.WriteAsync(chunk.Data!);
    }

    if (content.TurnComplete is true)
    {
        break;
    }
}
```

The server returns synchronized MP4 chunks in `serverContent.modelTurn.parts`
with `video/mp4` inline data. Playback applications should process the chunks
as a stream and clear queued output when a response is interrupted. For a
custom avatar, replace `setup.AvatarConfig` with `new LiveAvatarConfig {
CustomizedAvatar = new LiveCustomizedAvatar { ImageData = imageBytes,
ImageMimeType = "png" } }`. Google restricts custom avatars to approved
customers and requires the necessary likeness and voice rights. The SDK
validates setup shape, but access and live behavior require a Google Cloud
account authorized for the model.

For sessions that must survive a server `goAway`, pass a token provider to
`ConnectResilientAsync`. It runs before the first connection and every resume,
so the bearer token is refreshed instead of reusing an expired token:

```csharp
await using var session = await GeminiCloudLiveClient.ConnectResilientAsync(
    projectId, location, getAccessTokenAsync, setup);
```

`getAccessTokenAsync` is a `Func<CancellationToken, Task<string>>` backed by
your server's Google Cloud credentials. Resumption retains conversation data
on Google's servers; see the [session resumption guidance](https://docs.cloud.google.com/gemini-enterprise-agent-platform/models/live-api/start-manage-session#resume-previous-session)
before enabling it for sensitive conversations.

## Regeneration

Run `src/libs/Google.Gemini/generate.sh` to refresh both contracts. The
NextGen generator normalizes Google's `{api_version}` path parameter to
`v1beta` and preserves a pinned copy in `nextgen.openapi.json`. It also gives
the second JSON source generation context a distinct name so both clients
compile in one assembly. Do not edit either `Generated/` tree by hand.
Run `src/libs/Google.Gemini/check_contract_drift.sh` to compare both published
contracts with the checked-in versions without rewriting generated sources.
The scheduled contract-drift workflow runs this check daily and reports new,
removed, and changed API paths and schemas.
