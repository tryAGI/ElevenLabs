
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType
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
    public static class PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.SipUri => "sip_uri",
                PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.SipUriDynamicVariable => "sip_uri_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                "sip_uri" => PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.SipUri,
                "sip_uri_dynamic_variable" => PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType.SipUriDynamicVariable,
                _ => null,
            };
        }
    }
}