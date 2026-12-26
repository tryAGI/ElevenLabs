
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchAgentIssueRequestModel
    {
        /// <summary>
        /// If provided, updates the agent issue's title. Omit to leave unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// If provided, updates the agent issue's description. Omit to leave unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("qa_comment")]
        public string? QaComment { get; set; }

        /// <summary>
        /// If provided, updates the agent issue's status. Omit to leave unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public global::ElevenLabs.AgentIssueStatus? Status { get; set; }

        /// <summary>
        /// If provided, updates who is responsible for resolving this agent issue. Must be a workspace member with at least viewer access to the agent. Pass null to unassign. Omit to leave unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignee_user_id")]
        public string? AssigneeUserId { get; set; }

        /// <summary>
        /// If provided, updates how urgently the agent issue needs attention. Pass null to clear it. Omit to leave unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public global::ElevenLabs.AgentIssuePriority? Priority { get; set; }

        /// <summary>
        /// If provided, replaces the agent issue's labels with this list. Pass an empty list to remove them all. Omit to leave unchanged. Each label is trimmed and must be 1 to 50 characters; duplicates are dropped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.IList<string>? Labels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchAgentIssueRequestModel" /> class.
        /// </summary>
        /// <param name="title">
        /// If provided, updates the agent issue's title. Omit to leave unchanged.
        /// </param>
        /// <param name="qaComment">
        /// If provided, updates the agent issue's description. Omit to leave unchanged.
        /// </param>
        /// <param name="status">
        /// If provided, updates the agent issue's status. Omit to leave unchanged.
        /// </param>
        /// <param name="assigneeUserId">
        /// If provided, updates who is responsible for resolving this agent issue. Must be a workspace member with at least viewer access to the agent. Pass null to unassign. Omit to leave unchanged.
        /// </param>
        /// <param name="priority">
        /// If provided, updates how urgently the agent issue needs attention. Pass null to clear it. Omit to leave unchanged.
        /// </param>
        /// <param name="labels">
        /// If provided, replaces the agent issue's labels with this list. Pass an empty list to remove them all. Omit to leave unchanged. Each label is trimmed and must be 1 to 50 characters; duplicates are dropped.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchAgentIssueRequestModel(
            string? title,
            string? qaComment,
            global::ElevenLabs.AgentIssueStatus? status,
            string? assigneeUserId,
            global::ElevenLabs.AgentIssuePriority? priority,
            global::System.Collections.Generic.IList<string>? labels)
        {
            this.Title = title;
            this.QaComment = qaComment;
            this.Status = status;
            this.AssigneeUserId = assigneeUserId;
            this.Priority = priority;
            this.Labels = labels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchAgentIssueRequestModel" /> class.
        /// </summary>
        public PatchAgentIssueRequestModel()
        {
        }

    }
}