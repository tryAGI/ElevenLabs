
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType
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
    public static class PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.SipUri => "sip_uri",
                PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.SipUriDynamicVariable => "sip_uri_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                "sip_uri" => PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.SipUri,
                "sip_uri_dynamic_variable" => PermittedSIPColdReferTransferConfigTransferDestinationVariant1DiscriminatorType.SipUriDynamicVariable,
                _ => null,
            };
        }
    }
}