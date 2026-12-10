
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Reusable, versioned definition of an agent.
    /// </summary>
    public sealed partial class AgentTemplate
    {
        /// <summary>
        /// User-provided ID on create (e.g. "video-agent"); returned with version<br/>
        /// suffix (e.g. "video-agent@v1").
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The base agent to extend.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_agent")]
        public string? BaseAgent { get; set; }

        /// <summary>
        /// System instruction for the agent template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_instruction")]
        public string? SystemInstruction { get; set; }

        /// <summary>
        /// Environment definition for agents created from this template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        public global::Google.Gemini.NextGen.EnvironmentConfig? Environment { get; set; }

        /// <summary>
        /// The tools available to agents created from this template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTool>? Tools { get; set; }

        /// <summary>
        /// Template description for developers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Output only. Timestamp when this template version was created.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("create_time")]
        public global::System.DateTime? CreateTime { get; set; }

        /// <summary>
        /// Configuration parameters for the agent template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_config")]
        public global::Google.Gemini.NextGen.AntigravityAgentConfig? AgentConfig { get; set; }

        /// <summary>
        /// Input only. ID of an existing agent to create the template from. The new<br/>
        /// template version snapshots the agent's configuration (`base_agent`,<br/>
        /// `agent_config`, `system_instruction`, `tools`) and its `.agents/`<br/>
        /// directory, but not `/workspace` or credentials. Only valid on create;<br/>
        /// returns NOT_FOUND if the agent does not exist.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_agent")]
        public string? FromAgent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTemplate" /> class.
        /// </summary>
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
        /// <param name="createTime">
        /// Output only. Timestamp when this template version was created.<br/>
        /// Included only in responses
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentTemplate(
            string? id,
            string? baseAgent,
            string? systemInstruction,
            global::Google.Gemini.NextGen.EnvironmentConfig? environment,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTool>? tools,
            string? description,
            global::System.DateTime? createTime,
            global::Google.Gemini.NextGen.AntigravityAgentConfig? agentConfig,
            string? fromAgent)
        {
            this.Id = id;
            this.BaseAgent = baseAgent;
            this.SystemInstruction = systemInstruction;
            this.Environment = environment;
            this.Tools = tools;
            this.Description = description;
            this.CreateTime = createTime;
            this.AgentConfig = agentConfig;
            this.FromAgent = fromAgent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTemplate" /> class.
        /// </summary>
        public AgentTemplate()
        {
        }

    }
}