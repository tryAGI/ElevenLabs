
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedConversationConfigClientOverrideConfig
    {
        /// <summary>
        /// Configures overrides for nested fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ASRConversationalConfigOverrideConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfigOverrideConfig, global::ElevenLabs.Withheld>? Asr { get; set; }

        /// <summary>
        /// Configures overrides for nested fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TurnConfigOverrideConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TurnConfigOverrideConfig, global::ElevenLabs.Withheld>? Turn { get; set; }

        /// <summary>
        /// Configures overrides for nested fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TTSConversationalConfigOverrideConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TTSConversationalConfigOverrideConfig, global::ElevenLabs.Withheld>? Tts { get; set; }

        /// <summary>
        /// Configures overrides for nested fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        public global::ElevenLabs.PermittedConversationConfigOverrideConfig? Conversation { get; set; }

        /// <summary>
        /// Configures overrides for nested fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AgentConfigOverrideConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AgentConfigOverrideConfig, global::ElevenLabs.Withheld>? Agent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationConfigClientOverrideConfig" /> class.
        /// </summary>
        /// <param name="asr">
        /// Configures overrides for nested fields.
        /// </param>
        /// <param name="turn">
        /// Configures overrides for nested fields.
        /// </param>
        /// <param name="tts">
        /// Configures overrides for nested fields.
        /// </param>
        /// <param name="conversation">
        /// Configures overrides for nested fields.
        /// </param>
        /// <param name="agent">
        /// Configures overrides for nested fields.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationConfigClientOverrideConfig(
            global::ElevenLabs.AnyOf<global::ElevenLabs.ASRConversationalConfigOverrideConfig, global::ElevenLabs.Withheld>? asr,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TurnConfigOverrideConfig, global::ElevenLabs.Withheld>? turn,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TTSConversationalConfigOverrideConfig, global::ElevenLabs.Withheld>? tts,
            global::ElevenLabs.PermittedConversationConfigOverrideConfig? conversation,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AgentConfigOverrideConfig, global::ElevenLabs.Withheld>? agent)
        {
            this.Asr = asr;
            this.Turn = turn;
            this.Tts = tts;
            this.Conversation = conversation;
            this.Agent = agent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationConfigClientOverrideConfig" /> class.
        /// </summary>
        public PermittedConversationConfigClientOverrideConfig()
        {
        }

    }
}