
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateTicketRequestRequesterVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Email,
        /// <summary>
        ///
        /// </summary>
        Slack,
        /// <summary>
        ///
        /// </summary>
        UserId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTicketRequestRequesterVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTicketRequestRequesterVariant1DiscriminatorType value)
        {
            return value switch
            {
                CreateTicketRequestRequesterVariant1DiscriminatorType.Email => "email",
                CreateTicketRequestRequesterVariant1DiscriminatorType.Slack => "slack",
                CreateTicketRequestRequesterVariant1DiscriminatorType.UserId => "user_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTicketRequestRequesterVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "email" => CreateTicketRequestRequesterVariant1DiscriminatorType.Email,
                "slack" => CreateTicketRequestRequesterVariant1DiscriminatorType.Slack,
                "user_id" => CreateTicketRequestRequesterVariant1DiscriminatorType.UserId,
                _ => null,
            };
        }
    }
}