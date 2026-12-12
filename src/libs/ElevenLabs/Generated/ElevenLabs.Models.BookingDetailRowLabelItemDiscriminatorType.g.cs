
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum BookingDetailRowLabelItemDiscriminatorType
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
    public static class BookingDetailRowLabelItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BookingDetailRowLabelItemDiscriminatorType value)
        {
            return value switch
            {
                BookingDetailRowLabelItemDiscriminatorType.Placeholder => "placeholder",
                BookingDetailRowLabelItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BookingDetailRowLabelItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => BookingDetailRowLabelItemDiscriminatorType.Placeholder,
                "text" => BookingDetailRowLabelItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}