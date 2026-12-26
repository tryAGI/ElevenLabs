
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType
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
    public static class PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                _ => null,
            };
        }
    }
}