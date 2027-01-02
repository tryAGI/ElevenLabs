
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum SmbUpdateResellerWelcomeEmailLanguage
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
    public static class SmbUpdateResellerWelcomeEmailLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SmbUpdateResellerWelcomeEmailLanguage value)
        {
            return value switch
            {
                SmbUpdateResellerWelcomeEmailLanguage.En => "en",
                SmbUpdateResellerWelcomeEmailLanguage.PtBr => "pt-br",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SmbUpdateResellerWelcomeEmailLanguage? ToEnum(string value)
        {
            return value switch
            {
                "en" => SmbUpdateResellerWelcomeEmailLanguage.En,
                "pt-br" => SmbUpdateResellerWelcomeEmailLanguage.PtBr,
                _ => null,
            };
        }
    }
}