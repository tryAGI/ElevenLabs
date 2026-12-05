
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAgentIssuesPageResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issues")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.AgentIssueResponseModel> Issues { get; set; }

        /// <summary>
        /// Deprecated: use `issues`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_conversation_tickets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.AgentIssueResponseModel> AgentConversationTickets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentIssuesPageResponseModel" /> class.
        /// </summary>
        /// <param name="issues"></param>
        /// <param name="agentConversationTickets">
        /// Deprecated: use `issues`.
        /// </param>
        /// <param name="hasMore"></param>
        /// <param name="nextCursor"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAgentIssuesPageResponseModel(
            global::System.Collections.Generic.IList<global::ElevenLabs.AgentIssueResponseModel> issues,
            global::System.Collections.Generic.IList<global::ElevenLabs.AgentIssueResponseModel> agentConversationTickets,
            bool hasMore,
            string? nextCursor)
        {
            this.Issues = issues ?? throw new global::System.ArgumentNullException(nameof(issues));
            this.AgentConversationTickets = agentConversationTickets ?? throw new global::System.ArgumentNullException(nameof(agentConversationTickets));
            this.NextCursor = nextCursor;
            this.HasMore = hasMore;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentIssuesPageResponseModel" /> class.
        /// </summary>
        public GetAgentIssuesPageResponseModel()
        {
        }

    }
}