
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ConversationGroupSharingSummaryEveryoneRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Commenter,
        /// <summary>
        ///
        /// </summary>
        Editor,
        /// <summary>
        ///
        /// </summary>
        Viewer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConversationGroupSharingSummaryEveryoneRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConversationGroupSharingSummaryEveryoneRole value)
        {
            return value switch
            {
                ConversationGroupSharingSummaryEveryoneRole.Admin => "admin",
                ConversationGroupSharingSummaryEveryoneRole.Commenter => "commenter",
                ConversationGroupSharingSummaryEveryoneRole.Editor => "editor",
                ConversationGroupSharingSummaryEveryoneRole.Viewer => "viewer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConversationGroupSharingSummaryEveryoneRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => ConversationGroupSharingSummaryEveryoneRole.Admin,
                "commenter" => ConversationGroupSharingSummaryEveryoneRole.Commenter,
                "editor" => ConversationGroupSharingSummaryEveryoneRole.Editor,
                "viewer" => ConversationGroupSharingSummaryEveryoneRole.Viewer,
                _ => null,
            };
        }
    }
}