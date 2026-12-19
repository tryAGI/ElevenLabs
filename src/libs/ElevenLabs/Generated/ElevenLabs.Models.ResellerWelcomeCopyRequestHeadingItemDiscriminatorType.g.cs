
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyRequestHeadingItemDiscriminatorType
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
    public static class ResellerWelcomeCopyRequestHeadingItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyRequestHeadingItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyRequestHeadingItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyRequestHeadingItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyRequestHeadingItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyRequestHeadingItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyRequestHeadingItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}