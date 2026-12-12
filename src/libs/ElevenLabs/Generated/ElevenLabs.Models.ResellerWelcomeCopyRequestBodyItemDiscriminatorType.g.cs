
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyRequestBodyItemDiscriminatorType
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
    public static class ResellerWelcomeCopyRequestBodyItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyRequestBodyItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyRequestBodyItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyRequestBodyItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyRequestBodyItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyRequestBodyItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyRequestBodyItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}