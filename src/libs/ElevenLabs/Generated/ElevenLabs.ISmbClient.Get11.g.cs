#nullable enable

namespace ElevenLabs
{
    public partial interface ISmbClient
    {
        /// <summary>
        /// Get Reseller Workspace Billing Periods<br/>
        /// Closed billing periods for one workspace
        /// </summary>
        /// <param name="workspaceId">
        /// ID of the customer workspace. Returned when you provision one; list them with `GET /v1/reception/reseller/workspaces`.
        /// </param>
        /// <param name="periods">
        /// The latest N closed periods per workspace. Give this or `ended_after_unix`
        /// </param>
        /// <param name="endedAfterUnix">
        /// Closed periods that ended at or after this time, at most 366 days ago. Give this or `periods`
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.ReceptionResellerWorkspaceBillingPeriods> Get11Async(
            string workspaceId,
            int? periods = default,
            int? endedAfterUnix = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Reseller Workspace Billing Periods<br/>
        /// Closed billing periods for one workspace
        /// </summary>
        /// <param name="workspaceId">
        /// ID of the customer workspace. Returned when you provision one; list them with `GET /v1/reception/reseller/workspaces`.
        /// </param>
        /// <param name="periods">
        /// The latest N closed periods per workspace. Give this or `ended_after_unix`
        /// </param>
        /// <param name="endedAfterUnix">
        /// Closed periods that ended at or after this time, at most 366 days ago. Give this or `periods`
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.ReceptionResellerWorkspaceBillingPeriods>> Get11AsResponseAsync(
            string workspaceId,
            int? periods = default,
            int? endedAfterUnix = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}