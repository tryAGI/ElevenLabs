#nullable enable

namespace ElevenLabs
{
    public partial interface IAgentsPlatformClient
    {
        /// <summary>
        /// Revert A Branch To A Version<br/>
        /// Commit a new version on the branch with the content of an earlier version of the agent. The request fails with 409 if the branch tip is no longer `expected_tip_version_id`.
        /// </summary>
        /// <param name="agentId">
        /// The id of an agent. This is returned on agent creation.
        /// </param>
        /// <param name="branchId">
        /// Unique identifier for the branch.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RevertAsync(
            string agentId,
            string branchId,

            global::ElevenLabs.BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revert A Branch To A Version<br/>
        /// Commit a new version on the branch with the content of an earlier version of the agent. The request fails with 409 if the branch tip is no longer `expected_tip_version_id`.
        /// </summary>
        /// <param name="agentId">
        /// The id of an agent. This is returned on agent creation.
        /// </param>
        /// <param name="branchId">
        /// Unique identifier for the branch.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<string>> RevertAsResponseAsync(
            string agentId,
            string branchId,

            global::ElevenLabs.BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revert A Branch To A Version<br/>
        /// Commit a new version on the branch with the content of an earlier version of the agent. The request fails with 409 if the branch tip is no longer `expected_tip_version_id`.
        /// </summary>
        /// <param name="agentId">
        /// The id of an agent. This is returned on agent creation.
        /// </param>
        /// <param name="branchId">
        /// Unique identifier for the branch.
        /// </param>
        /// <param name="versionId">
        /// Version of the agent whose content the branch goes back to.
        /// </param>
        /// <param name="expectedTipVersionId">
        /// Tip version of the branch the caller last saw. If the branch has a different tip when the revert runs, nothing changes and the request fails with 409 `branch_tip_changed`: load the branch again and retry.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> RevertAsync(
            string agentId,
            string branchId,
            string versionId,
            string expectedTipVersionId,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}