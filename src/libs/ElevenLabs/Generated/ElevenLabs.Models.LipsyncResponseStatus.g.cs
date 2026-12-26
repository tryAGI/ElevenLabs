
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// `preparing` while the media is fetched and prepared, `queued` while it waits for a lipsync worker, `processing` while it is lipsynced, `completed` once the lipsynced video is ready, `rejected` when the source can't be lipsynced (too long, no audio, unreadable) or the workspace hasn't enough credits for it, or `failed`.
    /// </summary>
    public enum LipsyncResponseStatus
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
        Preparing,
        /// <summary>
        ///
        /// </summary>
        Processing,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LipsyncResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LipsyncResponseStatus value)
        {
            return value switch
            {
                LipsyncResponseStatus.Completed => "completed",
                LipsyncResponseStatus.Failed => "failed",
                LipsyncResponseStatus.Preparing => "preparing",
                LipsyncResponseStatus.Processing => "processing",
                LipsyncResponseStatus.Queued => "queued",
                LipsyncResponseStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LipsyncResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => LipsyncResponseStatus.Completed,
                "failed" => LipsyncResponseStatus.Failed,
                "preparing" => LipsyncResponseStatus.Preparing,
                "processing" => LipsyncResponseStatus.Processing,
                "queued" => LipsyncResponseStatus.Queued,
                "rejected" => LipsyncResponseStatus.Rejected,
                _ => null,
            };
        }
    }
}