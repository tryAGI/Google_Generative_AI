namespace Google.Gemini.IntegrationTests;

/// <summary>
/// Reports an <see cref="HttpClient"/> timeout as inconclusive, like the 429 and 503 handling in <see cref="Tests"/>:
/// the live API sometimes does not answer in time, and that must not block a release. Every other failure still fails.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
internal sealed class LiveApiTestClassAttribute : TestClassAttribute
{
    public override TestMethodAttribute? GetTestMethodAttribute(TestMethodAttribute testMethodAttribute) =>
        base.GetTestMethodAttribute(testMethodAttribute) is { } inner ? new LiveApiTestMethodAttribute(inner) : null;

    // HttpClient marks its own timeout with an inner TimeoutException; a caller's cancellation has none.
    internal static bool IsHttpClientTimeout(Exception? exception)
    {
        for (; exception is not null; exception = exception.InnerException)
        {
            if (exception is TaskCanceledException { InnerException: TimeoutException })
            {
                return true;
            }
        }

        return false;
    }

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
                    IsHttpClientTimeout(result.TestFailureException))
                {
                    result.Outcome = UnitTestOutcome.Inconclusive;
                    result.TestFailureException = new AssertInconclusiveException(
                        "Gemini API did not answer before the HttpClient timeout: " + result.TestFailureException!.Message);
                }
            }

            return results;
        }
    }
}
