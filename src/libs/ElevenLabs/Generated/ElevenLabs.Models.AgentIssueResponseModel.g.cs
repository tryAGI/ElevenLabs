
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentIssueResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issue_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IssueId { get; set; }

        /// <summary>
        /// Deprecated: use `issue_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentqa_ticket_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentqaTicketId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner_user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("needs_clustering")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool NeedsClustering { get; set; }

        /// <summary>
        /// One-line headline for the agent issue. None only on issues created before titles existed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Always null. Issue types are labels, written as `issue_type:&lt;value&gt;`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issue_type")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public object? IssueType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Labels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ConversationIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_seen_unix_secs")]
        public int? FirstSeenUnixSecs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_seen_unix_secs")]
        public int? LastSeenUnixSecs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("qa_comment")]
        public string? QaComment { get; set; }

        /// <summary>
        /// Discussion of how to resolve the agent issue, oldest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("comments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.IssueCommentResponseModel> Comments { get; set; }

        /// <summary>
        /// Deprecated: use `comments`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ticket_comments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.IssueCommentResponseModel> TicketComments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn_comments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.TurnCommentResponseModel> TurnComments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AgentIssueStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AgentIssueStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public global::ElevenLabs.AgentIssuePriority? Priority { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority_changes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.IssuePriorityChangeResponseModel> PriorityChanges { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_changes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.IssueStatusChangeResponseModel> StatusChanges { get; set; }

        /// <summary>
        /// The agent issue this one was merged into, set while its status is 'merged'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("merged_into_issue_id")]
        public string? MergedIntoIssueId { get; set; }

        /// <summary>
        /// Deprecated: use `merged_into_issue_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("merged_into_ticket_id")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? MergedIntoTicketId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AgentIssueSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AgentIssueSource Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignee_user_id")]
        public string? AssigneeUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at_unix_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAtUnixSecs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at_unix_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int UpdatedAtUnixSecs { get; set; }

        /// <summary>
        /// Where the list's `search` query matched. Set only on searched lists.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_match")]
        public global::ElevenLabs.IssueSearchMatchResponseModel? SearchMatch { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIssueResponseModel" /> class.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="agentqaTicketId">
        /// Deprecated: use `issue_id`.
        /// </param>
        /// <param name="workspaceId"></param>
        /// <param name="ownerUserId"></param>
        /// <param name="agentId"></param>
        /// <param name="needsClustering"></param>
        /// <param name="labels"></param>
        /// <param name="conversationIds"></param>
        /// <param name="comments">
        /// Discussion of how to resolve the agent issue, oldest first.
        /// </param>
        /// <param name="ticketComments">
        /// Deprecated: use `comments`.
        /// </param>
        /// <param name="turnComments"></param>
        /// <param name="status"></param>
        /// <param name="priorityChanges"></param>
        /// <param name="statusChanges"></param>
        /// <param name="source"></param>
        /// <param name="createdAtUnixSecs"></param>
        /// <param name="updatedAtUnixSecs"></param>
        /// <param name="title">
        /// One-line headline for the agent issue. None only on issues created before titles existed.
        /// </param>
        /// <param name="firstSeenUnixSecs"></param>
        /// <param name="lastSeenUnixSecs"></param>
        /// <param name="qaComment"></param>
        /// <param name="priority"></param>
        /// <param name="mergedIntoIssueId">
        /// The agent issue this one was merged into, set while its status is 'merged'.
        /// </param>
        /// <param name="assigneeUserId"></param>
        /// <param name="searchMatch">
        /// Where the list's `search` query matched. Set only on searched lists.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentIssueResponseModel(
            string issueId,
            string agentqaTicketId,
            string workspaceId,
            string ownerUserId,
            string agentId,
            bool needsClustering,
            global::System.Collections.Generic.IList<string> labels,
            global::System.Collections.Generic.IList<string> conversationIds,
            global::System.Collections.Generic.IList<global::ElevenLabs.IssueCommentResponseModel> comments,
            global::System.Collections.Generic.IList<global::ElevenLabs.IssueCommentResponseModel> ticketComments,
            global::System.Collections.Generic.IList<global::ElevenLabs.TurnCommentResponseModel> turnComments,
            global::ElevenLabs.AgentIssueStatus status,
            global::System.Collections.Generic.IList<global::ElevenLabs.IssuePriorityChangeResponseModel> priorityChanges,
            global::System.Collections.Generic.IList<global::ElevenLabs.IssueStatusChangeResponseModel> statusChanges,
            global::ElevenLabs.AgentIssueSource source,
            int createdAtUnixSecs,
            int updatedAtUnixSecs,
            string? title,
            int? firstSeenUnixSecs,
            int? lastSeenUnixSecs,
            string? qaComment,
            global::ElevenLabs.AgentIssuePriority? priority,
            string? mergedIntoIssueId,
            string? assigneeUserId,
            global::ElevenLabs.IssueSearchMatchResponseModel? searchMatch)
        {
            this.IssueId = issueId ?? throw new global::System.ArgumentNullException(nameof(issueId));
            this.AgentqaTicketId = agentqaTicketId ?? throw new global::System.ArgumentNullException(nameof(agentqaTicketId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.OwnerUserId = ownerUserId ?? throw new global::System.ArgumentNullException(nameof(ownerUserId));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.NeedsClustering = needsClustering;
            this.Title = title;
            this.Labels = labels ?? throw new global::System.ArgumentNullException(nameof(labels));
            this.ConversationIds = conversationIds ?? throw new global::System.ArgumentNullException(nameof(conversationIds));
            this.FirstSeenUnixSecs = firstSeenUnixSecs;
            this.LastSeenUnixSecs = lastSeenUnixSecs;
            this.QaComment = qaComment;
            this.Comments = comments ?? throw new global::System.ArgumentNullException(nameof(comments));
            this.TicketComments = ticketComments ?? throw new global::System.ArgumentNullException(nameof(ticketComments));
            this.TurnComments = turnComments ?? throw new global::System.ArgumentNullException(nameof(turnComments));
            this.Status = status;
            this.Priority = priority;
            this.PriorityChanges = priorityChanges ?? throw new global::System.ArgumentNullException(nameof(priorityChanges));
            this.StatusChanges = statusChanges ?? throw new global::System.ArgumentNullException(nameof(statusChanges));
            this.MergedIntoIssueId = mergedIntoIssueId;
            this.Source = source;
            this.AssigneeUserId = assigneeUserId;
            this.CreatedAtUnixSecs = createdAtUnixSecs;
            this.UpdatedAtUnixSecs = updatedAtUnixSecs;
            this.SearchMatch = searchMatch;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIssueResponseModel" /> class.
        /// </summary>
        public AgentIssueResponseModel()
        {
        }

    }
}