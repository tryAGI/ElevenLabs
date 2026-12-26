
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum SpeakerVoiceConfigVoice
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
    public static class SpeakerVoiceConfigVoiceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeakerVoiceConfigVoice value)
        {
            return value switch
            {
                SpeakerVoiceConfigVoice.Clone => "clone",
                SpeakerVoiceConfigVoice.Library => "library",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeakerVoiceConfigVoice? ToEnum(string value)
        {
            return value switch
            {
                "clone" => SpeakerVoiceConfigVoice.Clone,
                "library" => SpeakerVoiceConfigVoice.Library,
                _ => null,
            };
        }
    }
}