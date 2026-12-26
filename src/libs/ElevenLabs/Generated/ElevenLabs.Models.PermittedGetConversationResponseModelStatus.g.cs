
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedGetConversationResponseModelStatus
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
    public static class PermittedGetConversationResponseModelStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedGetConversationResponseModelStatus value)
        {
            return value switch
            {
                PermittedGetConversationResponseModelStatus.Done => "done",
                PermittedGetConversationResponseModelStatus.Failed => "failed",
                PermittedGetConversationResponseModelStatus.InProgress => "in-progress",
                PermittedGetConversationResponseModelStatus.Initiated => "initiated",
                PermittedGetConversationResponseModelStatus.Processing => "processing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedGetConversationResponseModelStatus? ToEnum(string value)
        {
            return value switch
            {
                "done" => PermittedGetConversationResponseModelStatus.Done,
                "failed" => PermittedGetConversationResponseModelStatus.Failed,
                "in-progress" => PermittedGetConversationResponseModelStatus.InProgress,
                "initiated" => PermittedGetConversationResponseModelStatus.Initiated,
                "processing" => PermittedGetConversationResponseModelStatus.Processing,
                _ => null,
            };
        }
    }
}