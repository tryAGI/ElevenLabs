#nullable enable

namespace ElevenLabs
{
    public partial interface ILipsyncClient
    {
        /// <summary>
        /// Delete Lipsync Job<br/>
        /// Delete a lipsync job and all of its media, including the lipsynced video. The job can no longer be fetched.
        /// </summary>
        /// <param name="lipsyncId">
        /// Identifier of the lipsync job to delete.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAsync(
            string lipsyncId,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Lipsync Job<br/>
        /// Delete a lipsync job and all of its media, including the lipsynced video. The job can no longer be fetched.
        /// </summary>
        /// <param name="lipsyncId">
        /// Identifier of the lipsync job to delete.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse> DeleteAsResponseAsync(
            string lipsyncId,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}