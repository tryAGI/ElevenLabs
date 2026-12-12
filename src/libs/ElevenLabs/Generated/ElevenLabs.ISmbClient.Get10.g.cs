#nullable enable

namespace ElevenLabs
{
    public partial interface ISmbClient
    {
        /// <summary>
        /// Get Reseller Workspace Usage<br/>
        /// Usage per channel for one workspace over the window
        /// </summary>
        /// <param name="workspaceId">
        /// ID of the customer workspace. Returned when you provision one; list them with `GET /v1/reception/reseller/workspaces`.
        /// </param>
        /// <param name="startUnix">
        /// Start of the usage window, inclusive
        /// </param>
        /// <param name="endUnix">
        /// End of the usage window, exclusive
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.ResellerWorkspaceUsage> Get10Async(
            string workspaceId,
            int startUnix,
            int endUnix,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Reseller Workspace Usage<br/>
        /// Usage per channel for one workspace over the window
        /// </summary>
        /// <param name="workspaceId">
        /// ID of the customer workspace. Returned when you provision one; list them with `GET /v1/reception/reseller/workspaces`.
        /// </param>
        /// <param name="startUnix">
        /// Start of the usage window, inclusive
        /// </param>
        /// <param name="endUnix">
        /// End of the usage window, exclusive
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.ResellerWorkspaceUsage>> Get10AsResponseAsync(
            string workspaceId,
            int startUnix,
            int endUnix,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}