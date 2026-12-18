
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Metadata describes the input video content. Set this in `Part.video_metadata` or `FunctionResponsePart.video_metadata` when `inline_data` or `file_data` contains video to configure static video preprocessing (such as time clipping, frame rate, maximum frame count, or extracted content layers).
    /// </summary>
    public sealed partial class VideoMetadata
    {
        /// <summary>
        /// Optional. The start offset of the video, relative to the start of the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startOffset")]
        public string? StartOffset { get; set; }

        /// <summary>
        /// Optional. Content layers to return. If empty, defaults to [FRAMES, AUDIO].
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contentLayers")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.VideoMetadataContentLayer>? ContentLayers { get; set; }

        /// <summary>
        /// Optional. The frame rate of the video sent to the model. If not specified, the default value will be 1.0. The fps range is (0.0, 24.0].
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fps")]
        public double? Fps { get; set; }

        /// <summary>
        /// Optional. The end offset of the video, relative to the start of the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endOffset")]
        public string? EndOffset { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadata" /> class.
        /// </summary>
        /// <param name="startOffset">
        /// Optional. The start offset of the video, relative to the start of the video.
        /// </param>
        /// <param name="contentLayers">
        /// Optional. Content layers to return. If empty, defaults to [FRAMES, AUDIO].
        /// </param>
        /// <param name="fps">
        /// Optional. The frame rate of the video sent to the model. If not specified, the default value will be 1.0. The fps range is (0.0, 24.0].
        /// </param>
        /// <param name="endOffset">
        /// Optional. The end offset of the video, relative to the start of the video.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoMetadata(
            string? startOffset,
            global::System.Collections.Generic.IList<global::Google.Gemini.VideoMetadataContentLayer>? contentLayers,
            double? fps,
            string? endOffset)
        {
            this.StartOffset = startOffset;
            this.ContentLayers = contentLayers;
            this.Fps = fps;
            this.EndOffset = endOffset;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadata" /> class.
        /// </summary>
        public VideoMetadata()
        {
        }

    }
}