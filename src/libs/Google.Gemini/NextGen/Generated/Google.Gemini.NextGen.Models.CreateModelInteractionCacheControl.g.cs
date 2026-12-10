
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateModelInteractionCacheControl
    {
        /// <summary>
        ///
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateModelInteractionCacheControlExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateModelInteractionCacheControl value)
        {
            return value switch
            {
                CreateModelInteractionCacheControl.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateModelInteractionCacheControl? ToEnum(string value)
        {
            return value switch
            {
                "off" => CreateModelInteractionCacheControl.Off,
                _ => null,
            };
        }
    }
}