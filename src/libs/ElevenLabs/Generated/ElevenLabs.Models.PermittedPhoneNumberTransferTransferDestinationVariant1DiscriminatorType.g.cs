
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Phone,
        /// <summary>
        ///
        /// </summary>
        PhoneDynamicVariable,
        /// <summary>
        ///
        /// </summary>
        SipUri,
        /// <summary>
        ///
        /// </summary>
        SipUriDynamicVariable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.SipUri => "sip_uri",
                PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.SipUriDynamicVariable => "sip_uri_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                "sip_uri" => PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.SipUri,
                "sip_uri_dynamic_variable" => PermittedPhoneNumberTransferTransferDestinationVariant1DiscriminatorType.SipUriDynamicVariable,
                _ => null,
            };
        }
    }
}