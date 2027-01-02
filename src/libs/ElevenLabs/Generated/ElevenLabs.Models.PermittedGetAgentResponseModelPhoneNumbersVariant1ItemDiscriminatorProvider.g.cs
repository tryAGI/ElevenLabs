
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider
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
    public static class PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider value)
        {
            return value switch
            {
                PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Exotel => "exotel",
                PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.SipTrunk => "sip_trunk",
                PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Twilio => "twilio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider? ToEnum(string value)
        {
            return value switch
            {
                "exotel" => PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Exotel,
                "sip_trunk" => PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.SipTrunk,
                "twilio" => PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Twilio,
                _ => null,
            };
        }
    }
}