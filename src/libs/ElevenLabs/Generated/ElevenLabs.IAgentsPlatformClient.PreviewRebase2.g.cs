#nullable enable

namespace ElevenLabs
{
    public partial interface IAgentsPlatformClient
    {
        /// <summary>
        /// Preview Scoped Rebased Configuration<br/>
        /// Like the rebase preview, as its permitted model: what the caller can't view is replaced by withheld markers.
        /// </summary>
        /// <param name="agentId">
        /// The id of an agent. This is returned on agent creation.
        /// </param>
        /// <param name="branchId">
        /// Unique identifier for the source branch to merge from.
        /// </param>
        /// <param name="sourceBranchId">
        /// The ID of the branch to pull changes from. Defaults to the agent's main branch.
        /// </param>
        /// <param name="includeProcedureGeneratedWorkflowElements">
        /// Whether to include the workflow nodes and edges generated from structured procedures. When false, the workflow contains only authored elements.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.PermittedMergePreviewResponseModel> PreviewRebase2Async(
            string agentId,
            string branchId,
            string? sourceBranchId = default,
            bool? includeProcedureGeneratedWorkflowElements = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preview Scoped Rebased Configuration<br/>
        /// Like the rebase preview, as its permitted model: what the caller can't view is replaced by withheld markers.
        /// </summary>
        /// <param name="agentId">
        /// The id of an agent. This is returned on agent creation.
        /// </param>
        /// <param name="branchId">
        /// Unique identifier for the source branch to merge from.
        /// </param>
        /// <param name="sourceBranchId">
        /// The ID of the branch to pull changes from. Defaults to the agent's main branch.
        /// </param>
        /// <param name="includeProcedureGeneratedWorkflowElements">
        /// Whether to include the workflow nodes and edges generated from structured procedures. When false, the workflow contains only authored elements.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.PermittedMergePreviewResponseModel>> PreviewRebase2AsResponseAsync(
            string agentId,
            string branchId,
            string? sourceBranchId = default,
            bool? includeProcedureGeneratedWorkflowElements = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}