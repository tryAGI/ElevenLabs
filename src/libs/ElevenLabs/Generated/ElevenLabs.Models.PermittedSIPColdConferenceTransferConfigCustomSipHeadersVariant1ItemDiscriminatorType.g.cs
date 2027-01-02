
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType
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
    public static class PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic => "dynamic",
                PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic,
                "static" => PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType.Static,
                _ => null,
            };
        }
    }
}