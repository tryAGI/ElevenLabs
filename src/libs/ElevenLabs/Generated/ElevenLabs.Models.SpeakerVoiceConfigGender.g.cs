
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum SpeakerVoiceConfigGender
    {
        /// <summary>
        ///
        /// </summary>
        Female,
        /// <summary>
        ///
        /// </summary>
        Male,
        /// <summary>
        ///
        /// </summary>
        Neutral,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpeakerVoiceConfigGenderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeakerVoiceConfigGender value)
        {
            return value switch
            {
                SpeakerVoiceConfigGender.Female => "female",
                SpeakerVoiceConfigGender.Male => "male",
                SpeakerVoiceConfigGender.Neutral => "neutral",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeakerVoiceConfigGender? ToEnum(string value)
        {
            return value switch
            {
                "female" => SpeakerVoiceConfigGender.Female,
                "male" => SpeakerVoiceConfigGender.Male,
                "neutral" => SpeakerVoiceConfigGender.Neutral,
                _ => null,
            };
        }
    }
}