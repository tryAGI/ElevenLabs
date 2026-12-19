#nullable enable

namespace ElevenLabs
{
    public partial interface IElevenLabsClient
    {
        /// <summary>
        /// Update Agent Issue<br/>
        /// Update an agent issue's title, comment, status, priority, labels, and/or assignee. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AgentIssueResponseModel> Update3Async(
            string issueId,

            global::ElevenLabs.PatchAgentIssueRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent Issue<br/>
        /// Update an agent issue's title, comment, status, priority, labels, and/or assignee. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.AgentIssueResponseModel>> Update3AsResponseAsync(
            string issueId,

            global::ElevenLabs.PatchAgentIssueRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent Issue<br/>
        /// Update an agent issue's title, comment, status, priority, labels, and/or assignee. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AgentIssueResponseModel> Update3Async(
            string issueId,
            string? title = default,
            string? qaComment = default,
            global::ElevenLabs.AgentIssueStatus? status = default,
            string? assigneeUserId = default,
            global::ElevenLabs.AgentIssuePriority? priority = default,
            global::System.Collections.Generic.IList<string>? labels = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}