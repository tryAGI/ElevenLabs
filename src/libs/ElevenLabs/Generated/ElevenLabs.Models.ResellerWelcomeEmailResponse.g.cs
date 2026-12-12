
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerWelcomeEmailResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("copy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ResellerWelcomeCopy Copy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_default")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsDefault { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ResellerWelcomeEmailResponseLanguageJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ResellerWelcomeEmailResponseLanguage Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_placeholders")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedPlaceholders { get; set; }

        /// <summary>
        /// What the dashboard preview needs besides the copy, worked out as the send would.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preview")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.WelcomeEmailPreview Preview { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWelcomeEmailResponse" /> class.
        /// </summary>
        /// <param name="copy"></param>
        /// <param name="isDefault"></param>
        /// <param name="language"></param>
        /// <param name="allowedPlaceholders"></param>
        /// <param name="preview">
        /// What the dashboard preview needs besides the copy, worked out as the send would.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerWelcomeEmailResponse(
            global::ElevenLabs.ResellerWelcomeCopy copy,
            bool isDefault,
            global::ElevenLabs.ResellerWelcomeEmailResponseLanguage language,
            global::System.Collections.Generic.IList<string> allowedPlaceholders,
            global::ElevenLabs.WelcomeEmailPreview preview)
        {
            this.Copy = copy ?? throw new global::System.ArgumentNullException(nameof(copy));
            this.IsDefault = isDefault;
            this.Language = language;
            this.AllowedPlaceholders = allowedPlaceholders ?? throw new global::System.ArgumentNullException(nameof(allowedPlaceholders));
            this.Preview = preview ?? throw new global::System.ArgumentNullException(nameof(preview));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWelcomeEmailResponse" /> class.
        /// </summary>
        public ResellerWelcomeEmailResponse()
        {
        }

    }
}