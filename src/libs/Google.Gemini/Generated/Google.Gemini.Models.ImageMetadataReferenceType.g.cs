
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Optional. How the model uses this image.
    /// </summary>
    public enum ImageMetadataReferenceType
    {
        /// <summary>
        /// The image to edit; the mask is applied to it. At most one per turn. If no image is marked, the model selects the image to edit.
        /// </summary>
        BaseImage,
        /// <summary>
        /// A mask over the base image. White pixels mark the area to edit. Exactly one per masked edit; must match the base image's size.
        /// </summary>
        Mask,
        /// <summary>
        /// Default value. No masked-editing role is assigned to the image.
        /// </summary>
        ReferenceTypeUnspecified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageMetadataReferenceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageMetadataReferenceType value)
        {
            return value switch
            {
                ImageMetadataReferenceType.BaseImage => "BASE_IMAGE",
                ImageMetadataReferenceType.Mask => "MASK",
                ImageMetadataReferenceType.ReferenceTypeUnspecified => "REFERENCE_TYPE_UNSPECIFIED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageMetadataReferenceType? ToEnum(string value)
        {
            return value switch
            {
                "BASE_IMAGE" => ImageMetadataReferenceType.BaseImage,
                "MASK" => ImageMetadataReferenceType.Mask,
                "REFERENCE_TYPE_UNSPECIFIED" => ImageMetadataReferenceType.ReferenceTypeUnspecified,
                _ => null,
            };
        }
    }
}