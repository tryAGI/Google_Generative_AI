namespace Google.Gemini.IntegrationTests;

[TestClass]
public class LiveApiTestClassTests
{
    [TestMethod]
    public async Task HttpClientTimeoutIsRecognized()
    {
        using var client = new HttpClient(new SilentHandler()) { Timeout = TimeSpan.FromMilliseconds(50) };

        var exception = await Capture(client, CancellationToken.None);

        LiveApiTestClassAttribute.IsHttpClientTimeout(exception).Should().BeTrue();
        LiveApiTestClassAttribute.IsHttpClientTimeout(new InvalidOperationException("wrapped", exception)).Should().BeTrue();
    }

    [TestMethod]
    public async Task OtherFailuresAreNotTimeouts()
    {
        using var client = new HttpClient(new SilentHandler());
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        LiveApiTestClassAttribute.IsHttpClientTimeout(await Capture(client, cancellation.Token)).Should().BeFalse();
        LiveApiTestClassAttribute.IsHttpClientTimeout(new TimeoutException()).Should().BeFalse();
        LiveApiTestClassAttribute.IsHttpClientTimeout(new AssertFailedException("wrong answer")).Should().BeFalse();
        LiveApiTestClassAttribute.IsHttpClientTimeout(null).Should().BeFalse();
    }

    private static async Task<Exception> Capture(HttpClient client, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.GetAsync(new Uri("https://example.test/"), cancellationToken);
        }
        catch (OperationCanceledException exception)
        {
            return exception;
        }

        throw new AssertFailedException("The request was expected to be canceled.");
    }

    private sealed class SilentHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return new HttpResponseMessage();
        }
    }
}
