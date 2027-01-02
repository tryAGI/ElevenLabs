
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType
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
    public static class PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedTwilioColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                _ => null,
            };
        }
    }
}