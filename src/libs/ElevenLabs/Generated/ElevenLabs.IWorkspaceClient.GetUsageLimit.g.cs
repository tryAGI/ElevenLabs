#nullable enable

namespace ElevenLabs
{
    public partial interface IWorkspaceClient
    {
        /// <summary>
        /// Get Member Usage Limit<br/>
        /// Returns the monthly credit usage limit of a workspace member or service account. Limited to workspace administrators and to service accounts with the `usage_limits_manage` workspace permission.
        /// </summary>
        /// <param name="userId">
        /// User ID of the target user.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.GetMemberUsageLimitResponseModel> GetUsageLimitAsync(
            string userId,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Member Usage Limit<br/>
        /// Returns the monthly credit usage limit of a workspace member or service account. Limited to workspace administrators and to service accounts with the `usage_limits_manage` workspace permission.
        /// </summary>
        /// <param name="userId">
        /// User ID of the target user.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.GetMemberUsageLimitResponseModel>> GetUsageLimitAsResponseAsync(
            string userId,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}