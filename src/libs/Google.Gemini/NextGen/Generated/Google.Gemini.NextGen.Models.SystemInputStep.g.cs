
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// A step representing mid-conversation developer instructions.
    /// </summary>
    public sealed partial class SystemInputStep
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Type { get; set; }

        /// <summary>
        /// The content of the system input step.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Content>? Content { get; set; }

        /// <summary>
        /// Optional. Tools dynamically added at this point in the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("added_tools")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? AddedTools { get; set; }

        /// <summary>
        /// Optional. Tools dynamically removed at this point in the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("removed_tools")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? RemovedTools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemInputStep" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="content">
        /// The content of the system input step.
        /// </param>
        /// <param name="addedTools">
        /// Optional. Tools dynamically added at this point in the conversation.
        /// </param>
        /// <param name="removedTools">
        /// Optional. Tools dynamically removed at this point in the conversation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SystemInputStep(
            object type,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Content>? content,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? addedTools,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? removedTools)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Content = content;
            this.AddedTools = addedTools;
            this.RemovedTools = removedTools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemInputStep" /> class.
        /// </summary>
        public SystemInputStep()
        {
        }

    }
}