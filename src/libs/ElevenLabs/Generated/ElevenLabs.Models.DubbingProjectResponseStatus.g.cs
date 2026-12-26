
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Lifecycle status of the project: `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
    /// </summary>
    public enum DubbingProjectResponseStatus
    {
        /// <summary>
        /// `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
        /// </summary>
        Failed,
        /// <summary>
        /// `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
        /// </summary>
        Preparing,
        /// <summary>
        /// `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
        /// </summary>
        Processing,
        /// <summary>
        /// `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
        /// </summary>
        Queued,
        /// <summary>
        /// `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
        /// </summary>
        Ready,
        /// <summary>
        /// `queued` before the source is picked up, `preparing` while it is transcribed, `ready` once transcription is done and language targets can start, `failed`, or `rejected` when content moderation flagged the source. A project is never reported as `processing` — that value belongs to language targets.
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DubbingProjectResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingProjectResponseStatus value)
        {
            return value switch
            {
                DubbingProjectResponseStatus.Failed => "failed",
                DubbingProjectResponseStatus.Preparing => "preparing",
                DubbingProjectResponseStatus.Processing => "processing",
                DubbingProjectResponseStatus.Queued => "queued",
                DubbingProjectResponseStatus.Ready => "ready",
                DubbingProjectResponseStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingProjectResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => DubbingProjectResponseStatus.Failed,
                "preparing" => DubbingProjectResponseStatus.Preparing,
                "processing" => DubbingProjectResponseStatus.Processing,
                "queued" => DubbingProjectResponseStatus.Queued,
                "ready" => DubbingProjectResponseStatus.Ready,
                "rejected" => DubbingProjectResponseStatus.Rejected,
                _ => null,
            };
        }
    }
}