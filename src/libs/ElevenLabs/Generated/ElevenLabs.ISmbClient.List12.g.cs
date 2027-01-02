#nullable enable

namespace ElevenLabs
{
    public partial interface ISmbClient
    {
        /// <summary>
        /// List Reseller Workspaces Billing Periods<br/>
        /// Closed billing periods for each workspace attributed to the caller's reseller: the tier's allowance and what was used against it, as of the close. With cursor-based pagination over workspaces
        /// </summary>
        /// <param name="periods">
        /// The latest N closed periods per workspace. Give this or `ended_after_unix`
        /// </param>
        /// <param name="endedAfterUnix">
        /// Closed periods that ended at or after this time, at most 366 days ago. Give this or `periods`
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
        global::System.Threading.Tasks.Task<global::ElevenLabs.ReceptionResellerWorkspacesBillingPeriodsResponse> List12Async(
            int? periods = default,
            int? endedAfterUnix = default,
            string? cursor = default,
            int? pageSize = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Reseller Workspaces Billing Periods<br/>
        /// Closed billing periods for each workspace attributed to the caller's reseller: the tier's allowance and what was used against it, as of the close. With cursor-based pagination over workspaces
        /// </summary>
        /// <param name="periods">
        /// The latest N closed periods per workspace. Give this or `ended_after_unix`
        /// </param>
        /// <param name="endedAfterUnix">
        /// Closed periods that ended at or after this time, at most 366 days ago. Give this or `periods`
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
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.ReceptionResellerWorkspacesBillingPeriodsResponse>> List12AsResponseAsync(
            int? periods = default,
            int? endedAfterUnix = default,
            string? cursor = default,
            int? pageSize = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps List12Async as an IAsyncEnumerable&lt;global::ElevenLabs.ReceptionResellerWorkspaceBillingPeriods&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="periods">
        /// The latest N closed periods per workspace. Give this or `ended_after_unix`
        /// </param>
        /// <param name="endedAfterUnix">
        /// Closed periods that ended at or after this time, at most 366 days ago. Give this or `periods`
        /// </param>
        /// <param name="pageSize">
        /// Number of workspaces per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="cursor">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::ElevenLabs.ReceptionResellerWorkspaceBillingPeriods> List12AutoPagingAsync(
              int? periods = default,
            int? endedAfterUnix = default,
            int? pageSize = default,
            string? cursor = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}