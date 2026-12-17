#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IEnvironmentsClient
    {
        /// <summary>
        /// Lists environments.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// var response = await client.Environments.ListEnvironmentsAsync();<br/>
        /// foreach (var environment in response.ListEnvironmentsResponseValue?.Environments ?? [])<br/>
        /// {<br/>
        ///     Console.WriteLine(environment.Id);<br/>
        /// }
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.ListEnvironmentsResponse> ListEnvironmentsAsync(
            global::Google.Gemini.NextGen.ListEnvironmentsMode? mode = default,
            int? pageSize = default,
            string? pageToken = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Lists environments.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// var response = await client.Environments.ListEnvironmentsAsync();<br/>
        /// foreach (var environment in response.ListEnvironmentsResponseValue?.Environments ?? [])<br/>
        /// {<br/>
        ///     Console.WriteLine(environment.Id);<br/>
        /// }
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.ListEnvironmentsResponse>> ListEnvironmentsAsResponseAsync(
            global::Google.Gemini.NextGen.ListEnvironmentsMode? mode = default,
            int? pageSize = default,
            string? pageToken = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}