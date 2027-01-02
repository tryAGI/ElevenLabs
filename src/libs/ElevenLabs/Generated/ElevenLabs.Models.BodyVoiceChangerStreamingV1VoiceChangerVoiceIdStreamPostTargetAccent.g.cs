
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent
    {
        /// <summary>
        ///
        /// </summary>
        American,
        /// <summary>
        ///
        /// </summary>
        Australian,
        /// <summary>
        ///
        /// </summary>
        British,
        /// <summary>
        ///
        /// </summary>
        Canadian,
        /// <summary>
        ///
        /// </summary>
        Indian,
        /// <summary>
        ///
        /// </summary>
        Nigerian,
        /// <summary>
        ///
        /// </summary>
        Scottish,
        /// <summary>
        ///
        /// </summary>
        SouthAfrican,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent value)
        {
            return value switch
            {
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.American => "american",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Australian => "australian",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.British => "british",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Canadian => "canadian",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Indian => "indian",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Nigerian => "nigerian",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Scottish => "scottish",
                BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.SouthAfrican => "south_african",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent? ToEnum(string value)
        {
            return value switch
            {
                "american" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.American,
                "australian" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Australian,
                "british" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.British,
                "canadian" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Canadian,
                "indian" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Indian,
                "nigerian" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Nigerian,
                "scottish" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.Scottish,
                "south_african" => BodyVoiceChangerStreamingV1VoiceChangerVoiceIdStreamPostTargetAccent.SouthAfrican,
                _ => null,
            };
        }
    }
}