
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType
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
    public static class PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic => "dynamic",
                PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic,
                "static" => PermittedPhoneNumberTransferCustomSipHeadersVariant1ItemDiscriminatorType.Static,
                _ => null,
            };
        }
    }
}