
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType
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
    public static class PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedSIPColdConferenceTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                _ => null,
            };
        }
    }
}