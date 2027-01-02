
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedTransferRuleProviderConfigDiscriminatorType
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
    public static class PermittedTransferRuleProviderConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedTransferRuleProviderConfigDiscriminatorType value)
        {
            return value switch
            {
                PermittedTransferRuleProviderConfigDiscriminatorType.Exotel => "exotel",
                PermittedTransferRuleProviderConfigDiscriminatorType.SipTrunk => "sip_trunk",
                PermittedTransferRuleProviderConfigDiscriminatorType.Twilio => "twilio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedTransferRuleProviderConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "exotel" => PermittedTransferRuleProviderConfigDiscriminatorType.Exotel,
                "sip_trunk" => PermittedTransferRuleProviderConfigDiscriminatorType.SipTrunk,
                "twilio" => PermittedTransferRuleProviderConfigDiscriminatorType.Twilio,
                _ => null,
            };
        }
    }
}