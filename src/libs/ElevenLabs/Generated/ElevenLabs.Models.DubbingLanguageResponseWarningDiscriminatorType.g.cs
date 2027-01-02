
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum DubbingLanguageResponseWarningDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        LyricsNotPermitted,
        /// <summary>
        ///
        /// </summary>
        VoicesNotPermitted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DubbingLanguageResponseWarningDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingLanguageResponseWarningDiscriminatorType value)
        {
            return value switch
            {
                DubbingLanguageResponseWarningDiscriminatorType.LyricsNotPermitted => "lyrics_not_permitted",
                DubbingLanguageResponseWarningDiscriminatorType.VoicesNotPermitted => "voices_not_permitted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingLanguageResponseWarningDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "lyrics_not_permitted" => DubbingLanguageResponseWarningDiscriminatorType.LyricsNotPermitted,
                "voices_not_permitted" => DubbingLanguageResponseWarningDiscriminatorType.VoicesNotPermitted,
                _ => null,
            };
        }
    }
}