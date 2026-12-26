
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"agent":{"disable_first_message_interruptions":false,"dynamic_variables":{"dynamic_variable_placeholders":{"user_name":"John Doe"}},"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}},"asr":{"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"},"conversation":{"client_events":["audio","interruption"],"max_duration_seconds":600},"tts":{"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"soft_timeout_config":{"message":"Hhmmmm...yeah.","timeout_seconds":-1.0,"use_llm_generated_message":false},"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_model":"turn_v3","turn_timeout":7.0},"vad":{"background_voice_detection":true}}
    /// </summary>
    public sealed partial class PermittedConversationalConfigAPIModelWorkflowOverride
    {
        /// <summary>
        /// Configuration for conversational transcription
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ASRConversationalConfigWorkflowOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfigWorkflowOverride, global::ElevenLabs.Withheld>? Asr { get; set; }

        /// <summary>
        /// Configuration for turn detection
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedTurnConfigWorkflowOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedTurnConfigWorkflowOverride, global::ElevenLabs.Withheld>? Turn { get; set; }

        /// <summary>
        /// Configuration for conversational text to speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        public global::ElevenLabs.PermittedTTSConversationalConfigWorkflowOverride? Tts { get; set; }

        /// <summary>
        /// Configuration for conversational events
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ConversationConfigWorkflowOverrideOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationConfigWorkflowOverrideOutput, global::ElevenLabs.Withheld>? Conversation { get; set; }

        /// <summary>
        /// Language presets for conversations
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_presets")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedLanguagePreset>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedLanguagePreset>, global::ElevenLabs.Withheld>? LanguagePresets { get; set; }

        /// <summary>
        /// Configuration for voice activity detection
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vad")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.VADConfigWorkflowOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.VADConfigWorkflowOverride, global::ElevenLabs.Withheld>? Vad { get; set; }

        /// <summary>
        /// Agent specific configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::ElevenLabs.PermittedAgentConfigAPIModelWorkflowOverride? Agent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationalConfigAPIModelWorkflowOverride" /> class.
        /// </summary>
        /// <param name="asr">
        /// Configuration for conversational transcription
        /// </param>
        /// <param name="turn">
        /// Configuration for turn detection
        /// </param>
        /// <param name="tts">
        /// Configuration for conversational text to speech
        /// </param>
        /// <param name="conversation">
        /// Configuration for conversational events
        /// </param>
        /// <param name="languagePresets">
        /// Language presets for conversations
        /// </param>
        /// <param name="vad">
        /// Configuration for voice activity detection
        /// </param>
        /// <param name="agent">
        /// Agent specific configuration
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationalConfigAPIModelWorkflowOverride(
            global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfigWorkflowOverride, global::ElevenLabs.Withheld>? asr,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedTurnConfigWorkflowOverride, global::ElevenLabs.Withheld>? turn,
            global::ElevenLabs.PermittedTTSConversationalConfigWorkflowOverride? tts,
            global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationConfigWorkflowOverrideOutput, global::ElevenLabs.Withheld>? conversation,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedLanguagePreset>, global::ElevenLabs.Withheld>? languagePresets,
            global::ElevenLabs.AnyOf<global::ElevenLabs.VADConfigWorkflowOverride, global::ElevenLabs.Withheld>? vad,
            global::ElevenLabs.PermittedAgentConfigAPIModelWorkflowOverride? agent)
        {
            this.Asr = asr;
            this.Turn = turn;
            this.Tts = tts;
            this.Conversation = conversation;
            this.LanguagePresets = languagePresets;
            this.Vad = vad;
            this.Agent = agent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationalConfigAPIModelWorkflowOverride" /> class.
        /// </summary>
        public PermittedConversationalConfigAPIModelWorkflowOverride()
        {
        }

    }
}