
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Request-level prefix caching controls.
    /// </summary>
    public sealed partial class RequestCacheControl
    {
        /// <summary>
        /// Required. Request-level prefix caching mode. Omitting `cache_control` applies the<br/>
        /// project or platform default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.RequestCacheControlModeJsonConverter))]
        public global::Google.Gemini.NextGen.RequestCacheControlMode Mode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestCacheControl" /> class.
        /// </summary>
        /// <param name="mode">
        /// Required. Request-level prefix caching mode. Omitting `cache_control` applies the<br/>
        /// project or platform default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RequestCacheControl(
            global::Google.Gemini.NextGen.RequestCacheControlMode mode)
        {
            this.Mode = mode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestCacheControl" /> class.
        /// </summary>
        public RequestCacheControl()
        {
        }

    }
}