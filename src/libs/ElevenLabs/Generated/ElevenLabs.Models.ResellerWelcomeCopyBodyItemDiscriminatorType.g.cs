
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyBodyItemDiscriminatorType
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
    public static class ResellerWelcomeCopyBodyItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyBodyItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyBodyItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyBodyItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyBodyItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyBodyItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyBodyItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}