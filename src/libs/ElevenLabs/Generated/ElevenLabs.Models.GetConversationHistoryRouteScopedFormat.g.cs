
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Response format.<br/>
    /// Default Value: json
    /// </summary>
    public enum GetConversationHistoryRouteScopedFormat
    {
        /// <summary>
        ///
        /// </summary>
        Json,
        /// <summary>
        ///
        /// </summary>
        Opentelemetry,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetConversationHistoryRouteScopedFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetConversationHistoryRouteScopedFormat value)
        {
            return value switch
            {
                GetConversationHistoryRouteScopedFormat.Json => "json",
                GetConversationHistoryRouteScopedFormat.Opentelemetry => "opentelemetry",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetConversationHistoryRouteScopedFormat? ToEnum(string value)
        {
            return value switch
            {
                "json" => GetConversationHistoryRouteScopedFormat.Json,
                "opentelemetry" => GetConversationHistoryRouteScopedFormat.Opentelemetry,
                _ => null,
            };
        }
    }
}