
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent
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
    public static class BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent value)
        {
            return value switch
            {
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.American => "american",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Australian => "australian",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.British => "british",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Canadian => "canadian",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Indian => "indian",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Nigerian => "nigerian",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Scottish => "scottish",
                BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.SouthAfrican => "south_african",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? ToEnum(string value)
        {
            return value switch
            {
                "american" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.American,
                "australian" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Australian,
                "british" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.British,
                "canadian" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Canadian,
                "indian" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Indian,
                "nigerian" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Nigerian,
                "scottish" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.Scottish,
                "south_african" => BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent.SouthAfrican,
                _ => null,
            };
        }
    }
}