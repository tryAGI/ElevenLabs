
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The speaker's `voice` after the update.
    /// </summary>
    public enum SpeakerVoiceChangeVoice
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
    public static class SpeakerVoiceChangeVoiceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeakerVoiceChangeVoice value)
        {
            return value switch
            {
                SpeakerVoiceChangeVoice.Clone => "clone",
                SpeakerVoiceChangeVoice.Library => "library",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeakerVoiceChangeVoice? ToEnum(string value)
        {
            return value switch
            {
                "clone" => SpeakerVoiceChangeVoice.Clone,
                "library" => SpeakerVoiceChangeVoice.Library,
                _ => null,
            };
        }
    }
}