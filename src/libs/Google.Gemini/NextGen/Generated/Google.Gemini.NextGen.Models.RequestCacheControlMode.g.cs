
#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Required. Request-level prefix caching mode. Omitting `cache_control` applies the<br/>
    /// project or platform default.
    /// </summary>
    public enum RequestCacheControlMode
    {
        /// <summary>
        ///
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RequestCacheControlModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RequestCacheControlMode value)
        {
            return value switch
            {
                RequestCacheControlMode.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RequestCacheControlMode? ToEnum(string value)
        {
            return value switch
            {
                "off" => RequestCacheControlMode.Off,
                _ => null,
            };
        }
    }
}