#nullable enable

namespace ElevenLabs
{
    public partial interface IElevenLabsClient
    {
        /// <summary>
        /// Add Turn Comment To Agent Issue<br/>
        /// Append a turn-level comment to an agent issue. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AgentIssueResponseModel> AddTurnCommentAsync(
            string issueId,

            global::ElevenLabs.AddTurnCommentRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Turn Comment To Agent Issue<br/>
        /// Append a turn-level comment to an agent issue. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.AgentIssueResponseModel>> AddTurnCommentAsResponseAsync(
            string issueId,

            global::ElevenLabs.AddTurnCommentRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Turn Comment To Agent Issue<br/>
        /// Append a turn-level comment to an agent issue. Requires viewer access to the issue's agent.
        /// </summary>
        /// <param name="issueId"></param>
        /// <param name="turnIndex">
        /// Zero-based index of the transcript turn this comment refers to.
        /// </param>
        /// <param name="comment">
        /// What went wrong at this turn.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AgentIssueResponseModel> AddTurnCommentAsync(
            string issueId,
            int turnIndex,
            string comment,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}