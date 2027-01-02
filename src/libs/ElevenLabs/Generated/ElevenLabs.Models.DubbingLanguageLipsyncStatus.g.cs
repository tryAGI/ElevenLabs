
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// `pending` while the project's video is still being stored, `processing` while it is made, then `completed` or `failed`. `rejected` when the video can't be lipsynced, such as one longer than the maximum duration or without audio, or the workspace hasn't enough credits for it.
    /// </summary>
    public enum DubbingLanguageLipsyncStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Processing,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DubbingLanguageLipsyncStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingLanguageLipsyncStatus value)
        {
            return value switch
            {
                DubbingLanguageLipsyncStatus.Completed => "completed",
                DubbingLanguageLipsyncStatus.Failed => "failed",
                DubbingLanguageLipsyncStatus.Pending => "pending",
                DubbingLanguageLipsyncStatus.Processing => "processing",
                DubbingLanguageLipsyncStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingLanguageLipsyncStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => DubbingLanguageLipsyncStatus.Completed,
                "failed" => DubbingLanguageLipsyncStatus.Failed,
                "pending" => DubbingLanguageLipsyncStatus.Pending,
                "processing" => DubbingLanguageLipsyncStatus.Processing,
                "rejected" => DubbingLanguageLipsyncStatus.Rejected,
                _ => null,
            };
        }
    }
}