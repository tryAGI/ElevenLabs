
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedConversationHistoryTranscriptResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedConversationHistoryTranscriptResponseModelRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PermittedConversationHistoryTranscriptResponseModelRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_metadata")]
        public global::ElevenLabs.AgentMetadata? AgentMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("multivoice_message")]
        public global::ElevenLabs.ConversationHistoryMultivoiceMessageModel? MultivoiceMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ConversationHistoryTranscriptToolCallCommonModelOutput>? ToolCalls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_results")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.OneOf<global::ElevenLabs.ConversationHistoryTranscriptOtherToolsResultCommonModel, global::ElevenLabs.ConversationHistoryTranscriptSystemToolResultCommonModelOutput, global::ElevenLabs.ConversationHistoryTranscriptApiIntegrationWebhookToolsResultCommonModelOutput, global::ElevenLabs.ConversationHistoryTranscriptWorkflowToolsResultCommonModelOutput>>? ToolResults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feedback")]
        public global::ElevenLabs.UserFeedback? Feedback { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_override")]
        public string? LlmOverride { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("producing_llm")]
        public string? ProducingLlm { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("time_in_call_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TimeInCallSecs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_turn_metrics")]
        public global::ElevenLabs.ConversationTurnMetrics? ConversationTurnMetrics { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rag_retrieval_info")]
        public global::ElevenLabs.RagRetrievalInfo? RagRetrievalInfo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_usage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.LLMUsageOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.LLMUsageOutput, global::ElevenLabs.Withheld>? LlmUsage { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interrupted")]
        public bool? Interrupted { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignored_as_backchannel")]
        public bool? IgnoredAsBackchannel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_event")]
        public global::ElevenLabs.TranscriptPlatformEvent? PlatformEvent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("original_message")]
        public string? OriginalMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ConversationReasoningModel>? Reasoning { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_medium")]
        public global::ElevenLabs.ChatSourceMedium? SourceMedium { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_event_id")]
        public int? SourceEventId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("used_static_kb_document_ids")]
        public global::System.Collections.Generic.IList<string>? UsedStaticKbDocumentIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_identifier")]
        public string? UserIdentifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at_unix_ms")]
        public long? CreatedAtUnixMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("triggered_guardrails")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.TriggeredGuardrailCommonModel>? TriggeredGuardrails { get; set; }

        /// <summary>
        /// Deprecated: the first attachment on this turn. Use `file_inputs` to see every attachment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_input")]
        public global::ElevenLabs.ConversationHistoryTranscriptFileInputResponseModel? FileInput { get; set; }

        /// <summary>
        /// All files attached to this turn, in the order the user attached them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_inputs")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ConversationHistoryTranscriptFileInputResponseModel>? FileInputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextual_update_info")]
        public global::ElevenLabs.ContextualUpdateInfo? ContextualUpdateInfo { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoned")]
        public bool? Reasoned { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationHistoryTranscriptResponseModel" /> class.
        /// </summary>
        /// <param name="role"></param>
        /// <param name="timeInCallSecs"></param>
        /// <param name="agentMetadata"></param>
        /// <param name="message"></param>
        /// <param name="multivoiceMessage"></param>
        /// <param name="toolCalls"></param>
        /// <param name="toolResults"></param>
        /// <param name="feedback"></param>
        /// <param name="llmOverride"></param>
        /// <param name="producingLlm"></param>
        /// <param name="conversationTurnMetrics"></param>
        /// <param name="ragRetrievalInfo"></param>
        /// <param name="llmUsage"></param>
        /// <param name="interrupted">
        /// Default Value: false
        /// </param>
        /// <param name="ignoredAsBackchannel">
        /// Default Value: false
        /// </param>
        /// <param name="platformEvent"></param>
        /// <param name="originalMessage"></param>
        /// <param name="reasoning"></param>
        /// <param name="sourceMedium"></param>
        /// <param name="sourceEventId"></param>
        /// <param name="usedStaticKbDocumentIds"></param>
        /// <param name="userIdentifier"></param>
        /// <param name="id"></param>
        /// <param name="createdAtUnixMs"></param>
        /// <param name="triggeredGuardrails"></param>
        /// <param name="fileInput">
        /// Deprecated: the first attachment on this turn. Use `file_inputs` to see every attachment.
        /// </param>
        /// <param name="fileInputs">
        /// All files attached to this turn, in the order the user attached them.
        /// </param>
        /// <param name="contextualUpdateInfo"></param>
        /// <param name="reasoned">
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationHistoryTranscriptResponseModel(
            global::ElevenLabs.PermittedConversationHistoryTranscriptResponseModelRole role,
            int timeInCallSecs,
            global::ElevenLabs.AgentMetadata? agentMetadata,
            string? message,
            global::ElevenLabs.ConversationHistoryMultivoiceMessageModel? multivoiceMessage,
            global::System.Collections.Generic.IList<global::ElevenLabs.ConversationHistoryTranscriptToolCallCommonModelOutput>? toolCalls,
            global::System.Collections.Generic.IList<global::ElevenLabs.OneOf<global::ElevenLabs.ConversationHistoryTranscriptOtherToolsResultCommonModel, global::ElevenLabs.ConversationHistoryTranscriptSystemToolResultCommonModelOutput, global::ElevenLabs.ConversationHistoryTranscriptApiIntegrationWebhookToolsResultCommonModelOutput, global::ElevenLabs.ConversationHistoryTranscriptWorkflowToolsResultCommonModelOutput>>? toolResults,
            global::ElevenLabs.UserFeedback? feedback,
            string? llmOverride,
            string? producingLlm,
            global::ElevenLabs.ConversationTurnMetrics? conversationTurnMetrics,
            global::ElevenLabs.RagRetrievalInfo? ragRetrievalInfo,
            global::ElevenLabs.AnyOf<global::ElevenLabs.LLMUsageOutput, global::ElevenLabs.Withheld>? llmUsage,
            bool? interrupted,
            bool? ignoredAsBackchannel,
            global::ElevenLabs.TranscriptPlatformEvent? platformEvent,
            string? originalMessage,
            global::System.Collections.Generic.IList<global::ElevenLabs.ConversationReasoningModel>? reasoning,
            global::ElevenLabs.ChatSourceMedium? sourceMedium,
            int? sourceEventId,
            global::System.Collections.Generic.IList<string>? usedStaticKbDocumentIds,
            string? userIdentifier,
            string? id,
            long? createdAtUnixMs,
            global::System.Collections.Generic.IList<global::ElevenLabs.TriggeredGuardrailCommonModel>? triggeredGuardrails,
            global::ElevenLabs.ConversationHistoryTranscriptFileInputResponseModel? fileInput,
            global::System.Collections.Generic.IList<global::ElevenLabs.ConversationHistoryTranscriptFileInputResponseModel>? fileInputs,
            global::ElevenLabs.ContextualUpdateInfo? contextualUpdateInfo,
            bool? reasoned)
        {
            this.Role = role;
            this.AgentMetadata = agentMetadata;
            this.Message = message;
            this.MultivoiceMessage = multivoiceMessage;
            this.ToolCalls = toolCalls;
            this.ToolResults = toolResults;
            this.Feedback = feedback;
            this.LlmOverride = llmOverride;
            this.ProducingLlm = producingLlm;
            this.TimeInCallSecs = timeInCallSecs;
            this.ConversationTurnMetrics = conversationTurnMetrics;
            this.RagRetrievalInfo = ragRetrievalInfo;
            this.LlmUsage = llmUsage;
            this.Interrupted = interrupted;
            this.IgnoredAsBackchannel = ignoredAsBackchannel;
            this.PlatformEvent = platformEvent;
            this.OriginalMessage = originalMessage;
            this.Reasoning = reasoning;
            this.SourceMedium = sourceMedium;
            this.SourceEventId = sourceEventId;
            this.UsedStaticKbDocumentIds = usedStaticKbDocumentIds;
            this.UserIdentifier = userIdentifier;
            this.Id = id;
            this.CreatedAtUnixMs = createdAtUnixMs;
            this.TriggeredGuardrails = triggeredGuardrails;
            this.FileInput = fileInput;
            this.FileInputs = fileInputs;
            this.ContextualUpdateInfo = contextualUpdateInfo;
            this.Reasoned = reasoned;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationHistoryTranscriptResponseModel" /> class.
        /// </summary>
        public PermittedConversationHistoryTranscriptResponseModel()
        {
        }

    }
}