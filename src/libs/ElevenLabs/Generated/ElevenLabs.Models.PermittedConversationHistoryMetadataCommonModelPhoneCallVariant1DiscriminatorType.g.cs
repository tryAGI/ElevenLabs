
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Exotel,
        /// <summary>
        ///
        /// </summary>
        SipTrunking,
        /// <summary>
        ///
        /// </summary>
        Twilio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType.Exotel => "exotel",
                PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType.SipTrunking => "sip_trunking",
                PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType.Twilio => "twilio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "exotel" => PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType.Exotel,
                "sip_trunking" => PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType.SipTrunking,
                "twilio" => PermittedConversationHistoryMetadataCommonModelPhoneCallVariant1DiscriminatorType.Twilio,
                _ => null,
            };
        }
    }
}