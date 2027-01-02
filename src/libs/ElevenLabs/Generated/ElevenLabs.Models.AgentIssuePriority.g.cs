
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentIssuePriority
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        Urgent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentIssuePriorityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentIssuePriority value)
        {
            return value switch
            {
                AgentIssuePriority.High => "high",
                AgentIssuePriority.Low => "low",
                AgentIssuePriority.Medium => "medium",
                AgentIssuePriority.Urgent => "urgent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentIssuePriority? ToEnum(string value)
        {
            return value switch
            {
                "high" => AgentIssuePriority.High,
                "low" => AgentIssuePriority.Low,
                "medium" => AgentIssuePriority.Medium,
                "urgent" => AgentIssuePriority.Urgent,
                _ => null,
            };
        }
    }
}