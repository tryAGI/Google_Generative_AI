
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Metadata describing how the model uses an input image.
    /// </summary>
    public sealed partial class ImageMetadata
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Type { get; set; }

        /// <summary>
        /// How the model uses this image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.ImageMetadataReferenceTypeJsonConverter))]
        public global::Google.Gemini.NextGen.ImageMetadataReferenceType? ReferenceType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageMetadata" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="referenceType">
        /// How the model uses this image.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageMetadata(
            object type,
            global::Google.Gemini.NextGen.ImageMetadataReferenceType? referenceType)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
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