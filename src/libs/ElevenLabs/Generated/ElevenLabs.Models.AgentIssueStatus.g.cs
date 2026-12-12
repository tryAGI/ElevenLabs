
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentIssueStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Merged,
        /// <summary>
        ///
        /// </summary>
        Open,
        /// <summary>
        ///
        /// </summary>
        Resolved,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentIssueStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentIssueStatus value)
        {
            return value switch
            {
                AgentIssueStatus.Cancelled => "cancelled",
                AgentIssueStatus.InProgress => "in_progress",
                AgentIssueStatus.Merged => "merged",
                AgentIssueStatus.Open => "open",
                AgentIssueStatus.Resolved => "resolved",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentIssueStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => AgentIssueStatus.Cancelled,
                "in_progress" => AgentIssueStatus.InProgress,
                "merged" => AgentIssueStatus.Merged,
                "open" => AgentIssueStatus.Open,
                "resolved" => AgentIssueStatus.Resolved,
                _ => null,
            };
        }
    }
}