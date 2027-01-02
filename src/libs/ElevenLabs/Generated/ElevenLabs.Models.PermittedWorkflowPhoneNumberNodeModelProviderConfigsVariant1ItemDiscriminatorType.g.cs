
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Exotel,
        /// <summary>
        ///
        /// </summary>
        SipTrunk,
        /// <summary>
        ///
        /// </summary>
        Twilio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType.Exotel => "exotel",
                PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType.SipTrunk => "sip_trunk",
                PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType.Twilio => "twilio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "exotel" => PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType.Exotel,
                "sip_trunk" => PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType.SipTrunk,
                "twilio" => PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType.Twilio,
                _ => null,
            };
        }
    }
}