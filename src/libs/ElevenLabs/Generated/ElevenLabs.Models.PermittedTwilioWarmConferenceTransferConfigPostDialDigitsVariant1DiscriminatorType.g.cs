
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Dynamic,
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType.Dynamic => "dynamic",
                PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType.Dynamic,
                "static" => PermittedTwilioWarmConferenceTransferConfigPostDialDigitsVariant1DiscriminatorType.Static,
                _ => null,
            };
        }
    }
}