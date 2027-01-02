
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ReceptionTranscriptRole
    {
        /// <summary>
        ///
        /// </summary>
        Caller,
        /// <summary>
        ///
        /// </summary>
        Receptionist,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionTranscriptRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionTranscriptRole value)
        {
            return value switch
            {
                ReceptionTranscriptRole.Caller => "caller",
                ReceptionTranscriptRole.Receptionist => "receptionist",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionTranscriptRole? ToEnum(string value)
        {
            return value switch
            {
                "caller" => ReceptionTranscriptRole.Caller,
                "receptionist" => ReceptionTranscriptRole.Receptionist,
                _ => null,
            };
        }
    }
}