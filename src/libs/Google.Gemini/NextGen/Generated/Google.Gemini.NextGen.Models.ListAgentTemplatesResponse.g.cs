
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListAgentTemplatesResponse
    {
        /// <summary>
        /// The list of agent templates (each populated with its latest version).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_templates")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTemplate>? AgentTemplates { get; set; }

        /// <summary>
        /// A token to retrieve the next page of results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page_token")]
        public string? NextPageToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAgentTemplatesResponse" /> class.
        /// </summary>
        /// <param name="agentTemplates">
        /// The list of agent templates (each populated with its latest version).
        /// </param>
        /// <param name="nextPageToken">
        /// A token to retrieve the next page of results.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAgentTemplatesResponse(
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.AgentTemplate>? agentTemplates,
            string? nextPageToken)
        {
            this.AgentTemplates = agentTemplates;
            this.NextPageToken = nextPageToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAgentTemplatesResponse" /> class.
        /// </summary>
        public ListAgentTemplatesResponse()
        {
        }

    }
}