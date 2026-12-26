
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Phone,
        /// <summary>
        ///
        /// </summary>
        PhoneDynamicVariable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedTwilioWarmConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                _ => null,
            };
        }
    }
}