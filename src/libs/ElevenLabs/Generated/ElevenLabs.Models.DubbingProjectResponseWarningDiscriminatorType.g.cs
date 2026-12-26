
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum DubbingProjectResponseWarningDiscriminatorType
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
    public static class DubbingProjectResponseWarningDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingProjectResponseWarningDiscriminatorType value)
        {
            return value switch
            {
                DubbingProjectResponseWarningDiscriminatorType.LyricsNotPermitted => "lyrics_not_permitted",
                DubbingProjectResponseWarningDiscriminatorType.VoicesNotPermitted => "voices_not_permitted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingProjectResponseWarningDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "lyrics_not_permitted" => DubbingProjectResponseWarningDiscriminatorType.LyricsNotPermitted,
                "voices_not_permitted" => DubbingProjectResponseWarningDiscriminatorType.VoicesNotPermitted,
                _ => null,
            };
        }
    }
}