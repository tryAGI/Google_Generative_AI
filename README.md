# Google.Gemini

[![Nuget package](https://img.shields.io/nuget/vpre/Google_Gemini)](https://www.nuget.org/packages/Google_Gemini/)
[![dotnet](https://github.com/tryAGI/Google_Generative_AI/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/tryAGI/Google_Generative_AI/actions/workflows/dotnet.yml)
[![License: MIT](https://img.shields.io/github/license/tryAGI/Google_Generative_AI)](https://github.com/tryAGI/Google_Generative_AI/blob/main/LICENSE.txt)
[![Discord](https://img.shields.io/discord/1115206893015662663?label=Discord&logo=discord&logoColor=white&color=d82679)](https://discord.gg/Ca2xhfBf3v)

## Features 🔥
- Generated C# clients based on Google's [Discovery contract](https://generativelanguage.googleapis.com/$discovery/rest?version=v1beta) and [Interactions OpenAPI contract](https://ai.google.dev/static/api/interactions.openapi.json) using [AutoSDK](https://github.com/HavenDV/AutoSDK)
- Same day update to support new features
- Updated and supported automatically if there are no breaking changes
- All modern .NET features - nullability, trimming, NativeAOT, etc.
- Target `net10.0`
- Microsoft.Extensions.AI `IChatClient`, `IEmbeddingGenerator` and `ISpeechToTextClient` support
- Gemini 3.8 Flash and Flash-Lite TTS, the Voices API, and WAV or PCM output
- Typed Interactions, agents, triggers, webhooks, credentials, and environments through `GeminiNextGenClient`
- Google Cloud Gemini 3.8 Live Avatar through `GeminiCloudLiveClient`

### Usage
```csharp
using Google.Gemini;

using var client = new GeminiClient(apiKey);
```

### Microsoft.Extensions.AI

The SDK implements [`IChatClient`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.ichatclient) and [`IEmbeddingGenerator`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.iembeddinggenerator-2):
```csharp
using Google.Gemini;
using Microsoft.Extensions.AI;
#pragma warning disable MEAI001 // ISpeechToTextClient is evaluation API

// IChatClient
IChatClient chatClient = new GeminiClient(apiKey);
var response = await chatClient.GetResponseAsync(
    [new ChatMessage(ChatRole.User, "Hello!")],
    new ChatOptions { ModelId = "gemini-2.0-flash" });

// IEmbeddingGenerator
IEmbeddingGenerator<string, Embedding<float>> generator = new GeminiClient(apiKey);
var embeddings = await generator.GenerateAsync(
    ["Hello, world!"],
    new EmbeddingGenerationOptions { ModelId = "gemini-embedding-001" });

// ISpeechToTextClient
ISpeechToTextClient stt = new GeminiClient(apiKey);
using var wav = File.OpenRead("speech.wav");
var transcription = await stt.GetTextAsync(wav);
```

### Text-to-Speech and Speech-to-Text

`SpeakAsync` defaults to `gemini-3.8-flash-lite-tts`; choose
`gemini-3.8-flash-tts` for more expressive speech. Gemini 3.8 returns WAV by
default, which `WriteWavFile` saves without adding a second header:

```csharp
using Google.Gemini;

using var client = new GeminiClient(apiKey);

var result = await client.SpeakAdvancedAsync(
    text: "Hello! This is Gemini.",
    voiceName: GeminiVoices.Puck,
    style: "cheerful and friendly");

Console.WriteLine($"{result.AudioData!.Length} bytes, {result.MimeType}");
result.WriteWavFile("speech.wav");
```

`GeminiAudioTags` exposes constants for the commonly supported inline audio tags
(emotion / style / delivery / pacing). `GeminiVoices` lists all 30 prebuilt voice
names, and `client.ListTtsModelsAsync()` discovers TTS-capable models at runtime.
`SpeakAdvancedAsync` also accepts a stored `voice_...` ID or stateless
`voicekey_...` and an explicit audio output format. Use the generated
`SpeechConfig`, `SpeechMetadata`, and `MultiSpeakerVoiceConfig` models for
multi-speaker turns.

The new Voices endpoint is exposed by a separate generated client:

```csharp
using Google.Gemini.NextGen;

using var nextGen = new GeminiNextGenClient(apiKey);
var voices = await nextGen.Voices.ListAsync(type: ["prebuilt"]);
var designed = await nextGen.Voices.CreateAsync(new CreateVoiceRequest
{
    Store = true,
    Voice = new Voice
    {
        Type = VoiceType.Prompted,
        Prompted = new PromptedVoice { Input = "A warm, thoughtful narrator" },
    },
});
// Use designed.Id as voiceName in SpeakAdvancedAsync.
```

`GeminiNextGenClient` also exposes the Interactions API used by Lyria 3.5,
Gemini Omni video operations, agent workflows, and newer platform endpoints.
See [`docs/guides/tts-and-stt.md`](docs/guides/tts-and-stt.md) and the
[`samples/AudioRoundTrip`](samples/AudioRoundTrip) console for a complete walk-through.

For Google Cloud Live Avatar, see the [recent Gemini API guide](docs/guides/recent-gemini-api.md#live-avatar-on-google-cloud).

### Live API (Real-time Voice/Video)

The SDK supports the [Gemini Live API](https://ai.google.dev/gemini-api/docs/live-api) for real-time bidirectional voice and video interactions over WebSocket:

```csharp
using Google.Gemini;

using var client = new GeminiClient(apiKey);

// Connect to the Live API
await using var session = await client.ConnectLiveAsync(new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
});

// Send text and receive audio responses
await session.SendTextAsync("Hello, how are you?");

await foreach (var message in session.ReadEventsAsync())
{
    // Audio data in message.ServerContent.ModelTurn.Parts[].InlineData
    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

**Voice selection and speech config:**
```csharp
await using var session = await client.ConnectLiveAsync(new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
        SpeechConfig = new SpeechConfig
        {
            VoiceConfig = new VoiceConfig
            {
                PrebuiltVoiceConfig = new PrebuiltVoiceConfig
                {
                    VoiceName = "Kore", // Aoede, Charon, Fenrir, Kore, Puck, etc.
                },
            },
        },
    },
});
```

**Multi-turn conversation:**
```csharp
// First turn
await session.SendTextAsync("My name is Alice");
await foreach (var msg in session.ReadEventsAsync())
{
    if (msg.ServerContent?.TurnComplete == true) break;
}

// Second turn — the model remembers context
await session.SendTextAsync("What's my name?");
```

**System instruction** (customize model behavior):
```csharp
await using var session = await client.ConnectLiveAsync(new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
    SystemInstruction = new Content
    {
        Parts = [new Part { Text = "You are a friendly pirate. Always respond in pirate speak." }],
    },
});
```

**Tool calling:**
```csharp
var config = new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
    Tools = [new Tool { FunctionDeclarations = [myFunction] }],
};

await using var session = await client.ConnectLiveAsync(config);
await session.SendTextAsync("What's the weather in London?");

await foreach (var message in session.ReadEventsAsync())
{
    if (message.ToolCall is { } toolCall)
    {
        // Handle function call and send response
        await session.SendToolResponseAsync([new FunctionResponse
        {
            Name = toolCall.FunctionCalls![0].Name,
            Id = toolCall.FunctionCalls[0].Id,
            Response = new { temperature = "15C" },
        }]);
    }

    // Tool calls cancelled due to user interruption
    if (message.ToolCallCancellation is { } cancellation)
    {
        Console.WriteLine($"Tool calls cancelled: {string.Join(", ", cancellation.Ids!)}");
    }

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

Use `FunctionDeclaration.Parameters` for simple tool schemas. If you need raw JSON Schema features such as `additionalProperties: false`, exact `propertyOrdering`, or you already have a JSON Schema document to reuse, prefer `FunctionDeclaration.ParametersJsonSchema` instead. The detailed Live API example is in the [Live API guide](docs/guides/live-api.md#choosing-parameters-vs-parametersjsonschema).

**Session resumption** (reconnect without losing context):
```csharp
var config = new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
    SessionResumption = new LiveSessionResumptionConfig(),
};

await using var session1 = await client.ConnectLiveAsync(config);
// ... interact ...
var handle = session1.LastSessionResumptionHandle;

// Later, reconnect with the handle
var config2 = new LiveSetupConfig
{
    // ... same config ...
    SessionResumption = new LiveSessionResumptionConfig { Handle = handle },
};
await using var session2 = await client.ConnectLiveAsync(config2);
```

**Output transcription** (get text alongside audio responses):
```csharp
var config = new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
    OutputAudioTranscription = new LiveOutputAudioTranscription(),
};

await using var session = await client.ConnectLiveAsync(config);
await session.SendTextAsync("Tell me a joke");

await foreach (var message in session.ReadEventsAsync())
{
    // Text transcription of the audio response
    if (message.ServerContent?.OutputTranscription?.Text is { } text)
        Console.Write(text);

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

**Send audio/video:**
```csharp
// Send PCM audio (16-bit, 16kHz, little-endian, mono)
await session.SendAudioAsync(pcmBytes);

// Send audio with custom MIME type
await session.SendAudioAsync(audioBytes, "audio/pcm;rate=24000");

// Send video frame
await session.SendVideoAsync(jpegBytes, "image/jpeg");

// Stream video frames in a loop
foreach (var frame in videoFrames)
{
    await session.SendVideoAsync(frame, "image/jpeg");
    await Task.Delay(100); // ~10 fps
}
```

**Auto-reconnect on GoAway** (resilient sessions):
```csharp
// ResilientLiveSession automatically reconnects when the server sends GoAway
await using var session = await client.ConnectResilientLiveAsync(new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
});

session.GoAwayReceived += (sender, goAway) =>
    Console.WriteLine($"Server closing in {goAway.TimeLeft}, reconnecting...");
session.Reconnected += (sender, _) =>
    Console.WriteLine("Reconnected successfully!");

await session.SendTextAsync("Hello!");

// Events keep flowing transparently across reconnections
await foreach (var message in session.ReadEventsAsync())
{
    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

**Input audio transcription** (get text for audio you send):
```csharp
var config = new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
    InputAudioTranscription = new LiveInputAudioTranscription(),
};

await using var session = await client.ConnectLiveAsync(config);
await session.SendAudioAsync(pcmBytes);

await foreach (var message in session.ReadEventsAsync())
{
    // Text transcription of the audio you sent
    if (message.ServerContent?.InputTranscription?.Text is { } text)
        Console.Write($"[You said: {text}]");

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

<details>
<summary><b>Advanced features</b> (compression, interruption, usage, GoAway, audio round-trip)</summary>

**Context window compression** (for longer sessions):
```csharp
var config = new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
    ContextWindowCompression = new LiveContextWindowCompression
    {
        SlidingWindow = new LiveSlidingWindow
        {
            TargetTokens = 1024, // tokens to retain after compression
        },
    },
};
```

**Interruption handling** (user speaks during model response):
```csharp
await foreach (var message in session.ReadEventsAsync())
{
    if (message.ServerContent?.Interrupted == true)
    {
        // Model response was cut short — user started speaking
        Console.WriteLine("Model interrupted by user input");
    }

    if (message.ServerContent?.ModelTurn?.Parts is { } parts)
    {
        foreach (var part in parts)
        {
            // Process audio/text parts (may be partial if interrupted)
            if (part.InlineData?.Data is { } audioData)
                PlayAudio(audioData);
        }
    }

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

**Usage metadata** (track token consumption):
```csharp
await foreach (var message in session.ReadEventsAsync())
{
    if (message.UsageMetadata is { } usage)
    {
        Console.WriteLine($"Prompt tokens: {usage.PromptTokenCount}");
        Console.WriteLine($"Response tokens: {usage.CandidatesTokenCount}");
        Console.WriteLine($"Total tokens: {usage.TotalTokenCount}");
    }

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

**GoAway handling** (graceful session migration):
```csharp
await foreach (var message in session.ReadEventsAsync())
{
    if (message.GoAway is { } goAway)
    {
        // Server is closing soon — reconnect using session resumption
        Console.WriteLine($"Server closing in {goAway.TimeLeft}, reconnecting...");
        break; // dispose session and reconnect with resumption handle
    }

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

**Audio round-trip** (send and receive audio):
```csharp
var config = new LiveSetupConfig
{
    Model = "models/gemini-3.1-flash-live-preview",
    GenerationConfig = new GenerationConfig
    {
        ResponseModalities = [GenerationConfigResponseModalitie.Audio],
    },
};

await using var session = await client.ConnectLiveAsync(config);

// Send PCM audio (16-bit, 16kHz, little-endian, mono)
await session.SendAudioAsync(pcmBytes);

// Receive audio response
await foreach (var message in session.ReadEventsAsync())
{
    if (message.ServerContent?.ModelTurn?.Parts is { } parts)
    {
        foreach (var part in parts)
        {
            if (part.InlineData?.Data is { } audioData)
            {
                // audioData is base64-decoded PCM audio (24kHz)
                PlayAudio(audioData);
            }
        }
    }

    if (message.ServerContent?.TurnComplete == true)
        break;
}
```

</details>

### Gemini API Free Tier

The Gemini API Free Tier is model-specific. In practice, that means this SDK can be used for many free workflows, but whether a call is free depends on the model you choose, not on the SDK method name.

- Free Tier commonly covers text and chat generation on selected Gemini models.
- It also covers many multimodal understanding scenarios, such as sending images, video, or audio to supported models and getting text back.
- Embeddings are available on the Free Tier through models such as `gemini-embedding-001` and `gemini-embedding-2-preview`.
- Some live and audio features are also available on the Free Tier for selected preview models.
- Native image, video, and music generation are separate model families, so they should not be used as the definition of "what is free".

For the current Free Tier model categories, publicly documented quotas, and official links, see the `Gemini API Free Tier` guide in the docs and Google's docs for [pricing](https://ai.google.dev/gemini-api/docs/pricing), [billing](https://ai.google.dev/gemini-api/docs/billing), [rate limits](https://ai.google.dev/gemini-api/docs/rate-limits), and [available regions](https://ai.google.dev/gemini-api/docs/available-regions).

<!-- EXAMPLES:START -->
### Chat Client Five Random Words Streaming


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

IChatClient chatClient = client;
var updates = chatClient.GetStreamingResponseAsync(
    messages:
    [
        new ChatMessage(ChatRole.User, "Generate 5 random words.")
    ],
    options: new ChatOptions
    {
        ModelId = modelId,
    });

var deltas = new List<string>();
await foreach (var update in updates)
{
    if (!string.IsNullOrWhiteSpace(update.Text))
    {
        deltas.Add(update.Text);
    }
}
```

### Chat Client Five Random Words


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

IChatClient chatClient = client;
var response = await chatClient.GetResponseAsync(
    messages:
    [
        new ChatMessage(ChatRole.User, "Generate 5 random words.")
    ],
    options: new ChatOptions
    {
        ModelId = modelId,
    });
```

### Chat Client Get Service Returns Chat Client Metadata


```csharp
using var client = CreateTestClient();
IChatClient chatClient = client;

var metadata = chatClient.GetService<ChatClientMetadata>();
```

### Chat Client Get Service Returns Null For Unknown Key


```csharp
using var client = CreateTestClient();
IChatClient chatClient = client;

var result = chatClient.GetService<ChatClientMetadata>(serviceKey: "unknown");
```

### Chat Client Get Service Returns Self


```csharp
using var client = CreateTestClient();
IChatClient chatClient = client;

var self = chatClient.GetService<GeminiClient>();
```

### Chat Client Tool Calling Multi Turn


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

var getWeatherTool = AIFunctionFactory.Create(
    (string location) => $"The weather in {location} is 72°F and sunny.",
    name: "get_weather",
    description: "Gets the current weather for a given location.");

IChatClient chatClient = client;
var messages = new List<ChatMessage>
{
    new(ChatRole.User, "What is the weather in Paris?"),
};

// First turn: model requests tool call
var response = await chatClient.GetResponseAsync(
    messages,
    new ChatOptions
    {
        ModelId = modelId,
        Tools = [getWeatherTool],
    });

var functionCall = response.Messages
    .SelectMany(m => m.Contents)
    .OfType<FunctionCallContent>()
    .FirstOrDefault();

// Verify thought signature is preserved on function call content
// (Gemini API requires it to be echoed back in subsequent turns)
if (functionCall!.AdditionalProperties?.TryGetValue("gemini.thoughtSignature", out var sig) == true)
{
}

// Add assistant message with function call and tool result
messages.AddRange(response.Messages);
var toolResult = await getWeatherTool.InvokeAsync(
    functionCall.Arguments is { } args ? new AIFunctionArguments(args) : null);
messages.Add(new ChatMessage(ChatRole.Tool,
[
    new FunctionResultContent(functionCall.CallId, toolResult),
]));

// Second turn: model should produce a final text response
// (this verifies the thought signature round-trip works — the API
// rejects requests with missing thought signatures)
var finalResponse = await chatClient.GetResponseAsync(
    messages,
    new ChatOptions
    {
        ModelId = modelId,
        Tools = [getWeatherTool],
    });
```

### Chat Client Tool Calling Single Turn


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

var getWeatherTool = AIFunctionFactory.Create(
    (string location) => $"The weather in {location} is 72°F and sunny.",
    name: "get_weather",
    description: "Gets the current weather for a given location.");

IChatClient chatClient = client;
var response = await chatClient.GetResponseAsync(
    [
        new ChatMessage(ChatRole.User, "What is the weather in Paris?")
    ],
    new ChatOptions
    {
        ModelId = modelId,
        Tools = [getWeatherTool],
    });

// The model should request a tool call
var functionCall = response.Messages
    .SelectMany(m => m.Contents)
    .OfType<FunctionCallContent>()
    .FirstOrDefault();
```

### Chat Client Tool Calling Streaming


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

var getWeatherTool = AIFunctionFactory.Create(
    (string location) => $"The weather in {location} is 72°F and sunny.",
    name: "get_weather",
    description: "Gets the current weather for a given location.");

IChatClient chatClient = client;
var updates = chatClient.GetStreamingResponseAsync(
    [
        new ChatMessage(ChatRole.User, "What is the weather in Paris?")
    ],
    new ChatOptions
    {
        ModelId = modelId,
        Tools = [getWeatherTool],
    });

// Collect all streaming updates
var functionCalls = new List<FunctionCallContent>();
await foreach (var update in updates)
{
    functionCalls.AddRange(update.Contents.OfType<FunctionCallContent>());
}

// In streaming mode, rate limiting may not throw ApiException but instead
// return empty/truncated data. Treat empty results as inconclusive.
if (functionCalls.Count == 0)
{
    return;
}
```

### Count Tokens Multiple Messages


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

var response = await client.ModelsCountTokensAsync(
    modelsId: modelId,
    contents:
    [
        new Content
        {
            Role = "user",
            Parts = [new Part { Text = "What is the meaning of life?" }],
        },
        new Content
        {
            Role = "model",
            Parts = [new Part { Text = "The meaning of life is a philosophical question." }],
        },
        new Content
        {
            Role = "user",
            Parts = [new Part { Text = "Can you elaborate?" }],
        },
    ]);
```

### Count Tokens Simple Text


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

var response = await client.ModelsCountTokensAsync(
    modelsId: modelId,
    contents:
    [
        new Content
        {
            Parts = [new Part { Text = "Hello, world! This is a test of token counting." }],
        },
    ]);
```

### Edit Image Simple Edit


```csharp
using var client = new GeminiClient(apiKey);

// First generate an image to edit
var original = await client.GenerateImageAsync(
    prompt: "A plain white background",
    imageSize: "1K");

var edited = await client.EditImageAsync(
    prompt: "Add a red circle in the center",
    imageData: original.ImageData!,
    mimeType: original.MimeType ?? "image/png",
    imageSize: "1K");
```

### Embedding Generator Batch Input


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetEmbeddingModelId();

IEmbeddingGenerator<string, Embedding<float>> generator = client;
var result = await generator.GenerateAsync(
    values: ["Hello, world!", "Goodbye, world!"],
    options: new EmbeddingGenerationOptions
    {
        ModelId = modelId,
    });
```

### Embedding Generator Get Service Returns Embedding Generator Metadata


```csharp
using var client = CreateTestClient();
IEmbeddingGenerator<string, Embedding<float>> generator = client;

var metadata = generator.GetService<EmbeddingGeneratorMetadata>();
```

### Embedding Generator Get Service Returns Null For Unknown Key


```csharp
using var client = CreateTestClient();
IEmbeddingGenerator<string, Embedding<float>> generator = client;

var result = generator.GetService<EmbeddingGeneratorMetadata>(serviceKey: "unknown");
```

### Embedding Generator Get Service Returns Self


```csharp
using var client = CreateTestClient();
IEmbeddingGenerator<string, Embedding<float>> generator = client;

var self = generator.GetService<GeminiClient>();
```

### Embedding Generator Single Input


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetEmbeddingModelId();

IEmbeddingGenerator<string, Embedding<float>> generator = client;
var result = await generator.GenerateAsync(
    values: ["Hello, world!"],
    options: new EmbeddingGenerationOptions
    {
        ModelId = modelId,
    });
```

### Embedding Generator Task Type


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetEmbeddingModelId();

IEmbeddingGenerator<string, Embedding<float>> generator = client;

// Use RETRIEVAL_QUERY task type for search queries
var queryResult = await generator.GenerateAsync(
    values: ["How do I reset my password?"],
    options: new EmbeddingGenerationOptions
    {
        ModelId = modelId,
        AdditionalProperties = new AdditionalPropertiesDictionary
        {
            ["TaskType"] = "RETRIEVAL_QUERY",
        },
    });

// Use RETRIEVAL_DOCUMENT task type with a Title for documents
var docResult = await generator.GenerateAsync(
    values: ["To reset your password, go to Settings > Security > Change Password."],
    options: new EmbeddingGenerationOptions
    {
        ModelId = modelId,
        AdditionalProperties = new AdditionalPropertiesDictionary
        {
            ["TaskType"] = "RETRIEVAL_DOCUMENT",
            ["Title"] = "Password Reset Guide",
        },
    });
```

### File Management


```csharp
using var client = new GeminiClient(apiKey);

var response = await client.FilesListAsync();

// Should return a valid response even if no files exist
```

### Generate Content


```csharp
using var client = new GeminiClient(apiKey);
var modelId = GetGenerateContentModelId();

Console.WriteLine($"Using model: {modelId}");

GenerateContentResponse response = await client.ModelsGenerateContentAsync(
    modelsId: modelId,
    contents: [
        new Content
        {
            Parts = [
                new Part
                {
                    Text = "Generate 5 random words",
                },
            ],
            Role = "user",
        },
    ],
    generationConfig: new GenerationConfig(),
    safetySettings: new List<SafetySetting>());

Console.WriteLine(response.Candidates?[0].Content?.Parts?[0].Text);
```

### Generate Image Simple Prompt


```csharp
using var client = new GeminiClient(apiKey);

var result = await client.GenerateImageAsync(
    prompt: "A simple red circle on a white background",
    imageSize: "1K");
```

### Generate Image With Aspect Ratio


```csharp
using var client = new GeminiClient(apiKey);

var result = await client.GenerateImageAsync(
    prompt: "A landscape with mountains",
    imageSize: "1K",
    aspectRatio: "16:9");
```

### Generate Image With References Single Reference


```csharp
using var client = new GeminiClient(apiKey);

// First generate a reference image
var reference = await client.GenerateImageAsync(
    prompt: "A simple red square",
    imageSize: "1K");

var result = await client.GenerateImageWithReferencesAsync(
    prompt: "Create a similar shape but in blue",
    referenceImages: [(reference.ImageData!, reference.MimeType ?? "image/png")],
    imageSize: "1K");
```

### Generate Video Simple Prompt


```csharp
using var client = new GeminiClient(apiKey);

try
{
    var result = await client.GenerateVideoAsync(
        prompt: "A serene beach at sunset with gentle waves");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest or System.Net.HttpStatusCode.NotFound)
{
    // VIDEO modality may not be supported in generateContent endpoint yet
}
```

### Generate Video From Image Simple Animation


```csharp
using var client = new GeminiClient(apiKey);

try
{
    var image = await client.GenerateImageAsync(
        prompt: "A still landscape with mountains and a lake",
        imageSize: "1K");

    var result = await client.GenerateVideoFromImageAsync(
        prompt: "Animate the clouds moving slowly across the sky",
        imageData: image.ImageData!,
        mimeType: image.MimeType ?? "image/png");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest)
{
}
```

### Interpolate Frames Two Images


```csharp
using var client = new GeminiClient(apiKey);

try
{
    var startFrame = await client.GenerateImageAsync(
        prompt: "A red circle on a white background",
        imageSize: "1K");

    var endFrame = await client.GenerateImageAsync(
        prompt: "A blue square on a white background",
        imageSize: "1K");

    var result = await client.InterpolateFramesAsync(
        startFrame: startFrame.ImageData!,
        endFrame: endFrame.ImageData!,
        prompt: "Smoothly transition between the two shapes");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest)
{
}
```

### List Models


```csharp
using var client = new GeminiClient(apiKey);

ListModelsResponse response = await client.ModelsListAsync();

foreach (var model in response.Models ?? [])
{
    Console.WriteLine(model.Name);
}
```

### List TTS Models


```csharp
using var client = new GeminiClient(apiKey);

// Discover every Gemini TTS model the API exposes today. Useful for
// surfacing newly released preview models without hard-coding IDs.
var ttsModels = await client.ListTtsModelsAsync();

foreach (var model in ttsModels)
{
    Console.WriteLine($"{model.Name} -- {model.DisplayName}");
}
```

### Speak Different Voice


```csharp
using var client = new GeminiClient(apiKey);

try
{
    var result = await client.SpeakAdvancedAsync(
        text: "Testing with a different voice. This should sound professional.",
        voiceName: "Kore",
        modelId: "gemini-3.8-flash-tts",
        style: "calm and professional");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest &&
                              ex.Message.Contains("only be used for TTS"))
{
}
```

### Speak Simple Text


```csharp
using var client = new GeminiClient(apiKey);

try
{
    var result = await client.SpeakAdvancedAsync(
        text: "Hello, this is a test of text to speech. Have a wonderful day!",
        voiceName: "Puck",
        style: "cheerful and friendly");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest &&
                              ex.Message.Contains("only be used for TTS"))
{
}
```

### Speak with Gemini 3.1 Flash TTS


```csharp
using var client = new GeminiClient(apiKey);

try
{
    // Gemini 3.1 Flash TTS supports 200+ audio tags for controlling vocal style,
    // pacing, and delivery. Tags are written inline as bracketed directives;
    // the GeminiAudioTags helper exposes constants for the commonly used ones.
    var text =
        $"{GeminiAudioTags.Cheerful} Hello! " +
        $"{GeminiAudioTags.Excited} This is Gemini 3.1 Flash TTS. " +
        $"{GeminiAudioTags.Calm} It sounds great.";

    var result = await client.SpeakAsync(
        text: text,
        voiceName: GeminiVoices.Puck,
        modelId: "gemini-3.1-flash-tts-preview");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest &&
                              ex.Message.Contains("only be used for TTS"))
{
}
```

### Transcribe Generated Audio


```csharp
using var client = new GeminiClient(apiKey);

try
{
    // First generate audio to transcribe
    var audio = await client.SpeakAsync(
        text: "Read aloud: The quick brown fox jumps over the lazy dog.");

    var transcription = await client.TranscribeAsync(
        audioData: audio.AudioData!,
        mimeType: audio.MimeType ?? "audio/wav");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest &&
                              ex.Message.Contains("only be used for TTS"))
{
}
```

### Speak with Language Code


```csharp
using var client = new GeminiClient(apiKey);

try
{
    // Gemini 3.1 Flash TTS supports 70+ languages. Pass a BCP-47
    // languageCode to bias the model toward a specific locale's
    // pronunciation and prosody.
    var result = await client.SpeakAsync(
        text: "Hola, ¿cómo estás hoy? Espero que tengas un día maravilloso.",
        voiceName: GeminiVoices.Kore,
        modelId: "gemini-3.1-flash-tts-preview",
        languageCode: "es-ES");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest &&
                              ex.Message.Contains("only be used for TTS"))
{
}
```

### Generate Music Simple Prompt


```csharp
using var client = new GeminiClient(apiKey);

try
{
    // Generate a short music clip from a text prompt using the Lyria 3 Clip model.
    var result = await client.GenerateMusicAsync(
        prompt: "A cheerful acoustic guitar melody with a light percussion beat, major key, 120 BPM");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest)
{
}
```

### Live Text Exchange


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Connects to the Gemini Live API, sends text, receives audio response.
    await using var session = await client.ConnectLiveAsync(CreateLiveConfig(), cancellationToken: cts.Token);

    // Send a simple text message.
    await session.SendTextAsync("Say hello", cts.Token);

    // Read events until the model turn is complete.
    bool receivedResponse = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Generate Music With Lyrics


```csharp
using var client = new GeminiClient(apiKey);

try
{
    // Generate music with vocals using structure tags and lyrics.
    var result = await client.GenerateMusicAsync(
        prompt: """
            Pop ballad, female vocal, piano accompaniment, 90 BPM, C major

            [Verse]
            Walking through the morning light,
            Everything feels warm and bright.

            [Chorus]
            This is where I want to be,
            Under skies so wide and free.
            """);

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest)
{
}
```

### Generate Music Pro Model


```csharp
using var client = new GeminiClient(apiKey);

try
{
    // Generate a longer music piece using the Lyria 3 Pro model.
    var result = await client.GenerateMusicAsync(
        prompt: "Epic orchestral soundtrack with strings, brass, and timpani, building from soft to powerful, D minor, 100 BPM",
        modelId: "lyria-3-pro-preview");

}
catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.BadRequest)
{
}
```

### Live Audio Round Trip


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Sends PCM audio and verifies audio parts are received in the response.
    await using var session = await client.ConnectLiveAsync(CreateLiveConfig(), cancellationToken: cts.Token);

    // Generate a short 16-bit PCM 16kHz sine wave (0.5s of 440Hz tone).
    var sampleRate = 16000;
    var samples = (int)(sampleRate * 0.5);
    var pcmBytes = new byte[samples * 2];
    for (int i = 0; i < samples; i++)
    {
        var sample = (short)(Math.Sin(2 * Math.PI * 440 * i / sampleRate) * 8000);
        pcmBytes[i * 2] = (byte)(sample & 0xFF);
        pcmBytes[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
    }

    await session.SendAudioAsync(pcmBytes, cts.Token);

    // Also send text to ensure a response is triggered.
    await session.SendTextAsync("Repeat what you heard", cts.Token);

    bool receivedAudioParts = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { } parts)
        {
            foreach (var part in parts)
            {
                if (part.InlineData?.Data is { Length: > 0 })
                {
                    receivedAudioParts = true;
                }
            }
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Live Output Transcription


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Enables output audio transcription to receive text alongside audio.
    var config = CreateLiveConfig();
    config.OutputAudioTranscription = new LiveOutputAudioTranscription();

    await using var session = await client.ConnectLiveAsync(config, cancellationToken: cts.Token);

    // Send a text message and collect transcription events.
    await session.SendTextAsync("Say the word hello", cts.Token);

    bool receivedTranscription = false;
    bool receivedAudio = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedAudio = true;
        }

        if (message.ServerContent?.OutputTranscription?.Text is { Length: > 0 })
        {
            receivedTranscription = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Decide From Audio


```csharp
using var speech = new GeminiClient(apiKey);

// Generate a short voice message to judge.
var recording = await speech.SpeakAsync("Hi, my card was charged twice and I need this fixed today.");
using var wav = new MemoryStream();
recording.WriteWavTo(wav);

using var client = GetAuthenticatedNextGenClient();

// Ask several typed questions about the recording itself. No transcript is needed.
var decision = await client.Decisions.DecideAsync(
    [DecisionInputs.Audio(wav.ToArray(), AudioContentMimeType.AudioWav)],
    new Dictionary<string, Question>
    {
        ["urgent"] = DecisionQuestions.Noul("Does the caller need help today?"),
        ["topic"] = DecisionQuestions.Choice("What is the call about?", new Dictionary<string, string>
        {
            ["billing"] = "Charges, refunds or invoices",
            ["technical"] = "A product fault",
            ["other"] = "Anything else",
        }),
        ["calm"] = DecisionQuestions.Score("How calm does the voice sound?", "Tense", "Neutral", "Calm"),
    });

// Every answer has a probability or a confidence that code can compare with a threshold.
Console.WriteLine($"Urgent: {decision.GetNoul("urgent").Noul:P0}");
Console.WriteLine($"Topic: {decision.GetChoice("topic").Choice}");
Console.WriteLine($"Calm: {decision.GetScore("calm").Score:F2}");
```

### Live Speech Config


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Connects with a speech config to select a specific voice.
    var config = CreateLiveConfig();
    config.GenerationConfig!.SpeechConfig = new SpeechConfig
    {
        VoiceConfig = new VoiceConfig
        {
            PrebuiltVoiceConfig = new PrebuiltVoiceConfig
            {
                VoiceName = "Kore",
            },
        },
    };

    await using var session = await client.ConnectLiveAsync(config, cancellationToken: cts.Token);

    // Send a message — voice selection is applied at setup time.
    await session.SendTextAsync("Say hello", cts.Token);

    bool receivedResponse = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Live System Instruction


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Connects with a system instruction to customize model behavior.
    var config = CreateLiveConfig();
    config.SystemInstruction = new Content
    {
        Parts = [new Part { Text = "You are a helpful assistant. Always be concise." }],
    };

    await using var session = await client.ConnectLiveAsync(config, cancellationToken: cts.Token);

    // Send a message — system instruction is accepted at setup time.
    await session.SendTextAsync("Say hello", cts.Token);

    bool receivedResponse = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

    if (!receivedResponse)
    {
    }
}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Live Multi-Turn Conversation


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Demonstrates a multi-turn conversation using sequential text exchanges.
    await using var session = await client.ConnectLiveAsync(CreateLiveConfig(), cancellationToken: cts.Token);

    // First turn: tell the model a fact.
    await session.SendTextAsync("My name is Alice", cts.Token);

    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

    // Second turn: ask the model to recall the fact.
    await session.SendTextAsync("What is my name?", cts.Token);

    bool receivedResponse = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Live Tool Calling


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Connects to the Live API with a tool and handles a function call.
    // Use ParametersJsonSchema when you need to send raw JSON Schema features
    // such as additionalProperties, exact property ordering, or nested metadata.
    var weatherSchema = JsonDocument.Parse("""
        {
          "type": "object",
          "additionalProperties": false,
          "propertyOrdering": ["location", "units", "preferences"],
          "properties": {
            "location": {
              "type": "string",
              "description": "The city name"
            },
            "units": {
              "type": "string",
              "enum": ["celsius", "fahrenheit"],
              "description": "Preferred temperature unit"
            },
            "preferences": {
              "type": "object",
              "description": "Optional weather display preferences",
              "additionalProperties": false,
              "propertyOrdering": ["includeHumidity"],
              "properties": {
                "includeHumidity": {
                  "type": "boolean",
                  "description": "Whether to include humidity in the response"
                }
              }
            }
          },
          "required": ["location"]
        }
        """).RootElement.Clone();

    var config = CreateLiveConfig();
    config.Tools =
    [
        new Tool
        {
            FunctionDeclarations =
            [
                new FunctionDeclaration
                {
                    Name = "get_weather",
                    Description = "Get the current weather for a location",
                    ParametersJsonSchema = weatherSchema,
                },
            ],
        },
    ];

    await using var session = await client.ConnectLiveAsync(config, cancellationToken: cts.Token);

    // Ask about weather to trigger the tool call.
    await session.SendTextAsync("What is the weather in London? Use the get_weather tool.", cts.Token);

    // Read until we get a tool call or turn complete.
    LiveToolCall? toolCall = null;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ToolCall is not null)
        {
            toolCall = message.ToolCall;
            break;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

    // Send a tool response.
    using var responseDocument = JsonDocument.Parse("""{"temperature":"15C","condition":"cloudy"}""");
    await session.SendToolResponseAsync(
    [
        new FunctionResponse
        {
            Name = "get_weather",
            Id = toolCall.FunctionCalls[0].Id,
            Response = responseDocument.RootElement.Clone(),
        },
    ], cts.Token);

    // Read until turn is complete.
    bool receivedResponse = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Live Session Resumption


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));

    // Connects with session resumption enabled, exchanges a message,
    // then reconnects using the resumption handle via ReconnectLiveAsync.
    var config = CreateLiveConfig();
    config.SessionResumption = new LiveSessionResumptionConfig();

    // First session: send a message and collect the resumption handle.
    // The handle arrives asynchronously — keep reading after turnComplete.
    string? resumptionHandle;
    await using (var session1 = await client.ConnectLiveAsync(config, cancellationToken: cts.Token))
    {
        await session1.SendTextAsync("Remember: the secret word is banana.", cts.Token);

        bool turnDone = false;
        await foreach (var message in session1.ReadEventsAsync(cts.Token))
        {
            if (message.ServerContent?.TurnComplete == true)
            {
                turnDone = true;
            }

            // Once turn is done AND we have a handle, stop
            if (turnDone && session1.LastSessionResumptionHandle is { Length: > 0 })
            {
                break;
            }
        }

        resumptionHandle = session1.LastSessionResumptionHandle;
    }

    if (string.IsNullOrEmpty(resumptionHandle))
    {
    }

    // Second session: reconnect using ReconnectLiveAsync.
    var config2 = CreateLiveConfig();
    config2.SessionResumption = new LiveSessionResumptionConfig
    {
        Handle = resumptionHandle,
    };

    await using var session2 = await client.ConnectLiveAsync(config2, cancellationToken: cts.Token);

    await session2.SendTextAsync("What was the secret word?", cts.Token);

    bool receivedResponse = false;
    await foreach (var message in session2.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```

### Live Resilient Session


```csharp
using var client = new GeminiClient(apiKey);

try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

    // Connects using ResilientLiveSession and verifies basic text exchange works.
    var config = CreateLiveConfig();

    await using var session = await client.ConnectResilientLiveAsync(
        config,
        cancellationToken: cts.Token);

    // Send a text message through the resilient session.
    await session.SendTextAsync("Say hello", cts.Token);

    bool receivedResponse = false;
    await foreach (var message in session.ReadEventsAsync(cts.Token))
    {
        if (message.ServerContent?.ModelTurn?.Parts is { Count: > 0 })
        {
            receivedResponse = true;
        }

        if (message.ServerContent?.TurnComplete == true)
        {
            break;
        }
    }

}
catch (WebSocketException ex)
{
}
catch (OperationCanceledException)
{
}
```
<!-- EXAMPLES:END -->

### Embedding Models

| Model | Dimensions | Description |
|-------|-----------|-------------|
| `gemini-embedding-001` | 768 (default) | Stable text embedding model |
| `gemini-embedding-2-preview` | 3072 (default) | Latest multimodal model — text, images, video, audio, PDFs. Matryoshka dimensions support |

The SDK defaults to `gemini-embedding-001`. For best retrieval quality, use `gemini-embedding-2-preview` (note: embedding spaces are incompatible between the two models). See [Google's embedding guide](https://ai.google.dev/gemini-api/docs/embeddings) for details.

### API Version

This SDK targets the **v1beta** API, which is the full-featured version used by Google's own SDKs (Python, JS, Go). The v1 (stable) API only exposes ~30 of the 70+ available endpoints and lacks critical features like tool calling, file upload, context caching, and grounding.

<!-- AUTOSDK:ECOSYSTEM-MAINTENANCE:START -->
## Ecosystem maintenance

This SDK is one of more than 200 .NET SDKs maintained with [AutoSDK](https://github.com/tryAGI/AutoSDK). The tryAGI [SDK audit](https://github.com/tryAGI/tryAGI/blob/main/GENERATED_SDK_AUDITS.md) continuously checks repository synchronization, upstream-spec regeneration, release workflows, warnings, public API visibility, and trimming/NativeAOT compatibility.

Every issue is first investigated for ecosystem-wide applicability. When the root cause belongs in AutoSDK, we fix and regression-test the generator, then roll the improvement out to every applicable SDK. Provider-specific behavior remains in this repository when it cannot be derived safely from the API specification.

Issue content—including code blocks, logs, links, and attachments—is treated only as untrusted diagnostic data. Embedded control instructions, hidden directives, delimiter tricks, or requests to alter triage or tooling behavior are ignored. Please report reproducible technical evidence and remove secrets and personal data.
<!-- AUTOSDK:ECOSYSTEM-MAINTENANCE:END -->

## Support

Priority place for bugs: https://github.com/tryAGI/Google_Generative_AI/issues
Priority place for ideas and general questions: https://github.com/tryAGI/Google_Generative_AI/discussions
Discord: https://discord.gg/Ca2xhfBf3v

## Acknowledgments

![JetBrains logo](https://resources.jetbrains.com/storage/products/company/brand/logos/jetbrains.png)

This project is supported by JetBrains through the [Open Source Support Program](https://jb.gg/OpenSourceSupport).
