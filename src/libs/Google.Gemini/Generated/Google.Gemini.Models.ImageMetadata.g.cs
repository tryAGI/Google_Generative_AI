
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Metadata describing how the model uses an input image.
    /// </summary>
    public sealed partial class ImageMetadata
    {
        /// <summary>
        /// Optional. How the model uses this image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.JsonConverters.ImageMetadataReferenceTypeJsonConverter))]
        public global::Google.Gemini.ImageMetadataReferenceType? ReferenceType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageMetadata" /> class.
        /// </summary>
        /// <param name="referenceType">
        /// Optional. How the model uses this image.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageMetadata(
            global::Google.Gemini.ImageMetadataReferenceType? referenceType)
        {
            this.ReferenceType = referenceType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageMetadata" /> class.
        /// </summary>
        public ImageMetadata()
        {
        }

    }
}