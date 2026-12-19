
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentBranchSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_committed_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int LastCommittedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_archived")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsArchived { get; set; }

        /// <summary>
        /// Default Value: writer_perms_required
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protection_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.BranchProtectionStatusJsonConverter))]
        public global::ElevenLabs.BranchProtectionStatus? ProtectionStatus { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_rebase")]
        public bool? AutoRebase { get; set; }

        /// <summary>
        /// Set while the branch is kept in sync with another branch: automatically (`auto_rebase`), or with a chosen branch other than main. Null otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sync_status")]
        public global::ElevenLabs.BranchSyncStatus? SyncStatus { get; set; }

        /// <summary>
        /// Access information for the branch
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_info")]
        public global::ElevenLabs.ResourceAccessInfo? AccessInfo { get; set; }

        /// <summary>
        /// Percentage of traffic live on the branch<br/>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_live_percentage")]
        public double? CurrentLivePercentage { get; set; }

        /// <summary>
        /// ID of the parent branch
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_branch_id")]
        public string? ParentBranchId { get; set; }

        /// <summary>
        /// ID of the branch `commits_ahead` and `commits_behind` compare against: the branch it was created from, or the branch it is kept in sync with while `auto_rebase` is on (main when that branch is archived). Null for main itself.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_branch_id")]
        public string? BaseBranchId { get; set; }

        /// <summary>
        /// Whether a draft exists for the branch<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("draft_exists")]
        public bool? DraftExists { get; set; }

        /// <summary>
        /// Unix seconds when the caller's draft on this branch was first created, or null when they have no draft. A draft created before last_committed_at was written against a config the branch has since moved past, so it may not reflect the current one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("draft_created_at")]
        public int? DraftCreatedAt { get; set; }

        /// <summary>
        /// Whether the caller's draft on this branch was created before the branch's last commit, meaning it was written against a config the branch has since moved past and may not reflect the current one.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("draft_is_behind_tip")]
        public bool? DraftIsBehindTip { get; set; }

        /// <summary>
        /// Number of calls in the last 7 days<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls_7d")]
        public int? Calls7d { get; set; }

        /// <summary>
        /// Number of commits on this branch not yet on its base branch: the branch it was created from, or the branch it is kept in sync with while `auto_rebase` is on (main when that branch is archived). Relative to their common ancestor. Null if it could not be computed (e.g. no common ancestor, or the branch history exceeds the comparison budget).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commits_ahead")]
        public int? CommitsAhead { get; set; }

        /// <summary>
        /// Number of commits on its base branch not yet incorporated into this branch. The base branch is the branch it was created from, or the branch it is kept in sync with while `auto_rebase` is on (main when that branch is archived). Relative to their common ancestor. Null if it could not be computed (e.g. no common ancestor, or the branch history exceeds the comparison budget).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commits_behind")]
        public int? CommitsBehind { get; set; }

        /// <summary>
        /// ID of the branch this branch's tip version was merged into, if any
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("merged_into_branch_id")]
        public string? MergedIntoBranchId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentBranchSummary" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="agentId"></param>
        /// <param name="description"></param>
        /// <param name="createdAt"></param>
        /// <param name="lastCommittedAt"></param>
        /// <param name="isArchived"></param>
        /// <param name="protectionStatus">
        /// Default Value: writer_perms_required
        /// </param>
        /// <param name="autoRebase">
        /// Default Value: false
        /// </param>
        /// <param name="syncStatus">
        /// Set while the branch is kept in sync with another branch: automatically (`auto_rebase`), or with a chosen branch other than main. Null otherwise.
        /// </param>
        /// <param name="accessInfo">
        /// Access information for the branch
        /// </param>
        /// <param name="currentLivePercentage">
        /// Percentage of traffic live on the branch<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="parentBranchId">
        /// ID of the parent branch
        /// </param>
        /// <param name="baseBranchId">
        /// ID of the branch `commits_ahead` and `commits_behind` compare against: the branch it was created from, or the branch it is kept in sync with while `auto_rebase` is on (main when that branch is archived). Null for main itself.
        /// </param>
        /// <param name="draftExists">
        /// Whether a draft exists for the branch<br/>
        /// Default Value: false
        /// </param>
        /// <param name="draftCreatedAt">
        /// Unix seconds when the caller's draft on this branch was first created, or null when they have no draft. A draft created before last_committed_at was written against a config the branch has since moved past, so it may not reflect the current one.
        /// </param>
        /// <param name="draftIsBehindTip">
        /// Whether the caller's draft on this branch was created before the branch's last commit, meaning it was written against a config the branch has since moved past and may not reflect the current one.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="calls7d">
        /// Number of calls in the last 7 days<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="commitsAhead">
        /// Number of commits on this branch not yet on its base branch: the branch it was created from, or the branch it is kept in sync with while `auto_rebase` is on (main when that branch is archived). Relative to their common ancestor. Null if it could not be computed (e.g. no common ancestor, or the branch history exceeds the comparison budget).
        /// </param>
        /// <param name="commitsBehind">
        /// Number of commits on its base branch not yet incorporated into this branch. The base branch is the branch it was created from, or the branch it is kept in sync with while `auto_rebase` is on (main when that branch is archived). Relative to their common ancestor. Null if it could not be computed (e.g. no common ancestor, or the branch history exceeds the comparison budget).
        /// </param>
        /// <param name="mergedIntoBranchId">
        /// ID of the branch this branch's tip version was merged into, if any
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentBranchSummary(
            string id,
            string name,
            string agentId,
            string description,
            int createdAt,
            int lastCommittedAt,
            bool isArchived,
            global::ElevenLabs.BranchProtectionStatus? protectionStatus,
            bool? autoRebase,
            global::ElevenLabs.BranchSyncStatus? syncStatus,
            global::ElevenLabs.ResourceAccessInfo? accessInfo,
            double? currentLivePercentage,
            string? parentBranchId,
            string? baseBranchId,
            bool? draftExists,
            int? draftCreatedAt,
            bool? draftIsBehindTip,
            int? calls7d,
            int? commitsAhead,
            int? commitsBehind,
            string? mergedIntoBranchId)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.CreatedAt = createdAt;
            this.LastCommittedAt = lastCommittedAt;
            this.IsArchived = isArchived;
            this.ProtectionStatus = protectionStatus;
            this.AutoRebase = autoRebase;
            this.SyncStatus = syncStatus;
            this.AccessInfo = accessInfo;
            this.CurrentLivePercentage = currentLivePercentage;
            this.ParentBranchId = parentBranchId;
            this.BaseBranchId = baseBranchId;
            this.DraftExists = draftExists;
            this.DraftCreatedAt = draftCreatedAt;
            this.DraftIsBehindTip = draftIsBehindTip;
            this.Calls7d = calls7d;
            this.CommitsAhead = commitsAhead;
            this.CommitsBehind = commitsBehind;
            this.MergedIntoBranchId = mergedIntoBranchId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentBranchSummary" /> class.
        /// </summary>
        public AgentBranchSummary()
        {
        }

    }
}