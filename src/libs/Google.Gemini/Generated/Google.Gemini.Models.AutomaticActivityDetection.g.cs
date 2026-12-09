
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Configures automatic detection of activity.
    /// </summary>
    public sealed partial class AutomaticActivityDetection
    {
        /// <summary>
        /// Optional. Determines how likely speech is to be detected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startOfSpeechSensitivity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.JsonConverters.AutomaticActivityDetectionStartOfSpeechSensitivityJsonConverter))]
        public global::Google.Gemini.AutomaticActivityDetectionStartOfSpeechSensitivity? StartOfSpeechSensitivity { get; set; }

        /// <summary>
        /// Optional. The duration of audio in milliseconds to include before speech is detected. This look-back ensures the model captures the full onset of speech, including the first syllable, which may start before voice activity detection triggers. A smaller value may cause the beginning of words to be clipped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefixPaddingMs")]
        public int? PrefixPaddingMs { get; set; }

        /// <summary>
        /// Optional. The required duration of detected non-speech (e.g. silence) before end-of-speech is committed. The larger this value, the longer speech gaps can be without interrupting the user's activity but this will increase the model's latency.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("silenceDurationMs")]
        public int? SilenceDurationMs { get; set; }

        /// <summary>
        /// Optional. Determines how likely detected speech is ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endOfSpeechSensitivity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.JsonConverters.AutomaticActivityDetectionEndOfSpeechSensitivityJsonConverter))]
        public global::Google.Gemini.AutomaticActivityDetectionEndOfSpeechSensitivity? EndOfSpeechSensitivity { get; set; }

        /// <summary>
        /// Optional. If enabled (the default), detected voice and text input count as activity. If disabled, the client must send activity signals.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomaticActivityDetection" /> class.
        /// </summary>
        /// <param name="startOfSpeechSensitivity">
        /// Optional. Determines how likely speech is to be detected.
        /// </param>
        /// <param name="prefixPaddingMs">
        /// Optional. The duration of audio in milliseconds to include before speech is detected. This look-back ensures the model captures the full onset of speech, including the first syllable, which may start before voice activity detection triggers. A smaller value may cause the beginning of words to be clipped.
        /// </param>
        /// <param name="silenceDurationMs">
        /// Optional. The required duration of detected non-speech (e.g. silence) before end-of-speech is committed. The larger this value, the longer speech gaps can be without interrupting the user's activity but this will increase the model's latency.
        /// </param>
        /// <param name="endOfSpeechSensitivity">
        /// Optional. Determines how likely detected speech is ended.
        /// </param>
        /// <param name="disabled">
        /// Optional. If enabled (the default), detected voice and text input count as activity. If disabled, the client must send activity signals.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomaticActivityDetection(
            global::Google.Gemini.AutomaticActivityDetectionStartOfSpeechSensitivity? startOfSpeechSensitivity,
            int? prefixPaddingMs,
            int? silenceDurationMs,
            global::Google.Gemini.AutomaticActivityDetectionEndOfSpeechSensitivity? endOfSpeechSensitivity,
            bool? disabled)
        {
            this.StartOfSpeechSensitivity = startOfSpeechSensitivity;
            this.PrefixPaddingMs = prefixPaddingMs;
            this.SilenceDurationMs = silenceDurationMs;
            this.EndOfSpeechSensitivity = endOfSpeechSensitivity;
            this.Disabled = disabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomaticActivityDetection" /> class.
        /// </summary>
        public AutomaticActivityDetection()
        {
        }

    }
}