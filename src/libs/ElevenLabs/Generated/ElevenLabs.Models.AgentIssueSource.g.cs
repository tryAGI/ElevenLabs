
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentIssueSource
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Manual,
        /// <summary>
        ///
        /// </summary>
        Qa,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentIssueSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentIssueSource value)
        {
            return value switch
            {
                AgentIssueSource.Agent => "agent",
                AgentIssueSource.Manual => "manual",
                AgentIssueSource.Qa => "qa",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentIssueSource? ToEnum(string value)
        {
            return value switch
            {
                "agent" => AgentIssueSource.Agent,
                "manual" => AgentIssueSource.Manual,
                "qa" => AgentIssueSource.Qa,
                _ => null,
            };
        }
    }
}