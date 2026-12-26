
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyCtaLabelItemDiscriminatorType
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
    public static class ResellerWelcomeCopyCtaLabelItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyCtaLabelItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyCtaLabelItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyCtaLabelItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyCtaLabelItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyCtaLabelItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyCtaLabelItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}