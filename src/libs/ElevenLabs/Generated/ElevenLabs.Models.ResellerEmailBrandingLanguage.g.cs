
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Default Value: en
    /// </summary>
    public enum ResellerEmailBrandingLanguage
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
    public static class ResellerEmailBrandingLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerEmailBrandingLanguage value)
        {
            return value switch
            {
                ResellerEmailBrandingLanguage.En => "en",
                ResellerEmailBrandingLanguage.PtBr => "pt-br",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerEmailBrandingLanguage? ToEnum(string value)
        {
            return value switch
            {
                "en" => ResellerEmailBrandingLanguage.En,
                "pt-br" => ResellerEmailBrandingLanguage.PtBr,
                _ => null,
            };
        }
    }
}