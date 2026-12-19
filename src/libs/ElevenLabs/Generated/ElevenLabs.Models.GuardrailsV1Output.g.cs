
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GuardrailsV1Output
    {
        /// <summary>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("focus")]
        public global::ElevenLabs.FocusGuardrail? Focus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_injection")]
        public global::ElevenLabs.PromptInjectionGuardrail? PromptInjection { get; set; }

        /// <summary>
        /// Flags caller audio as synthetic. There is no configurable trigger action.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("synthetic_voice")]
        public global::ElevenLabs.SyntheticVoiceGuardrail? SyntheticVoice { get; set; }

        /// <summary>
        /// Flags caller audio as human. There is no configurable trigger action.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("human_voice")]
        public global::ElevenLabs.HumanVoiceGuardrail? HumanVoice { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public global::ElevenLabs.ContentGuardrailOutput? Content { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moderation")]
        public global::ElevenLabs.ModerationGuardrailOutput? Moderation { get; set; }

        /// <summary>
        /// Container for custom guardrails, matching ModerationGuardrail pattern
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom")]
        public global::ElevenLabs.CustomGuardrailOutput? Custom { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailsV1Output" /> class.
        /// </summary>
        /// <param name="version">
        /// Default Value: 1
        /// </param>
        /// <param name="focus"></param>
        /// <param name="promptInjection"></param>
        /// <param name="syntheticVoice">
        /// Flags caller audio as synthetic. There is no configurable trigger action.
        /// </param>
        /// <param name="humanVoice">
        /// Flags caller audio as human. There is no configurable trigger action.
        /// </param>
        /// <param name="content"></param>
        /// <param name="moderation"></param>
        /// <param name="custom">
        /// Container for custom guardrails, matching ModerationGuardrail pattern
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GuardrailsV1Output(
            string? version,
            global::ElevenLabs.FocusGuardrail? focus,
            global::ElevenLabs.PromptInjectionGuardrail? promptInjection,
            global::ElevenLabs.SyntheticVoiceGuardrail? syntheticVoice,
            global::ElevenLabs.HumanVoiceGuardrail? humanVoice,
            global::ElevenLabs.ContentGuardrailOutput? content,
            global::ElevenLabs.ModerationGuardrailOutput? moderation,
            global::ElevenLabs.CustomGuardrailOutput? custom)
        {
            this.Version = version;
            this.Focus = focus;
            this.PromptInjection = promptInjection;
            this.SyntheticVoice = syntheticVoice;
            this.HumanVoice = humanVoice;
            this.Content = content;
            this.Moderation = moderation;
            this.Custom = custom;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailsV1Output" /> class.
        /// </summary>
        public GuardrailsV1Output()
        {
        }

    }
}