
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum SmbResetResellerWelcomeEmailLanguage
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
    public static class SmbResetResellerWelcomeEmailLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SmbResetResellerWelcomeEmailLanguage value)
        {
            return value switch
            {
                SmbResetResellerWelcomeEmailLanguage.En => "en",
                SmbResetResellerWelcomeEmailLanguage.PtBr => "pt-br",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SmbResetResellerWelcomeEmailLanguage? ToEnum(string value)
        {
            return value switch
            {
                "en" => SmbResetResellerWelcomeEmailLanguage.En,
                "pt-br" => SmbResetResellerWelcomeEmailLanguage.PtBr,
                _ => null,
            };
        }
    }
}