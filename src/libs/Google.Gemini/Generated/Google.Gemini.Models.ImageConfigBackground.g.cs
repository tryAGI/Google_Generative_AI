
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Optional. Background transparency mode for generated images.
    /// </summary>
    public enum ImageConfigBackground
    {
        /// <summary>
        /// The model automatically decides whether the background is transparent or opaque based on the prompt. Supported when the output MIME type is `image/png`, `image/jpeg`, or unset (when unset, transparent images are returned as `image/png` and opaque images as `image/jpeg`).
        /// </summary>
        Auto,
        /// <summary>
        /// Default value. Treated as `AUTO`.
        /// </summary>
        BackgroundUnspecified,
        /// <summary>
        /// Generates an image with an opaque background.
        /// </summary>
        Opaque,
        /// <summary>
        /// Generates an image with a transparent background. Supported when the output MIME type is `image/png` or unset (unset returns `image/png`); fails with `INVALID_ARGUMENT` when the output MIME type is `image/jpeg`.
        /// </summary>
        Transparent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageConfigBackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageConfigBackground value)
        {
            return value switch
            {
                ImageConfigBackground.Auto => "AUTO",
                ImageConfigBackground.BackgroundUnspecified => "BACKGROUND_UNSPECIFIED",
                ImageConfigBackground.Opaque => "OPAQUE",
                ImageConfigBackground.Transparent => "TRANSPARENT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageConfigBackground? ToEnum(string value)
        {
            return value switch
            {
                "AUTO" => ImageConfigBackground.Auto,
                "BACKGROUND_UNSPECIFIED" => ImageConfigBackground.BackgroundUnspecified,
                "OPAQUE" => ImageConfigBackground.Opaque,
                "TRANSPARENT" => ImageConfigBackground.Transparent,
                _ => null,
            };
        }
    }
}