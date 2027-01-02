#nullable enable

namespace ElevenLabs
{
    public partial interface IElevenLabsClient
    {
        /// <summary>
        /// Add Comment To Agent Issue<br/>
        /// Append a comment discussing how to resolve the agent issue. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AgentIssueResponseModel> AddCommentAsync(
            string issueId,

            global::ElevenLabs.AddIssueCommentRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Comment To Agent Issue<br/>
        /// Append a comment discussing how to resolve the agent issue. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.AgentIssueResponseModel>> AddCommentAsResponseAsync(
            string issueId,

            global::ElevenLabs.AddIssueCommentRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Comment To Agent Issue<br/>
        /// Append a comment discussing how to resolve the agent issue. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="comment">
        /// A comment discussing how to resolve the agent issue.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AgentIssueResponseModel> AddCommentAsync(
            string issueId,
            string comment,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}