#nullable enable

namespace ElevenLabs
{
    public partial interface ISmbClient
    {
        /// <summary>
        /// List Reseller Workspaces Usage<br/>
        /// Usage per channel over the window for each workspace attributed to the caller's reseller, with cursor-based pagination; a workspace with no usage has empty totals. On an enterprise contract usage counts by when it was recorded, the same windows ElevenLabs bills from; otherwise by when the conversation started
        /// </summary>
        /// <param name="startUnix">
        /// Start of the usage window, inclusive
        /// </param>
        /// <param name="endUnix">
        /// End of the usage window, exclusive
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from previous response
        /// </param>
        /// <param name="pageSize">
        /// Number of workspaces per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.ResellerWorkspacesUsageResponse> List11Async(
            int startUnix,
            int endUnix,
            string? cursor = default,
            int? pageSize = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Reseller Workspaces Usage<br/>
        /// Usage per channel over the window for each workspace attributed to the caller's reseller, with cursor-based pagination; a workspace with no usage has empty totals. On an enterprise contract usage counts by when it was recorded, the same windows ElevenLabs bills from; otherwise by when the conversation started
        /// </summary>
        /// <param name="startUnix">
        /// Start of the usage window, inclusive
        /// </param>
        /// <param name="endUnix">
        /// End of the usage window, exclusive
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from previous response
        /// </param>
        /// <param name="pageSize">
        /// Number of workspaces per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.ResellerWorkspacesUsageResponse>> List11AsResponseAsync(
            int startUnix,
            int endUnix,
            string? cursor = default,
            int? pageSize = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps List11Async as an IAsyncEnumerable&lt;global::ElevenLabs.ResellerWorkspaceUsage&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="startUnix">
        /// Start of the usage window, inclusive
        /// </param>
        /// <param name="endUnix">
        /// End of the usage window, exclusive
        /// </param>
        /// <param name="pageSize">
        /// Number of workspaces per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="cursor">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::ElevenLabs.ResellerWorkspaceUsage> List11AutoPagingAsync(
            int startUnix,
            int endUnix,             int? pageSize = default,
            string? cursor = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}