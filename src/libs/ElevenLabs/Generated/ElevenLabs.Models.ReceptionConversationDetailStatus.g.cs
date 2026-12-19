
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ReceptionConversationDetailStatus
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
    public static class ReceptionConversationDetailStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionConversationDetailStatus value)
        {
            return value switch
            {
                ReceptionConversationDetailStatus.Done => "done",
                ReceptionConversationDetailStatus.Failed => "failed",
                ReceptionConversationDetailStatus.InProgress => "in-progress",
                ReceptionConversationDetailStatus.Initiated => "initiated",
                ReceptionConversationDetailStatus.Processing => "processing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionConversationDetailStatus? ToEnum(string value)
        {
            return value switch
            {
                "done" => ReceptionConversationDetailStatus.Done,
                "failed" => ReceptionConversationDetailStatus.Failed,
                "in-progress" => ReceptionConversationDetailStatus.InProgress,
                "initiated" => ReceptionConversationDetailStatus.Initiated,
                "processing" => ReceptionConversationDetailStatus.Processing,
                _ => null,
            };
        }
    }
}