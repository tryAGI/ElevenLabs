
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedConversationHistoryTranscriptResponseModelRole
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
    public static class PermittedConversationHistoryTranscriptResponseModelRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedConversationHistoryTranscriptResponseModelRole value)
        {
            return value switch
            {
                PermittedConversationHistoryTranscriptResponseModelRole.Agent => "agent",
                PermittedConversationHistoryTranscriptResponseModelRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedConversationHistoryTranscriptResponseModelRole? ToEnum(string value)
        {
            return value switch
            {
                "agent" => PermittedConversationHistoryTranscriptResponseModelRole.Agent,
                "user" => PermittedConversationHistoryTranscriptResponseModelRole.User,
                _ => null,
            };
        }
    }
}