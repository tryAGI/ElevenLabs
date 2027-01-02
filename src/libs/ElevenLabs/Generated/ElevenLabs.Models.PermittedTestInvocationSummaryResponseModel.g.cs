
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedTestInvocationSummaryResponseModel
    {
        /// <summary>
        /// The ID of the test invocation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The user-provided name of the test invocation, if one was set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The ID of the agent this test invocation belongs to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// The ID of the branch this test invocation was run on
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branch_id")]
        public string? BranchId { get; set; }

        /// <summary>
        /// The ID of the agent version this test invocation ran against. For draft or config-override runs this is the version those uncommitted changes were applied on top of. None only for runs recorded before this field existed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        public string? VersionId { get; set; }

        /// <summary>
        /// Whether the run included uncommitted changes (a saved draft or an ad-hoc config override) layered on top of version_id.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ran_against_draft")]
        public bool? RanAgainstDraft { get; set; }

        /// <summary>
        /// Whether the test runs in this invocation did not all execute against the same version, which happens when a subset of runs was resubmitted after the original run. When true, version_id describes the most recent resubmit rather than every run.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runs_diverged_from_version")]
        public bool? RunsDivergedFromVersion { get; set; }

        /// <summary>
        /// Creation time of the test invocation in unix seconds
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at_unix_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAtUnixSecs { get; set; }

        /// <summary>
        /// Number of test runs in this invocation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_run_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TestRunCount { get; set; }

        /// <summary>
        /// Number of test runs that passed
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passed_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PassedCount { get; set; }

        /// <summary>
        /// Number of test runs that failed
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int FailedCount { get; set; }

        /// <summary>
        /// Number of test runs that are pending
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pending_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PendingCount { get; set; }

        /// <summary>
        /// Number of test runs that were cancelled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancelled_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CancelledCount { get; set; }

        /// <summary>
        /// Display title of the test invocation: the user-provided name when set, otherwise the folder name, single test name, or test count.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        /// The access information of the test invocation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_info")]
        public global::ElevenLabs.PermittedResourceAccessInfo? AccessInfo { get; set; }

        /// <summary>
        /// Number of times each test was repeated in this invocation<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat_count")]
        public int? RepeatCount { get; set; }

        /// <summary>
        /// Whether this test invocation was cancelled<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancelled")]
        public bool? Cancelled { get; set; }

        /// <summary>
        /// Total credits billed across test runs in this invocation. None when no run has cost data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits_used")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? CreditsUsed { get; set; }

        /// <summary>
        /// Total USD price across test runs in this invocation. None when no run has price data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_price")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? TotalPrice { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTestInvocationSummaryResponseModel" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the test invocation
        /// </param>
        /// <param name="createdAtUnixSecs">
        /// Creation time of the test invocation in unix seconds
        /// </param>
        /// <param name="testRunCount">
        /// Number of test runs in this invocation
        /// </param>
        /// <param name="passedCount">
        /// Number of test runs that passed
        /// </param>
        /// <param name="failedCount">
        /// Number of test runs that failed
        /// </param>
        /// <param name="pendingCount">
        /// Number of test runs that are pending
        /// </param>
        /// <param name="cancelledCount">
        /// Number of test runs that were cancelled
        /// </param>
        /// <param name="title">
        /// Display title of the test invocation: the user-provided name when set, otherwise the folder name, single test name, or test count.
        /// </param>
        /// <param name="name">
        /// The user-provided name of the test invocation, if one was set.
        /// </param>
        /// <param name="agentId">
        /// The ID of the agent this test invocation belongs to
        /// </param>
        /// <param name="branchId">
        /// The ID of the branch this test invocation was run on
        /// </param>
        /// <param name="versionId">
        /// The ID of the agent version this test invocation ran against. For draft or config-override runs this is the version those uncommitted changes were applied on top of. None only for runs recorded before this field existed.
        /// </param>
        /// <param name="ranAgainstDraft">
        /// Whether the run included uncommitted changes (a saved draft or an ad-hoc config override) layered on top of version_id.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="runsDivergedFromVersion">
        /// Whether the test runs in this invocation did not all execute against the same version, which happens when a subset of runs was resubmitted after the original run. When true, version_id describes the most recent resubmit rather than every run.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="accessInfo">
        /// The access information of the test invocation
        /// </param>
        /// <param name="repeatCount">
        /// Number of times each test was repeated in this invocation<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="cancelled">
        /// Whether this test invocation was cancelled<br/>
        /// Default Value: false
        /// </param>
        /// <param name="creditsUsed">
        /// Total credits billed across test runs in this invocation. None when no run has cost data.
        /// </param>
        /// <param name="totalPrice">
        /// Total USD price across test runs in this invocation. None when no run has price data.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedTestInvocationSummaryResponseModel(
            string id,
            int createdAtUnixSecs,
            int testRunCount,
            int passedCount,
            int failedCount,
            int pendingCount,
            int cancelledCount,
            string title,
            string? name,
            string? agentId,
            string? branchId,
            string? versionId,
            bool? ranAgainstDraft,
            bool? runsDivergedFromVersion,
            global::ElevenLabs.PermittedResourceAccessInfo? accessInfo,
            int? repeatCount,
            bool? cancelled,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? creditsUsed,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? totalPrice)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.AgentId = agentId;
            this.BranchId = branchId;
            this.VersionId = versionId;
            this.RanAgainstDraft = ranAgainstDraft;
            this.RunsDivergedFromVersion = runsDivergedFromVersion;
            this.CreatedAtUnixSecs = createdAtUnixSecs;
            this.TestRunCount = testRunCount;
            this.PassedCount = passedCount;
            this.FailedCount = failedCount;
            this.PendingCount = pendingCount;
            this.CancelledCount = cancelledCount;
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.AccessInfo = accessInfo;
            this.RepeatCount = repeatCount;
            this.Cancelled = cancelled;
            this.CreditsUsed = creditsUsed;
            this.TotalPrice = totalPrice;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTestInvocationSummaryResponseModel" /> class.
        /// </summary>
        public PermittedTestInvocationSummaryResponseModel()
        {
        }

    }
}