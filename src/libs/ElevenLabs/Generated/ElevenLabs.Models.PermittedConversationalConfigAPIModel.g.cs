
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedConversationalConfigAPIModel
    {
        /// <summary>
        /// Configuration for conversational transcription
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ASRConversationalConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfig, global::ElevenLabs.Withheld>? Asr { get; set; }

        /// <summary>
        /// Configuration for turn detection
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedTurnConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedTurnConfig, global::ElevenLabs.Withheld>? Turn { get; set; }

        /// <summary>
        /// Configuration for conversational text to speech<br/>
        /// Example: {"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
        /// </summary>
        /// <example>{"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        public global::ElevenLabs.PermittedTTSConversationalConfig? Tts { get; set; }

        /// <summary>
        /// Configuration for conversational events<br/>
        /// Example: {"client_events":["audio","interruption"],"max_duration_seconds":600}
        /// </summary>
        /// <example>{"client_events":["audio","interruption"],"max_duration_seconds":600}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        public global::ElevenLabs.PermittedConversationConfig? Conversation { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.VADConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.VADConfig, global::ElevenLabs.Withheld>? Vad { get; set; }

        /// <summary>
        /// Agent specific configuration<br/>
        /// Example: {"disable_first_message_interruptions":false,"first_message":"Hello, how can I help you today?","language":"en"}
        /// </summary>
        /// <example>{"disable_first_message_interruptions":false,"first_message":"Hello, how can I help you today?","language":"en"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::ElevenLabs.PermittedAgentConfigAPIModel? Agent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationalConfigAPIModel" /> class.
        /// </summary>
        /// <param name="asr">
        /// Configuration for conversational transcription
        /// </param>
        /// <param name="turn">
        /// Configuration for turn detection
        /// </param>
        /// <param name="tts">
        /// Configuration for conversational text to speech<br/>
        /// Example: {"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
        /// </param>
        /// <param name="conversation">
        /// Configuration for conversational events<br/>
        /// Example: {"client_events":["audio","interruption"],"max_duration_seconds":600}
        /// </param>
        /// <param name="languagePresets">
        /// Language presets for conversations
        /// </param>
        /// <param name="vad">
        /// Configuration for voice activity detection
        /// </param>
        /// <param name="agent">
        /// Agent specific configuration<br/>
        /// Example: {"disable_first_message_interruptions":false,"first_message":"Hello, how can I help you today?","language":"en"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationalConfigAPIModel(
            global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfig, global::ElevenLabs.Withheld>? asr,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedTurnConfig, global::ElevenLabs.Withheld>? turn,
            global::ElevenLabs.PermittedTTSConversationalConfig? tts,
            global::ElevenLabs.PermittedConversationConfig? conversation,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedLanguagePreset>, global::ElevenLabs.Withheld>? languagePresets,
            global::ElevenLabs.AnyOf<global::ElevenLabs.VADConfig, global::ElevenLabs.Withheld>? vad,
            global::ElevenLabs.PermittedAgentConfigAPIModel? agent)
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
        /// Initializes a new instance of the <see cref="PermittedConversationalConfigAPIModel" /> class.
        /// </summary>
        public PermittedConversationalConfigAPIModel()
        {
        }

    }
}