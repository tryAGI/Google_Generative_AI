#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Updates an existing Agent.
        /// </summary>
        /// <param name="agentsId"></param>
        /// <param name="updateMask"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Agent> UpdateAgentAsync(
            string agentsId,

            global::Google.Gemini.NextGen.Agent request,
            string? updateMask = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates an existing Agent.
        /// </summary>
        /// <param name="agentsId"></param>
        /// <param name="updateMask"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.Agent>> UpdateAgentAsResponseAsync(
            string agentsId,

            global::Google.Gemini.NextGen.Agent request,
            string? updateMask = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates an existing Agent.
        /// </summary>
        /// <param name="agentsId"></param>
        /// <param name="updateMask"></param>
        /// <param name="id">
        /// The unique identifier for the agent.
        /// </param>
        /// <param name="baseAgent">
        /// The base agent to extend.
        /// </param>
        /// <param name="systemInstruction">
        /// System instruction for the agent.
        /// </param>
        /// <param name="description">
        /// Agent description for developers to quickly read and understand.
        /// </param>
        /// <param name="agentConfig">
        /// Configuration parameters for the agent.
        /// </param>
        /// <param name="baseEnvironment">
        /// The environment configuration for the agent.
        /// </param>
        /// <param name="environment">
        /// Input only. The environment to provision for the agent (replaces<br/>
        /// `base_environment`). The provisioned environment is returned in<br/>
        /// `environment_id`.
        /// </param>
        /// <param name="tools">
        /// The tools available to the agent.
        /// </param>
        /// <param name="template">
        /// Optional template version the agent is instantiated from<br/>
        /// (e.g. "video-agent@v1" or "video-agent@latest").
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Agent> UpdateAgentAsync(
            string agentsId,
            string? updateMask = default,
            string? id = default,
            string? baseAgent = default,
            string? systemInstruction = default,
            string? description = default,
            global::Google.Gemini.NextGen.AntigravityAgentConfig? agentConfig = default,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? baseEnvironment = default,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? environment = default,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTool>? tools = default,
            string? template = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}