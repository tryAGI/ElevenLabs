
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ReceptionConversationStatus
    {
        /// <summary>
        ///
        /// </summary>
        Done,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Initiated,
        /// <summary>
        ///
        /// </summary>
        Processing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionConversationStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionConversationStatus value)
        {
            return value switch
            {
                ReceptionConversationStatus.Done => "done",
                ReceptionConversationStatus.Failed => "failed",
                ReceptionConversationStatus.InProgress => "in-progress",
                ReceptionConversationStatus.Initiated => "initiated",
                ReceptionConversationStatus.Processing => "processing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionConversationStatus? ToEnum(string value)
        {
            return value switch
            {
                "done" => ReceptionConversationStatus.Done,
                "failed" => ReceptionConversationStatus.Failed,
                "in-progress" => ReceptionConversationStatus.InProgress,
                "initiated" => ReceptionConversationStatus.Initiated,
                "processing" => ReceptionConversationStatus.Processing,
                _ => null,
            };
        }
    }
}