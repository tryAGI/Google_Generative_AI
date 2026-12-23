using System.Net;

namespace Google.Gemini.IntegrationTests;

/// <summary>
/// Reports live API rate limits, overload, and <see cref="HttpClient"/> timeouts as inconclusive, so they do not block
/// a release. Every other failure still fails.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
internal sealed class LiveApiTestClassAttribute : TestClassAttribute
{
    public override TestMethodAttribute? GetTestMethodAttribute(TestMethodAttribute testMethodAttribute) =>
        base.GetTestMethodAttribute(testMethodAttribute) is { } inner ? new LiveApiTestMethodAttribute(inner) : null;

    /// <summary>Returns why the live API was unavailable, or null when the failure is a real one.</summary>
    internal static string? GetUnavailableReason(Exception? exception)
    {
        for (; exception is not null; exception = exception.InnerException)
        {
            var reason = exception switch
            {
                // HttpClient marks its own timeout with an inner TimeoutException; a caller's cancellation has none.
                TaskCanceledException { InnerException: TimeoutException } => "No answer before the HttpClient timeout",
                ApiException api => GetUnavailableReason(api.StatusCode, api.Message),
                NextGen.ApiException api => GetUnavailableReason(api.StatusCode, api.Message),
                _ => null,
            };
            if (reason is not null)
            {
                return $"{reason}: {exception.Message[..Math.Min(exception.Message.Length, 200)]}";
            }
        }

        return null;
    }

    private static string? GetUnavailableReason(HttpStatusCode statusCode, string message) => statusCode switch
    {
        // Usually the free-tier daily cap (~10 TTS calls/day on `gemini-3.1-flash-tts-preview`).
        HttpStatusCode.TooManyRequests => "Rate limited",
        HttpStatusCode.ServiceUnavailable when
            message.Contains("experiencing high demand", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("\"status\": \"UNAVAILABLE\"", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("Please try again later", StringComparison.OrdinalIgnoreCase) => "Temporarily unavailable",
        _ => null,
    };

#pragma warning disable MSTEST0057 // The wrapped attribute already carries the caller location.
    [AttributeUsage(AttributeTargets.Method)]
    private sealed class LiveApiTestMethodAttribute(TestMethodAttribute inner)
        : TestMethodAttribute(inner.DeclaringFilePath, inner.DeclaringLineNumber ?? -1)
#pragma warning restore MSTEST0057
    {
        public override async Task<TestResult[]> ExecuteAsync(ITestMethod testMethod)
        {
            var results = await inner.ExecuteAsync(testMethod).ConfigureAwait(false);
            foreach (var result in results)
            {
                if (result.Outcome is UnitTestOutcome.Failed or UnitTestOutcome.Error &&
                    GetUnavailableReason(result.TestFailureException) is { } reason)
                {
                    result.Outcome = UnitTestOutcome.Inconclusive;
                    result.TestFailureException = new AssertInconclusiveException(reason);
                }
            }

            return results;
        }
    }
}
