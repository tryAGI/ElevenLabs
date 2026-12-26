
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerEmailBrandingUpdateLanguage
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
    public static class ResellerEmailBrandingUpdateLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerEmailBrandingUpdateLanguage value)
        {
            return value switch
            {
                ResellerEmailBrandingUpdateLanguage.En => "en",
                ResellerEmailBrandingUpdateLanguage.PtBr => "pt-br",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerEmailBrandingUpdateLanguage? ToEnum(string value)
        {
            return value switch
            {
                "en" => ResellerEmailBrandingUpdateLanguage.En,
                "pt-br" => ResellerEmailBrandingUpdateLanguage.PtBr,
                _ => null,
            };
        }
    }
}