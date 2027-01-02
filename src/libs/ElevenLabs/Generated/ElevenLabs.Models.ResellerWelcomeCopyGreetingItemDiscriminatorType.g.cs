
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyGreetingItemDiscriminatorType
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
    public static class ResellerWelcomeCopyGreetingItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyGreetingItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyGreetingItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyGreetingItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyGreetingItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyGreetingItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyGreetingItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}