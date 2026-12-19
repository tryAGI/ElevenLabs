
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ReceptionConversationDirection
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
    public static class ReceptionConversationDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionConversationDirection value)
        {
            return value switch
            {
                ReceptionConversationDirection.Inbound => "inbound",
                ReceptionConversationDirection.Outbound => "outbound",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionConversationDirection? ToEnum(string value)
        {
            return value switch
            {
                "inbound" => ReceptionConversationDirection.Inbound,
                "outbound" => ReceptionConversationDirection.Outbound,
                _ => null,
            };
        }
    }
}