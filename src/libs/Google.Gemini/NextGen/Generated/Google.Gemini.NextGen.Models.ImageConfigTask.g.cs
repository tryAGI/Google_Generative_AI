
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Optional image task. If not specified, the model decides what to do from<br/>
    /// the input prompt and images.
    /// </summary>
    public enum ImageConfigTask
    {
        /// <summary>
        ///
        /// </summary>
        SvgLayering,
        /// <summary>
        ///
        /// </summary>
        Upscale,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageConfigTaskExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageConfigTask value)
        {
            return value switch
            {
                ImageConfigTask.SvgLayering => "svg_layering",
                ImageConfigTask.Upscale => "upscale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageConfigTask? ToEnum(string value)
        {
            return value switch
            {
                "svg_layering" => ImageConfigTask.SvgLayering,
                "upscale" => ImageConfigTask.Upscale,
                _ => null,
            };
        }
    }
}