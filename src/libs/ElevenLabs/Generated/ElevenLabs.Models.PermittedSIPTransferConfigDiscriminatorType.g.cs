
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedSIPTransferConfigDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        SipColdConferenceTransfer,
        /// <summary>
        ///
        /// </summary>
        SipColdReferTransfer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedSIPTransferConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedSIPTransferConfigDiscriminatorType value)
        {
            return value switch
            {
                PermittedSIPTransferConfigDiscriminatorType.SipColdConferenceTransfer => "sip_cold_conference_transfer",
                PermittedSIPTransferConfigDiscriminatorType.SipColdReferTransfer => "sip_cold_refer_transfer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedSIPTransferConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "sip_cold_conference_transfer" => PermittedSIPTransferConfigDiscriminatorType.SipColdConferenceTransfer,
                "sip_cold_refer_transfer" => PermittedSIPTransferConfigDiscriminatorType.SipColdReferTransfer,
                _ => null,
            };
        }
    }
}