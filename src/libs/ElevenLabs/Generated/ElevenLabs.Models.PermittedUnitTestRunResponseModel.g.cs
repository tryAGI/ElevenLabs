
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedUnitTestRunResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_run_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TestRunId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_info")]
        public global::ElevenLabs.TestInfoVariant12? TestInfo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_invocation_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TestInvocationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branch_id")]
        public string? BranchId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        public string? VersionId { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ran_against_draft")]
        public bool? RanAgainstDraft { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workflow_node_id")]
        public string? WorkflowNodeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TestRunStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.TestRunStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_responses")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.PermittedConversationHistoryTranscriptCommonModel>? AgentResponses { get; set; }

        /// <summary>
        /// Guardrails observed during this run, including blocks before an agent response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("triggered_guardrails")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.TriggeredGuardrailCommonModel>? TriggeredGuardrails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TestId { get; set; }

        /// <summary>
        /// Default Value: Unknown Test
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_name")]
        public string? TestName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition_result")]
        public global::ElevenLabs.TestConditionResultCommonModel? ConditionResult { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_updated_at_unix")]
        public int? LastUpdatedAtUnix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::ElevenLabs.TestRunMetadata? Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("root_folder_id")]
        public string? RootFolderId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("root_folder_name")]
        public string? RootFolderName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        public string? Environment { get; set; }

        /// <summary>
        /// Credits billed for this test run. None for runs created before cost tracking.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits_used")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? CreditsUsed { get; set; }

        /// <summary>
        /// Finalized billing and provider-usage breakdown for this test run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charging")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ConversationChargingCommonModel, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationChargingCommonModel, global::ElevenLabs.Withheld>? Charging { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedUnitTestRunResponseModel" /> class.
        /// </summary>
        /// <param name="testRunId"></param>
        /// <param name="testInvocationId"></param>
        /// <param name="agentId"></param>
        /// <param name="status"></param>
        /// <param name="testId"></param>
        /// <param name="testInfo"></param>
        /// <param name="branchId"></param>
        /// <param name="versionId"></param>
        /// <param name="ranAgainstDraft">
        /// Default Value: false
        /// </param>
        /// <param name="workflowNodeId"></param>
        /// <param name="agentResponses"></param>
        /// <param name="triggeredGuardrails">
        /// Guardrails observed during this run, including blocks before an agent response.
        /// </param>
        /// <param name="testName">
        /// Default Value: Unknown Test
        /// </param>
        /// <param name="conditionResult"></param>
        /// <param name="lastUpdatedAtUnix"></param>
        /// <param name="metadata"></param>
        /// <param name="rootFolderId"></param>
        /// <param name="rootFolderName"></param>
        /// <param name="environment"></param>
        /// <param name="creditsUsed">
        /// Credits billed for this test run. None for runs created before cost tracking.
        /// </param>
        /// <param name="charging">
        /// Finalized billing and provider-usage breakdown for this test run.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedUnitTestRunResponseModel(
            string testRunId,
            string testInvocationId,
            string agentId,
            global::ElevenLabs.TestRunStatus status,
            string testId,
            global::ElevenLabs.TestInfoVariant12? testInfo,
            string? branchId,
            string? versionId,
            bool? ranAgainstDraft,
            string? workflowNodeId,
            global::System.Collections.Generic.IList<global::ElevenLabs.PermittedConversationHistoryTranscriptCommonModel>? agentResponses,
            global::System.Collections.Generic.IList<global::ElevenLabs.TriggeredGuardrailCommonModel>? triggeredGuardrails,
            string? testName,
            global::ElevenLabs.TestConditionResultCommonModel? conditionResult,
            int? lastUpdatedAtUnix,
            global::ElevenLabs.TestRunMetadata? metadata,
            string? rootFolderId,
            string? rootFolderName,
            string? environment,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? creditsUsed,
            global::ElevenLabs.AnyOf<global::ElevenLabs.ConversationChargingCommonModel, global::ElevenLabs.Withheld>? charging)
        {
            this.TestRunId = testRunId ?? throw new global::System.ArgumentNullException(nameof(testRunId));
            this.TestInfo = testInfo;
            this.TestInvocationId = testInvocationId ?? throw new global::System.ArgumentNullException(nameof(testInvocationId));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.BranchId = branchId;
            this.VersionId = versionId;
            this.RanAgainstDraft = ranAgainstDraft;
            this.WorkflowNodeId = workflowNodeId;
            this.Status = status;
            this.AgentResponses = agentResponses;
            this.TriggeredGuardrails = triggeredGuardrails;
            this.TestId = testId ?? throw new global::System.ArgumentNullException(nameof(testId));
            this.TestName = testName;
            this.ConditionResult = conditionResult;
            this.LastUpdatedAtUnix = lastUpdatedAtUnix;
            this.Metadata = metadata;
            this.RootFolderId = rootFolderId;
            this.RootFolderName = rootFolderName;
            this.Environment = environment;
            this.CreditsUsed = creditsUsed;
            this.Charging = charging;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedUnitTestRunResponseModel" /> class.
        /// </summary>
        public PermittedUnitTestRunResponseModel()
        {
        }

    }
}