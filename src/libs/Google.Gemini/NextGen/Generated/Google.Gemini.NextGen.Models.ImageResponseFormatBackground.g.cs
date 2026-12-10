
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Background transparency mode for the image output.
    /// </summary>
    public enum ImageResponseFormatBackground
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Opaque,
        /// <summary>
        ///
        /// </summary>
        Transparent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageResponseFormatBackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageResponseFormatBackground value)
        {
            return value switch
            {
                ImageResponseFormatBackground.Auto => "auto",
                ImageResponseFormatBackground.Opaque => "opaque",
                ImageResponseFormatBackground.Transparent => "transparent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageResponseFormatBackground? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ImageResponseFormatBackground.Auto,
                "opaque" => ImageResponseFormatBackground.Opaque,
                "transparent" => ImageResponseFormatBackground.Transparent,
                _ => null,
            };
        }
    }
}