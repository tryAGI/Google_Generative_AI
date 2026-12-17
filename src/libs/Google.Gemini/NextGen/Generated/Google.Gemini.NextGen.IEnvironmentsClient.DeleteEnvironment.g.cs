#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IEnvironmentsClient
    {
        /// <summary>
        /// Deletes an environment.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// await client.Environments.DeleteEnvironmentAsync(envId);<br/>
        /// Console.WriteLine("Environment deleted successfully.");
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Empty> DeleteEnvironmentAsync(
            string id,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deletes an environment.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// await client.Environments.DeleteEnvironmentAsync(envId);<br/>
        /// Console.WriteLine("Environment deleted successfully.");
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.Empty>> DeleteEnvironmentAsResponseAsync(
            string id,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}