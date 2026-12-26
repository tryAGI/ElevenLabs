
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionConversationDetail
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
        public global::ElevenLabs.ReceptionConversationDetailDirection? Direction { get; set; }

        /// <summary>
        /// The telephony provider's id for the inbound leg, e.g. the Twilio CallSid; null off the phone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_sid")]
        public string? CallSid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ReceptionConversationDetailStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ReceptionConversationDetailStatus Status { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recording_available")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool RecordingAvailable { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionTranscriptTurn> Transcript { get; set; }

        /// <summary>
        /// Messages the caller left on the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionConversationCallerMessage> Messages { get; set; }

        /// <summary>
        /// Questions the receptionist could not answer on the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_gaps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionConversationKnowledgeGap> KnowledgeGaps { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationDetail" /> class.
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
        /// <param name="recordingAvailable"></param>
        /// <param name="transcript"></param>
        /// <param name="messages">
        /// Messages the caller left on the conversation.
        /// </param>
        /// <param name="knowledgeGaps">
        /// Questions the receptionist could not answer on the conversation.
        /// </param>
        /// <param name="direction">
        /// Null off the phone.
        /// </param>
        /// <param name="callSid">
        /// The telephony provider's id for the inbound leg, e.g. the Twilio CallSid; null off the phone.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionConversationDetail(
            string conversationId,
            string workspaceId,
            string agentId,
            global::ElevenLabs.UsageChannel channel,
            global::ElevenLabs.ReceptionConversationDetailStatus status,
            int startTimeUnixSecs,
            int callDurationSecs,
            global::ElevenLabs.ReceptionConversationUsage usage,
            global::ElevenLabs.ReceptionConversationAnalysis analysis,
            bool recordingAvailable,
            global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionTranscriptTurn> transcript,
            global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionConversationCallerMessage> messages,
            global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionConversationKnowledgeGap> knowledgeGaps,
            global::ElevenLabs.ReceptionConversationDetailDirection? direction,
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
            this.RecordingAvailable = recordingAvailable;
            this.Transcript = transcript ?? throw new global::System.ArgumentNullException(nameof(transcript));
            this.Messages = messages ?? throw new global::System.ArgumentNullException(nameof(messages));
            this.KnowledgeGaps = knowledgeGaps ?? throw new global::System.ArgumentNullException(nameof(knowledgeGaps));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationDetail" /> class.
        /// </summary>
        public ReceptionConversationDetail()
        {
        }

    }
}