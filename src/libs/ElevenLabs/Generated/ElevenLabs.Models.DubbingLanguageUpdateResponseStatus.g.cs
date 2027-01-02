
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Lifecycle status: `queued` (waiting on the project to be ready, or on a worker), `processing` while it is being dubbed, `completed` once its output is available, `stale` when the transcript changed after the output was produced, or `failed`.
    /// </summary>
    public enum DubbingLanguageUpdateResponseStatus
    {
        /// <summary>
        /// `queued` (waiting on the project to be ready, or on a worker), `processing` while it is being dubbed, `completed` once its output is available, `stale` when the transcript changed after the output was produced, or `failed`.
        /// </summary>
        Completed,
        /// <summary>
        /// `queued` (waiting on the project to be ready, or on a worker), `processing` while it is being dubbed, `completed` once its output is available, `stale` when the transcript changed after the output was produced, or `failed`.
        /// </summary>
        Failed,
        /// <summary>
        /// `queued` (waiting on the project to be ready, or on a worker), `processing` while it is being dubbed, `completed` once its output is available, `stale` when the transcript changed after the output was produced, or `failed`.
        /// </summary>
        Processing,
        /// <summary>
        /// `queued` (waiting on the project to be ready, or on a worker), `processing` while it is being dubbed, `completed` once its output is available, `stale` when the transcript changed after the output was produced, or `failed`.
        /// </summary>
        Queued,
        /// <summary>
        /// `queued` (waiting on the project to be ready, or on a worker), `processing` while it is being dubbed, `completed` once its output is available, `stale` when the transcript changed after the output was produced, or `failed`.
        /// </summary>
        Stale,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DubbingLanguageUpdateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingLanguageUpdateResponseStatus value)
        {
            return value switch
            {
                DubbingLanguageUpdateResponseStatus.Completed => "completed",
                DubbingLanguageUpdateResponseStatus.Failed => "failed",
                DubbingLanguageUpdateResponseStatus.Processing => "processing",
                DubbingLanguageUpdateResponseStatus.Queued => "queued",
                DubbingLanguageUpdateResponseStatus.Stale => "stale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingLanguageUpdateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => DubbingLanguageUpdateResponseStatus.Completed,
                "failed" => DubbingLanguageUpdateResponseStatus.Failed,
                "processing" => DubbingLanguageUpdateResponseStatus.Processing,
                "queued" => DubbingLanguageUpdateResponseStatus.Queued,
                "stale" => DubbingLanguageUpdateResponseStatus.Stale,
                _ => null,
            };
        }
    }
}