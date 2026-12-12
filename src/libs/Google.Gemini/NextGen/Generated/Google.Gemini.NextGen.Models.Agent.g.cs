
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// An agent definition, used when creating an agent.<br/>
    /// This message is the target for annotation-parser-based JSON parsing.<br/>
    /// New format:<br/>
    ///   {<br/>
    ///     "id": "customer-sentinel",<br/>
    ///     "base_agent": "",<br/>
    ///     "system_instruction": "...",<br/>
    ///     "base_environment": { "type": "remote", "sources": [...] },<br/>
    ///     "tools": [ {"type": "code_execution"} ]<br/>
    ///   }
    /// </summary>
    public sealed partial class Agent
    {
        /// <summary>
        /// The unique identifier for the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The base agent to extend.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_agent")]
        public string? BaseAgent { get; set; }

        /// <summary>
        /// System instruction for the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_instruction")]
        public string? SystemInstruction { get; set; }

        /// <summary>
        /// Agent description for developers to quickly read and understand.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Configuration parameters for the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_config")]
        public global::Google.Gemini.NextGen.AntigravityAgentConfig? AgentConfig { get; set; }

        /// <summary>
        /// The environment configuration for the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_environment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.EnvironmentConfig, string>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? BaseEnvironment { get; set; }

        /// <summary>
        /// Input only. The environment to provision for the agent (replaces<br/>
        /// `base_environment`). The provisioned environment is returned in<br/>
        /// `environment_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.EnvironmentConfig, string>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? Environment { get; set; }

        /// <summary>
        /// Output only. ID of the environment provisioned for this agent at create<br/>
        /// time. Interactions with the agent run in this environment.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment_id")]
        public string? EnvironmentId { get; set; }

        /// <summary>
        /// The tools available to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTool>? Tools { get; set; }

        /// <summary>
        /// Optional template version the agent is instantiated from<br/>
        /// (e.g. "video-agent@v1" or "video-agent@latest").
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        public string? Template { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Agent" /> class.
        /// </summary>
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
        /// <param name="environmentId">
        /// Output only. ID of the environment provisioned for this agent at create<br/>
        /// time. Interactions with the agent run in this environment.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="tools">
        /// The tools available to the agent.
        /// </param>
        /// <param name="template">
        /// Optional template version the agent is instantiated from<br/>
        /// (e.g. "video-agent@v1" or "video-agent@latest").
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Agent(
            string? id,
            string? baseAgent,
            string? systemInstruction,
            string? description,
            global::Google.Gemini.NextGen.AntigravityAgentConfig? agentConfig,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? baseEnvironment,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? environment,
            string? environmentId,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTool>? tools,
            string? template)
        {
            this.Id = id;
            this.BaseAgent = baseAgent;
            this.SystemInstruction = systemInstruction;
            this.Description = description;
            this.AgentConfig = agentConfig;
            this.BaseEnvironment = baseEnvironment;
            this.Environment = environment;
            this.EnvironmentId = environmentId;
            this.Tools = tools;
            this.Template = template;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Agent" /> class.
        /// </summary>
        public Agent()
        {
        }

    }
}