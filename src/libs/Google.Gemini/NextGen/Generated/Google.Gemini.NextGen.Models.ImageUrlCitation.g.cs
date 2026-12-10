
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// A URL citation annotation.
    /// </summary>
    public sealed partial class ImageUrlCitation
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Type { get; set; }

        /// <summary>
        /// The URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// The title of the URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// The URL of the image from the source used for grounding.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageUrlCitation" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="url">
        /// The URL.
        /// </param>
        /// <param name="title">
        /// The title of the URL.
        /// </param>
        /// <param name="imageUrl">
        /// The URL of the image from the source used for grounding.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageUrlCitation(
            object type,
            string? url,
            string? title,
            string? imageUrl)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Url = url;
            this.Title = title;
            this.ImageUrl = imageUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageUrlCitation" /> class.
        /// </summary>
        public ImageUrlCitation()
        {
        }

    }
}