
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MergeAgentIssuesRequestModel
    {
        /// <summary>
        /// Open issues of the same agent to fold into this one. They are kept with status 'merged', pointing at this issue.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_issue_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SourceIssueIds { get; set; }

        /// <summary>
        /// Deprecated: use `source_issue_ids`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_ticket_ids")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::System.Collections.Generic.IList<string>? SourceTicketIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAgentIssuesRequestModel" /> class.
        /// </summary>
        /// <param name="sourceIssueIds">
        /// Open issues of the same agent to fold into this one. They are kept with status 'merged', pointing at this issue.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MergeAgentIssuesRequestModel(
            global::System.Collections.Generic.IList<string> sourceIssueIds)
        {
            this.SourceIssueIds = sourceIssueIds ?? throw new global::System.ArgumentNullException(nameof(sourceIssueIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAgentIssuesRequestModel" /> class.
        /// </summary>
        public MergeAgentIssuesRequestModel()
        {
        }

    }
}