#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Creates a new Agent (Typed version for SDK).
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// curl -X POST https://generativelanguage.googleapis.com/v1beta/agents \<br/>
        ///   -H "x-goog-api-key: $GEMINI_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{<br/>
        ///     "id": "research-assistant-abc123",<br/>
        ///     "base_agent": "antigravity-preview-09-2026",<br/>
        ///     "description": "A helpful research assistant.",<br/>
        ///     "system_instruction": "You are a helpful research assistant.",<br/>
        ///     "base_environment": "remote",<br/>
        ///     "tools": [{"type": "google_search"}]<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Agent> CreateAgentAsync(
            string parent,

            global::Google.Gemini.NextGen.Agent request,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a new Agent (Typed version for SDK).
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// curl -X POST https://generativelanguage.googleapis.com/v1beta/agents \<br/>
        ///   -H "x-goog-api-key: $GEMINI_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{<br/>
        ///     "id": "research-assistant-abc123",<br/>
        ///     "base_agent": "antigravity-preview-09-2026",<br/>
        ///     "description": "A helpful research assistant.",<br/>
        ///     "system_instruction": "You are a helpful research assistant.",<br/>
        ///     "base_environment": "remote",<br/>
        ///     "tools": [{"type": "google_search"}]<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.Agent>> CreateAgentAsResponseAsync(
            string parent,

            global::Google.Gemini.NextGen.Agent request,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a new Agent (Typed version for SDK).
        /// </summary>
        /// <param name="parent"></param>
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
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Agent> CreateAgentAsync(
            string parent,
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