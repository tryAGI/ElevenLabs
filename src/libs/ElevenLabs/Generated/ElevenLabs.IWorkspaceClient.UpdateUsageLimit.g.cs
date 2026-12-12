#nullable enable

namespace ElevenLabs
{
    public partial interface IWorkspaceClient
    {
        /// <summary>
        /// Update Billing Group Usage Limit<br/>
        /// Sets the monthly credit usage limit of a billing group, or removes it with `unlimited`. Requires admin access.
        /// </summary>
        /// <param name="groupId">
        /// The ID of the target group.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.UpdateWorkspaceGroupUsageLimitResponseModel> UpdateUsageLimitAsync(
            string groupId,

            global::ElevenLabs.UpdateWorkspaceGroupUsageLimitRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Billing Group Usage Limit<br/>
        /// Sets the monthly credit usage limit of a billing group, or removes it with `unlimited`. Requires admin access.
        /// </summary>
        /// <param name="groupId">
        /// The ID of the target group.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.UpdateWorkspaceGroupUsageLimitResponseModel>> UpdateUsageLimitAsResponseAsync(
            string groupId,

            global::ElevenLabs.UpdateWorkspaceGroupUsageLimitRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Billing Group Usage Limit<br/>
        /// Sets the monthly credit usage limit of a billing group, or removes it with `unlimited`. Requires admin access.
        /// </summary>
        /// <param name="groupId">
        /// The ID of the target group.
        /// </param>
        /// <param name="usageLimit">
        /// Monthly credit usage limit shared by the billing group. Use `unlimited` to remove the limit.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.UpdateWorkspaceGroupUsageLimitResponseModel> UpdateUsageLimitAsync(
            string groupId,
            global::ElevenLabs.AnyOf<int?, string> usageLimit,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}