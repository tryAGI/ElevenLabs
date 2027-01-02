
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// How the receptionist hands a call over.<br/>
    /// Default Value: standard
    /// </summary>
    public enum ReceptionTransferMethod
    {
        /// <summary>
        ///
        /// </summary>
        SipRefer,
        /// <summary>
        ///
        /// </summary>
        Standard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionTransferMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionTransferMethod value)
        {
            return value switch
            {
                ReceptionTransferMethod.SipRefer => "sip_refer",
                ReceptionTransferMethod.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionTransferMethod? ToEnum(string value)
        {
            return value switch
            {
                "sip_refer" => ReceptionTransferMethod.SipRefer,
                "standard" => ReceptionTransferMethod.Standard,
                _ => null,
            };
        }
    }
}