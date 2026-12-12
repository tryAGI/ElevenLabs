
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// What the dashboard preview needs besides the copy, worked out as the send would.
    /// </summary>
    public sealed partial class WelcomeEmailPreview
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brand_values")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> BrandValues { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_line")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FromLine { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProductName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logo_url")]
        public string? LogoUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brand_color")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BrandColor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("button_text_color")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ButtonTextColor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WelcomeEmailPreview" /> class.
        /// </summary>
        /// <param name="brandValues"></param>
        /// <param name="fromLine"></param>
        /// <param name="productName"></param>
        /// <param name="brandColor"></param>
        /// <param name="buttonTextColor"></param>
        /// <param name="logoUrl"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WelcomeEmailPreview(
            global::System.Collections.Generic.Dictionary<string, string> brandValues,
            string fromLine,
            string productName,
            string brandColor,
            string buttonTextColor,
            string? logoUrl)
        {
            this.BrandValues = brandValues ?? throw new global::System.ArgumentNullException(nameof(brandValues));
            this.FromLine = fromLine ?? throw new global::System.ArgumentNullException(nameof(fromLine));
            this.ProductName = productName ?? throw new global::System.ArgumentNullException(nameof(productName));
            this.LogoUrl = logoUrl;
            this.BrandColor = brandColor ?? throw new global::System.ArgumentNullException(nameof(brandColor));
            this.ButtonTextColor = buttonTextColor ?? throw new global::System.ArgumentNullException(nameof(buttonTextColor));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WelcomeEmailPreview" /> class.
        /// </summary>
        public WelcomeEmailPreview()
        {
        }

    }
}