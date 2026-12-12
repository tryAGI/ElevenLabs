
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentIssueSortBy
    {
        /// <summary>
        ///
        /// </summary>
        CreatedAt,
        /// <summary>
        ///
        /// </summary>
        LastReported,
        /// <summary>
        ///
        /// </summary>
        Priority,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentIssueSortByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentIssueSortBy value)
        {
            return value switch
            {
                AgentIssueSortBy.CreatedAt => "created_at",
                AgentIssueSortBy.LastReported => "last_reported",
                AgentIssueSortBy.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentIssueSortBy? ToEnum(string value)
        {
            return value switch
            {
                "created_at" => AgentIssueSortBy.CreatedAt,
                "last_reported" => AgentIssueSortBy.LastReported,
                "priority" => AgentIssueSortBy.Priority,
                _ => null,
            };
        }
    }
}