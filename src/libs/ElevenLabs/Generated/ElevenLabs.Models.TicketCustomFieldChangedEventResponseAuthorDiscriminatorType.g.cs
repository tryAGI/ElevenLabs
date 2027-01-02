
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum TicketCustomFieldChangedEventResponseAuthorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AiAgent,
        /// <summary>
        ///
        /// </summary>
        HumanAgent,
        /// <summary>
        ///
        /// </summary>
        Requester,
        /// <summary>
        ///
        /// </summary>
        ThirdParty,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TicketCustomFieldChangedEventResponseAuthorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TicketCustomFieldChangedEventResponseAuthorDiscriminatorType value)
        {
            return value switch
            {
                TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.AiAgent => "ai_agent",
                TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.HumanAgent => "human_agent",
                TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.Requester => "requester",
                TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.ThirdParty => "third_party",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TicketCustomFieldChangedEventResponseAuthorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "ai_agent" => TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.AiAgent,
                "human_agent" => TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.HumanAgent,
                "requester" => TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.Requester,
                "third_party" => TicketCustomFieldChangedEventResponseAuthorDiscriminatorType.ThirdParty,
                _ => null,
            };
        }
    }
}