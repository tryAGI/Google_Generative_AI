
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ImageAnnotationDelta
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Type { get; set; }

        /// <summary>
        /// Citation information for model-generated image content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotations")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ImageAnnotation>? Annotations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageAnnotationDelta" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="annotations">
        /// Citation information for model-generated image content.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageAnnotationDelta(
            object type,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ImageAnnotation>? annotations)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Annotations = annotations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageAnnotationDelta" /> class.
        /// </summary>
        public ImageAnnotationDelta()
        {
        }

    }
}