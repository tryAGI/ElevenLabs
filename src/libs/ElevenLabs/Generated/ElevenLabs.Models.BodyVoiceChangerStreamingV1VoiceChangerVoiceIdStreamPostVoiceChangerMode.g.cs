
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
    /// Default Value: speech
    /// </summary>
    public enum BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode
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
    public static class BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode value)
        {
            return value switch
            {
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode.Singing => "singing",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode.Speech => "speech",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode? ToEnum(string value)
        {
            return value switch
            {
                "singing" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode.Singing,
                "speech" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostVoiceChangerMode.Speech,
                _ => null,
            };
        }
    }
}