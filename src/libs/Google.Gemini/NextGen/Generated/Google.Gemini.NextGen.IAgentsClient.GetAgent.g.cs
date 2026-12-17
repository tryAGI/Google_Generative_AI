#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Gets a specific Agent.
        /// </summary>
        /// <param name="agentsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Agents;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// var response = await client.Agents.GetAsync(agentId);<br/>
        /// Console.WriteLine(response.Agent?.Id);
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Agent> GetAgentAsync(
            string agentsId,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets a specific Agent.
        /// </summary>
        /// <param name="agentsId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Agents;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// var response = await client.Agents.GetAsync(agentId);<br/>
        /// Console.WriteLine(response.Agent?.Id);
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.Agent>> GetAgentAsResponseAsync(
            string agentsId,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}