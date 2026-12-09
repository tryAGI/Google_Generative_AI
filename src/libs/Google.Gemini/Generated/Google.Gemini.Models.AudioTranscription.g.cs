
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// The transcription of an audio part. For multi-speaker audio, each speaker segment is a separate Part with its own AudioTranscription carrying the speaker_label.
    /// </summary>
    public sealed partial class AudioTranscription
    {
        /// <summary>
        /// Required. The transcription text of this audio segment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Optional. Detailed word-level transcriptions and timing details. Present when word_timestamp is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("words")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.WordInfo>? Words { get; set; }

        /// <summary>
        /// Optional. A label identifying the speaker of this audio segment (e.g. "spk_1", "spk_2"). Present when diarization is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speakerLabel")]
        public string? SpeakerLabel { get; set; }

        /// <summary>
        /// Optional. Represents the [IETF BCP-47](https://en.wikipedia.org/wiki/IETF_language_tag) language code of the detected language for this audio segment (e.g. "en", "es"). Populated automatically in `VERBATIM` transcription mode.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languageCode")]
        public string? LanguageCode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTranscription" /> class.
        /// </summary>
        /// <param name="text">
        /// Required. The transcription text of this audio segment.
        /// </param>
        /// <param name="words">
        /// Optional. Detailed word-level transcriptions and timing details. Present when word_timestamp is set.
        /// </param>
        /// <param name="speakerLabel">
        /// Optional. A label identifying the speaker of this audio segment (e.g. "spk_1", "spk_2"). Present when diarization is set.
        /// </param>
        /// <param name="languageCode">
        /// Optional. Represents the [IETF BCP-47](https://en.wikipedia.org/wiki/IETF_language_tag) language code of the detected language for this audio segment (e.g. "en", "es"). Populated automatically in `VERBATIM` transcription mode.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AudioTranscription(
            string? text,
            global::System.Collections.Generic.IList<global::Google.Gemini.WordInfo>? words,
            string? speakerLabel,
            string? languageCode)
        {
            this.Text = text;
            this.Words = words;
            this.SpeakerLabel = speakerLabel;
            this.LanguageCode = languageCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTranscription" /> class.
        /// </summary>
        public AudioTranscription()
        {
        }

    }
}