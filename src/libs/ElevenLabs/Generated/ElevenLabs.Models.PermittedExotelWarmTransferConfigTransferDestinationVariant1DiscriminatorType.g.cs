
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType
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
    public static class PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType.Phone => "phone",
                PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable => "phone_dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType.Phone,
                "phone_dynamic_variable" => PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType.PhoneDynamicVariable,
                _ => null,
            };
        }
    }
}