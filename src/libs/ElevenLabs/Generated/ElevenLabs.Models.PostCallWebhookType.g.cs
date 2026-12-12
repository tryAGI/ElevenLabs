
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PostCallWebhookType
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Transcript,
        /// <summary>
        ///
        /// </summary>
        UnredactedAudio,
        /// <summary>
        ///
        /// </summary>
        UnredactedTranscript,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PostCallWebhookTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PostCallWebhookType value)
        {
            return value switch
            {
                PostCallWebhookType.Audio => "audio",
                PostCallWebhookType.Transcript => "transcript",
                PostCallWebhookType.UnredactedAudio => "unredacted_audio",
                PostCallWebhookType.UnredactedTranscript => "unredacted_transcript",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PostCallWebhookType? ToEnum(string value)
        {
            return value switch
            {
                "audio" => PostCallWebhookType.Audio,
                "transcript" => PostCallWebhookType.Transcript,
                "unredacted_audio" => PostCallWebhookType.UnredactedAudio,
                "unredacted_transcript" => PostCallWebhookType.UnredactedTranscript,
                _ => null,
            };
        }
    }
}