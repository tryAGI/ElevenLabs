
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum SmbGetResellerWelcomeEmailLanguage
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
    public static class SmbGetResellerWelcomeEmailLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SmbGetResellerWelcomeEmailLanguage value)
        {
            return value switch
            {
                SmbGetResellerWelcomeEmailLanguage.En => "en",
                SmbGetResellerWelcomeEmailLanguage.PtBr => "pt-br",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SmbGetResellerWelcomeEmailLanguage? ToEnum(string value)
        {
            return value switch
            {
                "en" => SmbGetResellerWelcomeEmailLanguage.En,
                "pt-br" => SmbGetResellerWelcomeEmailLanguage.PtBr,
                _ => null,
            };
        }
    }
}