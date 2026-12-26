
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"agent":{"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","tool_ids":[]}},"asr":{"keywords":["hello","world"]},"conversation":{"max_duration_seconds":600},"tts":{"model_id":"eleven_turbo_v2","pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"soft_timeout_config":{"message":"Hhmmmm...yeah."}}}
    /// </summary>
    public sealed partial class PermittedConversationConfigClientOverride
    {
        /// <summary>
        /// Configuration for conversational transcription
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ASRConversationalConfigOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfigOverride, global::ElevenLabs.Withheld>? Asr { get; set; }

        /// <summary>
        /// Configuration for turn detection
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TurnConfigOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TurnConfigOverride, global::ElevenLabs.Withheld>? Turn { get; set; }

        /// <summary>
        /// Configuration for conversational text to speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        public global::ElevenLabs.PermittedTTSConversationalConfigOverride? Tts { get; set; }

        /// <summary>
        /// Configuration for conversational events
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ConversationConfigOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationConfigOverride, global::ElevenLabs.Withheld>? Conversation { get; set; }

        /// <summary>
        /// Agent specific configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::ElevenLabs.PermittedAgentConfigOverride? Agent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationConfigClientOverride" /> class.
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
        /// <param name="agent">
        /// Agent specific configuration
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationConfigClientOverride(
            global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfigOverride, global::ElevenLabs.Withheld>? asr,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TurnConfigOverride, global::ElevenLabs.Withheld>? turn,
            global::ElevenLabs.PermittedTTSConversationalConfigOverride? tts,
            global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationConfigOverride, global::ElevenLabs.Withheld>? conversation,
            global::ElevenLabs.PermittedAgentConfigOverride? agent)
        {
            this.Asr = asr;
            this.Turn = turn;
            this.Tts = tts;
            this.Conversation = conversation;
            this.Agent = agent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationConfigClientOverride" /> class.
        /// </summary>
        public PermittedConversationConfigClientOverride()
        {
        }

    }
}