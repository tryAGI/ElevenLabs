
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionConversation
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConversationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        /// The receptionist that took the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.UsageChannelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.UsageChannel Channel { get; set; }

        /// <summary>
        /// Null off the phone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        public global::ElevenLabs.ReceptionConversationDirection? Direction { get; set; }

        /// <summary>
        /// The telephony provider's id for the inbound leg, e.g. the Twilio CallSid; null off the phone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_sid")]
        public string? CallSid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ReceptionConversationStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ReceptionConversationStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time_unix_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int StartTimeUnixSecs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_duration_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CallDurationSecs { get; set; }

        /// <summary>
        /// The conversation's usage, in the same shape as the usage API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ReceptionConversationUsage Usage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ReceptionConversationAnalysis Analysis { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversation" /> class.
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="agentId">
        /// The receptionist that took the conversation.
        /// </param>
        /// <param name="channel"></param>
        /// <param name="status"></param>
        /// <param name="startTimeUnixSecs"></param>
        /// <param name="callDurationSecs"></param>
        /// <param name="usage">
        /// The conversation's usage, in the same shape as the usage API.
        /// </param>
        /// <param name="analysis"></param>
        /// <param name="direction">
        /// Null off the phone.
        /// </param>
        /// <param name="callSid">
        /// The telephony provider's id for the inbound leg, e.g. the Twilio CallSid; null off the phone.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionConversation(
            string conversationId,
            string workspaceId,
            string agentId,
            global::ElevenLabs.UsageChannel channel,
            global::ElevenLabs.ReceptionConversationStatus status,
            int startTimeUnixSecs,
            int callDurationSecs,
            global::ElevenLabs.ReceptionConversationUsage usage,
            global::ElevenLabs.ReceptionConversationAnalysis analysis,
            global::ElevenLabs.ReceptionConversationDirection? direction,
            string? callSid)
        {
            this.ConversationId = conversationId ?? throw new global::System.ArgumentNullException(nameof(conversationId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.Channel = channel;
            this.Direction = direction;
            this.CallSid = callSid;
            this.Status = status;
            this.StartTimeUnixSecs = startTimeUnixSecs;
            this.CallDurationSecs = callDurationSecs;
            this.Usage = usage ?? throw new global::System.ArgumentNullException(nameof(usage));
            this.Analysis = analysis ?? throw new global::System.ArgumentNullException(nameof(analysis));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversation" /> class.
        /// </summary>
        public ReceptionConversation()
        {
        }

    }
}