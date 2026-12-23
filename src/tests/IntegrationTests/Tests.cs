namespace Google.Gemini.IntegrationTests;

[LiveApiTestClass]
public partial class Tests
{
    private static int _isDotEnvLoaded;

    private static GeminiClient GetAuthenticatedClient() => new(GetApiKey());

    private static NextGen.GeminiNextGenClient GetAuthenticatedNextGenClient() => new(GetApiKey());

    private static string GetApiKey()
    {
        LoadDotEnv();

        return
            System.Environment.GetEnvironmentVariable("API_KEY") is { Length: > 0 } apiKeyValue ? apiKeyValue :
            System.Environment.GetEnvironmentVariable("GOOGLE_GEMINI_API_KEY") is { Length: > 0 } geminiKeyValue ? geminiKeyValue :
            throw new AssertInconclusiveException(
                "GOOGLE_GEMINI_API_KEY environment variable is not found. Set GOOGLE_GEMINI_API_KEY or API_KEY, or add a repo-root .env file.");
    }

    private static string GetGenerateContentModelId()
    {
        LoadDotEnv();

        return System.Environment.GetEnvironmentVariable("GOOGLE_GEMINI_MODEL_ID") is { Length: > 0 } modelIdValue ? modelIdValue : "gemini-flash-latest";
    }

    private static string GetEmbeddingModelId()
    {
        LoadDotEnv();

        return System.Environment.GetEnvironmentVariable("GOOGLE_GEMINI_EMBEDDING_MODEL_ID") is { Length: > 0 } modelIdValue ? modelIdValue : "gemini-embedding-001";
    }

    private static void LoadDotEnv()
    {
        if (Interlocked.Exchange(ref _isDotEnvLoaded, 1) == 1)
        {
            return;
        }

        foreach (var startDirectory in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var dotEnvPath = FindFileInAncestors(startDirectory, ".env");
            if (dotEnvPath is null)
            {
                continue;
            }

            foreach (var rawLine in System.IO.File.ReadLines(dotEnvPath))
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith('#'))
                {
                    continue;
                }

                if (line.StartsWith("export ", StringComparison.Ordinal))
                {
                    line = line["export ".Length..].TrimStart();
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0)
                {
                    continue;
                }

                var key = line[..separatorIndex].Trim();
                if (key.Length == 0 || System.Environment.GetEnvironmentVariable(key) is not null)
                {
                    continue;
                }

                var value = line[(separatorIndex + 1)..].Trim();
                if (value.Length >= 2 &&
                    ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
                {
                    value = value[1..^1];
                }

                System.Environment.SetEnvironmentVariable(key, value);
            }

            return;
        }
    }

    private static string? FindFileInAncestors(string startDirectory, string fileName)
    {
        var directory = new DirectoryInfo(Path.GetFullPath(startDirectory));
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, fileName);
            if (System.IO.File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }

    // 429s from Gemini are usually the free-tier daily cap (~10 TTS calls/day
    // on `gemini-3.1-flash-tts-preview`). Treating them as inconclusive lets
    // the suite pass once you've exhausted the quota for the day.
    private static bool IsTransientAvailabilityIssue(ApiException ex)
    {
        if (ex.StatusCode is System.Net.HttpStatusCode.TooManyRequests)
        {
            return true;
        }

        if (ex.StatusCode is not System.Net.HttpStatusCode.ServiceUnavailable)
        {
            return false;
        }

        return ex.Message.Contains("experiencing high demand", StringComparison.OrdinalIgnoreCase) ||
               ex.Message.Contains("\"status\": \"UNAVAILABLE\"", StringComparison.OrdinalIgnoreCase) ||
               ex.Message.Contains("Please try again later", StringComparison.OrdinalIgnoreCase);
    }

    private static void AssertTransientAvailability(ApiException ex)
    {
        var label = ex.StatusCode is System.Net.HttpStatusCode.TooManyRequests
            ? "Rate limited"
            : "Temporarily unavailable";

        Assert.Inconclusive($"{label}: {ex.Message[..Math.Min(ex.Message.Length, 200)]}");
    }

    private static GeminiClient CreateTestClient() => new(apiKey: "test-key");
}
