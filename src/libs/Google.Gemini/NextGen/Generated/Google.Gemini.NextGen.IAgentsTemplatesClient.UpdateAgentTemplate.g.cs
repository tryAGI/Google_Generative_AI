#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IAgentsTemplatesClient
    {
        /// <summary>
        /// Updates an existing AgentTemplate by creating a new immutable version.
        /// </summary>
        /// <param name="templatesId"></param>
        /// <param name="updateMask"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AgentTemplate> UpdateAgentTemplateAsync(
            string templatesId,

            global::Google.Gemini.NextGen.AgentTemplate request,
            string? updateMask = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates an existing AgentTemplate by creating a new immutable version.
        /// </summary>
        /// <param name="templatesId"></param>
        /// <param name="updateMask"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.AgentTemplate>> UpdateAgentTemplateAsResponseAsync(
            string templatesId,

            global::Google.Gemini.NextGen.AgentTemplate request,
            string? updateMask = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates an existing AgentTemplate by creating a new immutable version.
        /// </summary>
        /// <param name="templatesId"></param>
        /// <param name="updateMask"></param>
        /// <param name="id">
        /// User-provided ID on create (e.g. "video-agent"); returned with version<br/>
        /// suffix (e.g. "video-agent@v1").
        /// </param>
        /// <param name="baseAgent">
        /// The base agent to extend.
        /// </param>
        /// <param name="systemInstruction">
        /// System instruction for the agent template.
        /// </param>
        /// <param name="environment">
        /// Environment definition for agents created from this template.
        /// </param>
        /// <param name="tools">
        /// The tools available to agents created from this template.
        /// </param>
        /// <param name="description">
        /// Template description for developers.
        /// </param>
        /// <param name="agentConfig">
        /// Configuration parameters for the agent template.
        /// </param>
        /// <param name="fromAgent">
        /// Input only. ID of an existing agent to create the template from. The new<br/>
        /// template version snapshots the agent's configuration (`base_agent`,<br/>
        /// `agent_config`, `system_instruction`, `tools`) and its `.agents/`<br/>
        /// directory, but not `/workspace` or credentials. Only valid on create;<br/>
        /// returns NOT_FOUND if the agent does not exist.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AgentTemplate> UpdateAgentTemplateAsync(
            string templatesId,
            string? updateMask = default,
            string? id = default,
            string? baseAgent = default,
            string? systemInstruction = default,
            global::Google.Gemini.NextGen.EnvironmentConfig? environment = default,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTool>? tools = default,
            string? description = default,
            global::Google.Gemini.NextGen.AntigravityAgentConfig? agentConfig = default,
            string? fromAgent = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}