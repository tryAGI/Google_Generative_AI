
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// How the model uses this image.
    /// </summary>
    public enum ImageMetadataReferenceType
    {
        /// <summary>
        ///
        /// </summary>
        BaseImage,
        /// <summary>
        ///
        /// </summary>
        Mask,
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
                ImageMetadataReferenceType.BaseImage => "base_image",
                ImageMetadataReferenceType.Mask => "mask",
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
                "base_image" => ImageMetadataReferenceType.BaseImage,
                "mask" => ImageMetadataReferenceType.Mask,
                _ => null,
            };
        }
    }
}