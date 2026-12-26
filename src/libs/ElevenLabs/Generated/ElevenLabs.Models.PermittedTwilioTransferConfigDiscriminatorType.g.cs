
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedTwilioTransferConfigDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        TwilioColdBlindTransfer,
        /// <summary>
        ///
        /// </summary>
        TwilioWarmConferenceTransfer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedTwilioTransferConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedTwilioTransferConfigDiscriminatorType value)
        {
            return value switch
            {
                PermittedTwilioTransferConfigDiscriminatorType.TwilioColdBlindTransfer => "twilio_cold_blind_transfer",
                PermittedTwilioTransferConfigDiscriminatorType.TwilioWarmConferenceTransfer => "twilio_warm_conference_transfer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedTwilioTransferConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "twilio_cold_blind_transfer" => PermittedTwilioTransferConfigDiscriminatorType.TwilioColdBlindTransfer,
                "twilio_warm_conference_transfer" => PermittedTwilioTransferConfigDiscriminatorType.TwilioWarmConferenceTransfer,
                _ => null,
            };
        }
    }
}