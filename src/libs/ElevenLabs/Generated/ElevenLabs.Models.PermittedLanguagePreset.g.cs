
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedLanguagePreset
    {
        /// <summary>
        /// The overrides for the language preset<br/>
        /// Example: {"agent":{"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","tool_ids":[]}},"asr":{"keywords":["hello","world"]},"conversation":{"max_duration_seconds":600},"tts":{"model_id":"eleven_turbo_v2","pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"soft_timeout_config":{"message":"Hhmmmm...yeah."}}}
        /// </summary>
        /// <example>{"agent":{"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","tool_ids":[]}},"asr":{"keywords":["hello","world"]},"conversation":{"max_duration_seconds":600},"tts":{"model_id":"eleven_turbo_v2","pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"soft_timeout_config":{"message":"Hhmmmm...yeah."}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PermittedConversationConfigClientOverride Overrides { get; set; }

        /// <summary>
        /// The translation of the first message
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_message_translation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedLanguagePresetTranslation, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedLanguagePresetTranslation, global::ElevenLabs.Withheld>? FirstMessageTranslation { get; set; }

        /// <summary>
        /// The translation of the soft timeout message
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("soft_timeout_translation")]
        public global::ElevenLabs.PermittedLanguagePresetTranslation? SoftTimeoutTranslation { get; set; }

        /// <summary>
        /// The translation of the noisy environment message
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noisy_environment_message_translation")]
        public global::ElevenLabs.PermittedLanguagePresetTranslation? NoisyEnvironmentMessageTranslation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedLanguagePreset" /> class.
        /// </summary>
        /// <param name="overrides">
        /// The overrides for the language preset<br/>
        /// Example: {"agent":{"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","tool_ids":[]}},"asr":{"keywords":["hello","world"]},"conversation":{"max_duration_seconds":600},"tts":{"model_id":"eleven_turbo_v2","pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"soft_timeout_config":{"message":"Hhmmmm...yeah."}}}
        /// </param>
        /// <param name="firstMessageTranslation">
        /// The translation of the first message
        /// </param>
        /// <param name="softTimeoutTranslation">
        /// The translation of the soft timeout message
        /// </param>
        /// <param name="noisyEnvironmentMessageTranslation">
        /// The translation of the noisy environment message
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedLanguagePreset(
            global::ElevenLabs.PermittedConversationConfigClientOverride overrides,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedLanguagePresetTranslation, global::ElevenLabs.Withheld>? firstMessageTranslation,
            global::ElevenLabs.PermittedLanguagePresetTranslation? softTimeoutTranslation,
            global::ElevenLabs.PermittedLanguagePresetTranslation? noisyEnvironmentMessageTranslation)
        {
            this.Overrides = overrides ?? throw new global::System.ArgumentNullException(nameof(overrides));
            this.FirstMessageTranslation = firstMessageTranslation;
            this.SoftTimeoutTranslation = softTimeoutTranslation;
            this.NoisyEnvironmentMessageTranslation = noisyEnvironmentMessageTranslation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedLanguagePreset" /> class.
        /// </summary>
        public PermittedLanguagePreset()
        {
        }

    }
}