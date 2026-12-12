
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Word-level ASR annotation for transcription output.<br/>
    /// Carries the word text, optional timing, and optional speaker attribution.
    /// </summary>
    public sealed partial class WordInfo
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Type { get; set; }

        /// <summary>
        /// The transcribed word.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Start offset in time of the word relative to the start of the audio.<br/>
        /// Present when timestamp_granularities contains "word".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_offset")]
        public string? StartOffset { get; set; }

        /// <summary>
        /// End offset in time of the word relative to the start of the audio.<br/>
        /// Present when timestamp_granularities contains "word".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_offset")]
        public string? EndOffset { get; set; }

        /// <summary>
        /// Optional. Speaker label for this word (e.g. "spk_1", "spk_2").<br/>
        /// Present when diarization_mode is set in TranscriptionConfig.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker")]
        public string? Speaker { get; set; }

        /// <summary>
        /// Optional. Represents the<br/>
        /// [IETF BCP-47](https://en.wikipedia.org/wiki/IETF_language_tag) language<br/>
        /// code of the detected language for this word or segment (e.g. "en", "es").<br/>
        /// Populated automatically in `verbatim` transcription mode.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_code")]
        public string? LanguageCode { get; set; }

        /// <summary>
        /// Start of segment of the response that is attributed to this source.<br/>
        /// Index indicates the start of the segment, measured in bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_index")]
        public int? StartIndex { get; set; }

        /// <summary>
        /// End of the attributed segment, exclusive.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_index")]
        public int? EndIndex { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WordInfo" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="text">
        /// The transcribed word.
        /// </param>
        /// <param name="startOffset">
        /// Start offset in time of the word relative to the start of the audio.<br/>
        /// Present when timestamp_granularities contains "word".
        /// </param>
        /// <param name="endOffset">
        /// End offset in time of the word relative to the start of the audio.<br/>
        /// Present when timestamp_granularities contains "word".
        /// </param>
        /// <param name="speaker">
        /// Optional. Speaker label for this word (e.g. "spk_1", "spk_2").<br/>
        /// Present when diarization_mode is set in TranscriptionConfig.
        /// </param>
        /// <param name="languageCode">
        /// Optional. Represents the<br/>
        /// [IETF BCP-47](https://en.wikipedia.org/wiki/IETF_language_tag) language<br/>
        /// code of the detected language for this word or segment (e.g. "en", "es").<br/>
        /// Populated automatically in `verbatim` transcription mode.
        /// </param>
        /// <param name="startIndex">
        /// Start of segment of the response that is attributed to this source.<br/>
        /// Index indicates the start of the segment, measured in bytes.
        /// </param>
        /// <param name="endIndex">
        /// End of the attributed segment, exclusive.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WordInfo(
            object type,
            string? text,
            string? startOffset,
            string? endOffset,
            string? speaker,
            string? languageCode,
            int? startIndex,
            int? endIndex)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Text = text;
            this.StartOffset = startOffset;
            this.EndOffset = endOffset;
            this.Speaker = speaker;
            this.LanguageCode = languageCode;
            this.StartIndex = startIndex;
            this.EndIndex = endIndex;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WordInfo" /> class.
        /// </summary>
        public WordInfo()
        {
        }

    }
}