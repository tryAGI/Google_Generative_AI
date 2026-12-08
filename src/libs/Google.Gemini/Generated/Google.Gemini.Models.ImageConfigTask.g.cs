
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Optional. Optional image task. If not set, the model decides what to do from the prompt and input images.
    /// </summary>
    public enum ImageConfigTask
    {
        /// <summary>
        /// Generates an image as separate SVG layers.
        /// </summary>
        SvgLayering,
        /// <summary>
        /// The model decides what to do from the prompt and input images.
        /// </summary>
        TaskUnspecified,
        /// <summary>
        /// Upscales the input images to `image_size` without changing their content. Returns one image per input image, in input order.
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
                ImageConfigTask.SvgLayering => "SVG_LAYERING",
                ImageConfigTask.TaskUnspecified => "TASK_UNSPECIFIED",
                ImageConfigTask.Upscale => "UPSCALE",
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
                "SVG_LAYERING" => ImageConfigTask.SvgLayering,
                "TASK_UNSPECIFIED" => ImageConfigTask.TaskUnspecified,
                "UPSCALE" => ImageConfigTask.Upscale,
                _ => null,
            };
        }
    }
}