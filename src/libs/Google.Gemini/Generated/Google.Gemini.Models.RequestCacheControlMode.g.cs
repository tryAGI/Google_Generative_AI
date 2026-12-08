
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// Required. Request-level prefix caching mode. Omitting `cache_control` applies the project or platform default.
    /// </summary>
    public enum RequestCacheControlMode
    {
        /// <summary>
        /// Unspecified caching mode. Set `mode` explicitly when `cache_control` is provided on the request.
        /// </summary>
        ModeUnspecified,
        /// <summary>
        /// Disables all cache writes for this request while still allowing cached-read lookups.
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
                RequestCacheControlMode.ModeUnspecified => "MODE_UNSPECIFIED",
                RequestCacheControlMode.Off => "OFF",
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
                "MODE_UNSPECIFIED" => RequestCacheControlMode.ModeUnspecified,
                "OFF" => RequestCacheControlMode.Off,
                _ => null,
            };
        }
    }
}