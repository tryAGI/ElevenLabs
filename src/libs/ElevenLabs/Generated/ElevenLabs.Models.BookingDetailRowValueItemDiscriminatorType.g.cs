
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum BookingDetailRowValueItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Placeholder,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BookingDetailRowValueItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BookingDetailRowValueItemDiscriminatorType value)
        {
            return value switch
            {
                BookingDetailRowValueItemDiscriminatorType.Placeholder => "placeholder",
                BookingDetailRowValueItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BookingDetailRowValueItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => BookingDetailRowValueItemDiscriminatorType.Placeholder,
                "text" => BookingDetailRowValueItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}