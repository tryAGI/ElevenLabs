
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyRequestGreetingItemDiscriminatorType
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
    public static class ResellerWelcomeCopyRequestGreetingItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyRequestGreetingItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyRequestGreetingItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyRequestGreetingItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyRequestGreetingItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyRequestGreetingItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyRequestGreetingItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}