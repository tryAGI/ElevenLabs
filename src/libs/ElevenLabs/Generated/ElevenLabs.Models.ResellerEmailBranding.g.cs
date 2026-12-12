
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Per-reseller email settings. Not on the branding or experience requests: dedicated routes write it.
    /// </summary>
    public sealed partial class ResellerEmailBranding
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brand_color")]
        public string? BrandColor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("button_text_color")]
        public string? ButtonTextColor { get; set; }

        /// <summary>
        /// Default Value: en
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ResellerEmailBrandingLanguageJsonConverter))]
        public global::ElevenLabs.ResellerEmailBrandingLanguage? Language { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerEmailBranding" /> class.
        /// </summary>
        /// <param name="brandColor"></param>
        /// <param name="buttonTextColor"></param>
        /// <param name="language">
        /// Default Value: en
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerEmailBranding(
            string? brandColor,
            string? buttonTextColor,
            global::ElevenLabs.ResellerEmailBrandingLanguage? language)
        {
            this.BrandColor = brandColor;
            this.ButtonTextColor = buttonTextColor;
            this.Language = language;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerEmailBranding" /> class.
        /// </summary>
        public ResellerEmailBranding()
        {
        }

    }
}