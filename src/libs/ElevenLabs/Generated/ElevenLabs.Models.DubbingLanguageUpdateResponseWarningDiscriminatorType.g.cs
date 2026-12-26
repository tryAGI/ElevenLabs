
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum DubbingLanguageUpdateResponseWarningDiscriminatorType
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
    public static class DubbingLanguageUpdateResponseWarningDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingLanguageUpdateResponseWarningDiscriminatorType value)
        {
            return value switch
            {
                DubbingLanguageUpdateResponseWarningDiscriminatorType.LyricsNotPermitted => "lyrics_not_permitted",
                DubbingLanguageUpdateResponseWarningDiscriminatorType.VoicesNotPermitted => "voices_not_permitted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingLanguageUpdateResponseWarningDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "lyrics_not_permitted" => DubbingLanguageUpdateResponseWarningDiscriminatorType.LyricsNotPermitted,
                "voices_not_permitted" => DubbingLanguageUpdateResponseWarningDiscriminatorType.VoicesNotPermitted,
                _ => null,
            };
        }
    }
}