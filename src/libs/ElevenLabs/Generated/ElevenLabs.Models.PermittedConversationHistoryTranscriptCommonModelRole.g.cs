
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedConversationHistoryTranscriptCommonModelRole
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedConversationHistoryTranscriptCommonModelRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedConversationHistoryTranscriptCommonModelRole value)
        {
            return value switch
            {
                PermittedConversationHistoryTranscriptCommonModelRole.Agent => "agent",
                PermittedConversationHistoryTranscriptCommonModelRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedConversationHistoryTranscriptCommonModelRole? ToEnum(string value)
        {
            return value switch
            {
                "agent" => PermittedConversationHistoryTranscriptCommonModelRole.Agent,
                "user" => PermittedConversationHistoryTranscriptCommonModelRole.User,
                _ => null,
            };
        }
    }
}