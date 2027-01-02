
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"agent_id":"agent_3701k3ttaq12ewp8b7qv5rfyszkz","agent_name":"My agent","conversation_id":"conv_7401k5m9x2p8ec3rqv6dtnhb0fzw","environment":"production","has_audio":true,"has_auxiliary_audio":true,"has_response_audio":true,"has_user_audio":true,"metadata":{"call_duration_secs":10,"start_time_unix_secs":1714423232},"status":"processing","tag_ids":[],"transcript":[{"message":"Hello, how are you?","role":"user","time_in_call_secs":10}],"version_id":"agtvrsn_5xM3yVvZQKV0EfqQpLr2"}
    /// </summary>
    public sealed partial class PermittedGetConversationResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_name")]
        public string? AgentName { get; set; }

        /// <summary>
        /// Default Value: agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_product")]
        public string? ConversationProduct { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedGetConversationResponseModelStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PermittedGetConversationResponseModelStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branch_id")]
        public string? BranchId { get; set; }

        /// <summary>
        /// The ID of the agent version used for this conversation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        public string? VersionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PermittedConversationHistoryMetadataCommonModel Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        public global::ElevenLabs.ConversationHistoryAnalysisCommonModel? Analysis { get; set; }

        /// <summary>
        /// Number of user transcript turns with text; tool-only turns are not counted. `null` for older conversations before this field whose transcript was deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_message_count")]
        public int? UserMessageCount { get; set; }

        /// <summary>
        /// Number of agent transcript turns with text; tool-only turns are not counted. `null` for older conversations before this field whose transcript was deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_message_count")]
        public int? AgentMessageCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visited_agents")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.VisitedAgentRef>? VisitedAgents { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_initiation_client_data")]
        public global::ElevenLabs.PermittedConversationInitiationClientDataRequest? ConversationInitiationClientData { get; set; }

        /// <summary>
        /// Default Value: production
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        public string? Environment { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConversationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_audio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> HasAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_user_audio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> HasUserAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_response_audio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> HasResponseAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_auxiliary_audio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> HasAuxiliaryAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.PermittedConversationHistoryTranscriptResponseModel> Transcript { get; set; }

        /// <summary>
        /// Conversation tag ids assigned to this conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_ids")]
        public global::System.Collections.Generic.IList<string>? TagIds { get; set; }

        /// <summary>
        /// OpenTelemetry trace payload when the request uses format=opentelemetry; otherwise omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("otlp_traces")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<object, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<object, global::ElevenLabs.Withheld>? OtlpTraces { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedGetConversationResponseModel" /> class.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="status"></param>
        /// <param name="metadata"></param>
        /// <param name="conversationId"></param>
        /// <param name="hasAudio"></param>
        /// <param name="hasUserAudio"></param>
        /// <param name="hasResponseAudio"></param>
        /// <param name="hasAuxiliaryAudio"></param>
        /// <param name="transcript"></param>
        /// <param name="agentName"></param>
        /// <param name="conversationProduct">
        /// Default Value: agent
        /// </param>
        /// <param name="userId"></param>
        /// <param name="branchId"></param>
        /// <param name="versionId">
        /// The ID of the agent version used for this conversation
        /// </param>
        /// <param name="analysis"></param>
        /// <param name="userMessageCount">
        /// Number of user transcript turns with text; tool-only turns are not counted. `null` for older conversations before this field whose transcript was deleted.
        /// </param>
        /// <param name="agentMessageCount">
        /// Number of agent transcript turns with text; tool-only turns are not counted. `null` for older conversations before this field whose transcript was deleted.
        /// </param>
        /// <param name="visitedAgents"></param>
        /// <param name="conversationInitiationClientData"></param>
        /// <param name="environment">
        /// Default Value: production
        /// </param>
        /// <param name="tagIds">
        /// Conversation tag ids assigned to this conversation.
        /// </param>
        /// <param name="otlpTraces">
        /// OpenTelemetry trace payload when the request uses format=opentelemetry; otherwise omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedGetConversationResponseModel(
            string agentId,
            global::ElevenLabs.PermittedGetConversationResponseModelStatus status,
            global::ElevenLabs.PermittedConversationHistoryMetadataCommonModel metadata,
            string conversationId,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> hasAudio,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> hasUserAudio,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> hasResponseAudio,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> hasAuxiliaryAudio,
            global::System.Collections.Generic.IList<global::ElevenLabs.PermittedConversationHistoryTranscriptResponseModel> transcript,
            string? agentName,
            string? conversationProduct,
            string? userId,
            string? branchId,
            string? versionId,
            global::ElevenLabs.ConversationHistoryAnalysisCommonModel? analysis,
            int? userMessageCount,
            int? agentMessageCount,
            global::System.Collections.Generic.IList<global::ElevenLabs.VisitedAgentRef>? visitedAgents,
            global::ElevenLabs.PermittedConversationInitiationClientDataRequest? conversationInitiationClientData,
            string? environment,
            global::System.Collections.Generic.IList<string>? tagIds,
            global::ElevenLabs.AnyOf<object, global::ElevenLabs.Withheld>? otlpTraces)
        {
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.AgentName = agentName;
            this.ConversationProduct = conversationProduct;
            this.Status = status;
            this.UserId = userId;
            this.BranchId = branchId;
            this.VersionId = versionId;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.Analysis = analysis;
            this.UserMessageCount = userMessageCount;
            this.AgentMessageCount = agentMessageCount;
            this.VisitedAgents = visitedAgents;
            this.ConversationInitiationClientData = conversationInitiationClientData;
            this.Environment = environment;
            this.ConversationId = conversationId ?? throw new global::System.ArgumentNullException(nameof(conversationId));
            this.HasAudio = hasAudio;
            this.HasUserAudio = hasUserAudio;
            this.HasResponseAudio = hasResponseAudio;
            this.HasAuxiliaryAudio = hasAuxiliaryAudio;
            this.Transcript = transcript ?? throw new global::System.ArgumentNullException(nameof(transcript));
            this.TagIds = tagIds;
            this.OtlpTraces = otlpTraces;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedGetConversationResponseModel" /> class.
        /// </summary>
        public PermittedGetConversationResponseModel()
        {
        }

    }
}