
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeEmailResponseLanguage
    {
        /// <summary>
        ///
        /// </summary>
        En,
        /// <summary>
        ///
        /// </summary>
        PtBr,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResellerWelcomeEmailResponseLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeEmailResponseLanguage value)
        {
            return value switch
            {
                ResellerWelcomeEmailResponseLanguage.En => "en",
                ResellerWelcomeEmailResponseLanguage.PtBr => "pt-br",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeEmailResponseLanguage? ToEnum(string value)
        {
            return value switch
            {
                "en" => ResellerWelcomeEmailResponseLanguage.En,
                "pt-br" => ResellerWelcomeEmailResponseLanguage.PtBr,
                _ => null,
            };
        }
    }
}