
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}
    /// </summary>
    public sealed partial class PermittedPrivacyConfig
    {
        /// <summary>
        /// Whether to record the conversation<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("record_voice")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? RecordVoice { get; set; }

        /// <summary>
        /// The number of days to retain the conversation. -1 indicates there is no retention limit<br/>
        /// Default Value: -1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retention_days")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? RetentionDays { get; set; }

        /// <summary>
        /// Whether to delete the transcript and PII<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delete_transcript_and_pii")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? DeleteTranscriptAndPii { get; set; }

        /// <summary>
        /// Whether to delete the audio<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delete_audio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? DeleteAudio { get; set; }

        /// <summary>
        /// Whether to apply the privacy settings to existing conversations<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apply_to_existing_conversations")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? ApplyToExistingConversations { get; set; }

        /// <summary>
        /// Whether to enable zero retention mode - no PII data is stored<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zero_retention_mode")]
        public bool? ZeroRetentionMode { get; set; }

        /// <summary>
        /// Config for PII redaction in the conversation history
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_history_redaction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ConversationHistoryRedactionConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationHistoryRedactionConfig, global::ElevenLabs.Withheld>? ConversationHistoryRedaction { get; set; }

        /// <summary>
        /// Whether this agent remembers returning end users, and how much. Changing these settings requires permission to edit the agent's memories. Not available in zero retention mode.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_memory")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.UserMemorySettingsOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.UserMemorySettingsOutput, global::ElevenLabs.Withheld>? UserMemory { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedPrivacyConfig" /> class.
        /// </summary>
        /// <param name="recordVoice">
        /// Whether to record the conversation<br/>
        /// Default Value: true
        /// </param>
        /// <param name="retentionDays">
        /// The number of days to retain the conversation. -1 indicates there is no retention limit<br/>
        /// Default Value: -1
        /// </param>
        /// <param name="deleteTranscriptAndPii">
        /// Whether to delete the transcript and PII<br/>
        /// Default Value: false
        /// </param>
        /// <param name="deleteAudio">
        /// Whether to delete the audio<br/>
        /// Default Value: false
        /// </param>
        /// <param name="applyToExistingConversations">
        /// Whether to apply the privacy settings to existing conversations<br/>
        /// Default Value: false
        /// </param>
        /// <param name="zeroRetentionMode">
        /// Whether to enable zero retention mode - no PII data is stored<br/>
        /// Default Value: false
        /// </param>
        /// <param name="conversationHistoryRedaction">
        /// Config for PII redaction in the conversation history
        /// </param>
        /// <param name="userMemory">
        /// Whether this agent remembers returning end users, and how much. Changing these settings requires permission to edit the agent's memories. Not available in zero retention mode.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedPrivacyConfig(
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? recordVoice,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? retentionDays,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? deleteTranscriptAndPii,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? deleteAudio,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? applyToExistingConversations,
            bool? zeroRetentionMode,
            global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationHistoryRedactionConfig, global::ElevenLabs.Withheld>? conversationHistoryRedaction,
            global::ElevenLabs.AnyOf<global::ElevenLabs.UserMemorySettingsOutput, global::ElevenLabs.Withheld>? userMemory)
        {
            this.RecordVoice = recordVoice;
            this.RetentionDays = retentionDays;
            this.DeleteTranscriptAndPii = deleteTranscriptAndPii;
            this.DeleteAudio = deleteAudio;
            this.ApplyToExistingConversations = applyToExistingConversations;
            this.ZeroRetentionMode = zeroRetentionMode;
            this.ConversationHistoryRedaction = conversationHistoryRedaction;
            this.UserMemory = userMemory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedPrivacyConfig" /> class.
        /// </summary>
        public PermittedPrivacyConfig()
        {
        }

    }
}