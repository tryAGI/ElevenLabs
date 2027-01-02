
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum TicketArchivedEventResponseAuthorDiscriminatorType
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
    public static class TicketArchivedEventResponseAuthorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TicketArchivedEventResponseAuthorDiscriminatorType value)
        {
            return value switch
            {
                TicketArchivedEventResponseAuthorDiscriminatorType.AiAgent => "ai_agent",
                TicketArchivedEventResponseAuthorDiscriminatorType.HumanAgent => "human_agent",
                TicketArchivedEventResponseAuthorDiscriminatorType.Requester => "requester",
                TicketArchivedEventResponseAuthorDiscriminatorType.ThirdParty => "third_party",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TicketArchivedEventResponseAuthorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "ai_agent" => TicketArchivedEventResponseAuthorDiscriminatorType.AiAgent,
                "human_agent" => TicketArchivedEventResponseAuthorDiscriminatorType.HumanAgent,
                "requester" => TicketArchivedEventResponseAuthorDiscriminatorType.Requester,
                "third_party" => TicketArchivedEventResponseAuthorDiscriminatorType.ThirdParty,
                _ => null,
            };
        }
    }
}