using System.Net;

namespace Google.Gemini.IntegrationTests;

[TestClass]
public class LiveApiTestClassTests
{
    [TestMethod]
    public async Task HttpClientTimeoutIsRecognized()
    {
        using var client = new HttpClient(new SilentHandler()) { Timeout = TimeSpan.FromMilliseconds(50) };

        var exception = await Capture(client, CancellationToken.None);

        LiveApiTestClassAttribute.GetUnavailableReason(exception).Should().StartWith("No answer");
        LiveApiTestClassAttribute.GetUnavailableReason(new InvalidOperationException("wrapped", exception)).Should().StartWith("No answer");
    }

    [TestMethod]
    [DataRow(HttpStatusCode.TooManyRequests, "Quota exceeded", "Rate limited")]
    [DataRow(HttpStatusCode.ServiceUnavailable, "The model is experiencing high demand.", "Temporarily unavailable")]
    [DataRow(HttpStatusCode.ServiceUnavailable, "proxy error", null)]
    [DataRow(HttpStatusCode.BadRequest, "Please try again later", null)]
    public void OverloadIsRecognizedForBothClients(HttpStatusCode statusCode, string message, string? expected)
    {
        foreach (var exception in new Exception[]
                 {
                     new ApiException(message, statusCode),
                     new NextGen.ApiException(message, statusCode),
                 })
        {
            var reason = LiveApiTestClassAttribute.GetUnavailableReason(exception);
            if (expected is null)
            {
                reason.Should().BeNull();
            }
            else
            {
                reason.Should().StartWith(expected);
            }
        }
    }

    [TestMethod]
    public async Task OtherFailuresStillFail()
    {
        using var client = new HttpClient(new SilentHandler());
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        LiveApiTestClassAttribute.GetUnavailableReason(await Capture(client, cancellation.Token)).Should().BeNull();
        LiveApiTestClassAttribute.GetUnavailableReason(new TimeoutException()).Should().BeNull();
        LiveApiTestClassAttribute.GetUnavailableReason(new AssertFailedException("wrong answer")).Should().BeNull();
        LiveApiTestClassAttribute.GetUnavailableReason(null).Should().BeNull();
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
