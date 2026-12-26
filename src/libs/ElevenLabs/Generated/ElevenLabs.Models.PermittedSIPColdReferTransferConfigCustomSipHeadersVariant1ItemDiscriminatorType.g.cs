
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Dynamic,
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic => "dynamic",
                PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic,
                "static" => PermittedSIPColdReferTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Static,
                _ => null,
            };
        }
    }
}