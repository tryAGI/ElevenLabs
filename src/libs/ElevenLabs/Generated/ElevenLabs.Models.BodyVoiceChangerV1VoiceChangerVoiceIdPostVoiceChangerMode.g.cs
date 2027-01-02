
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
    /// Default Value: speech
    /// </summary>
    public enum BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode
    {
        /// <summary>
        ///
        /// </summary>
        Singing,
        /// <summary>
        ///
        /// </summary>
        Speech,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode value)
        {
            return value switch
            {
                BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode.Singing => "singing",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode.Speech => "speech",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? ToEnum(string value)
        {
            return value switch
            {
                "singing" => BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode.Singing,
                "speech" => BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode.Speech,
                _ => null,
            };
        }
    }
}