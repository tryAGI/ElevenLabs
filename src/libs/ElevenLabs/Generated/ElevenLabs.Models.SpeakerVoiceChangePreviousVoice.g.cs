
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The speaker's `voice` before the update.
    /// </summary>
    public enum SpeakerVoiceChangePreviousVoice
    {
        /// <summary>
        ///
        /// </summary>
        Clone,
        /// <summary>
        ///
        /// </summary>
        Library,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpeakerVoiceChangePreviousVoiceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeakerVoiceChangePreviousVoice value)
        {
            return value switch
            {
                SpeakerVoiceChangePreviousVoice.Clone => "clone",
                SpeakerVoiceChangePreviousVoice.Library => "library",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeakerVoiceChangePreviousVoice? ToEnum(string value)
        {
            return value switch
            {
                "clone" => SpeakerVoiceChangePreviousVoice.Clone,
                "library" => SpeakerVoiceChangePreviousVoice.Library,
                _ => null,
            };
        }
    }
}