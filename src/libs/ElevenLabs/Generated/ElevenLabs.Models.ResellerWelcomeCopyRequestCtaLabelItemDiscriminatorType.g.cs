
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType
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
    public static class ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyRequestCtaLabelItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}