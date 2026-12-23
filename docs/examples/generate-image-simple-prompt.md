# Generate Image Simple Prompt



This example assumes `using Google.Gemini;` is in scope and `apiKey` contains your Google.Gemini API key.

```csharp
using var client = new GeminiClient(apiKey);

var result = await client.GenerateImageAsync(
    prompt: "A simple red circle on a white background",
    imageSize: "1K");
```