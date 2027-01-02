
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ReceptionConversationDetailDirection
    {
        /// <summary>
        ///
        /// </summary>
        Inbound,
        /// <summary>
        ///
        /// </summary>
        Outbound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionConversationDetailDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionConversationDetailDirection value)
        {
            return value switch
            {
                ReceptionConversationDetailDirection.Inbound => "inbound",
                ReceptionConversationDetailDirection.Outbound => "outbound",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionConversationDetailDirection? ToEnum(string value)
        {
            return value switch
            {
                "inbound" => ReceptionConversationDetailDirection.Inbound,
                "outbound" => ReceptionConversationDetailDirection.Outbound,
                _ => null,
            };
        }
    }
}