
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedExotelTransferConfigDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ExotelColdBlindTransfer,
        /// <summary>
        ///
        /// </summary>
        ExotelWarmTransfer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedExotelTransferConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedExotelTransferConfigDiscriminatorType value)
        {
            return value switch
            {
                PermittedExotelTransferConfigDiscriminatorType.ExotelColdBlindTransfer => "exotel_cold_blind_transfer",
                PermittedExotelTransferConfigDiscriminatorType.ExotelWarmTransfer => "exotel_warm_transfer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedExotelTransferConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "exotel_cold_blind_transfer" => PermittedExotelTransferConfigDiscriminatorType.ExotelColdBlindTransfer,
                "exotel_warm_transfer" => PermittedExotelTransferConfigDiscriminatorType.ExotelWarmTransfer,
                _ => null,
            };
        }
    }
}