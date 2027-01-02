
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType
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
    public static class PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType.Dynamic => "dynamic",
                PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType.Dynamic,
                "static" => PermittedPhoneNumberTransferPostDialDigitsVariant1DiscriminatorType.Static,
                _ => null,
            };
        }
    }
}