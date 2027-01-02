
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The email branding fields, each checked alone; the PUT merges them over the stored ones.
    /// </summary>
    public sealed partial class ResellerEmailBrandingUpdate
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public global::ElevenLabs.ResellerEmailBrandingUpdateLanguage? Language { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerEmailBrandingUpdate" /> class.
        /// </summary>
        /// <param name="brandColor"></param>
        /// <param name="buttonTextColor"></param>
        /// <param name="language"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerEmailBrandingUpdate(
            string? brandColor,
            string? buttonTextColor,
            global::ElevenLabs.ResellerEmailBrandingUpdateLanguage? language)
        {
            this.BrandColor = brandColor;
            this.ButtonTextColor = buttonTextColor;
            this.Language = language;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerEmailBrandingUpdate" /> class.
        /// </summary>
        public ResellerEmailBrandingUpdate()
        {
        }

    }
}