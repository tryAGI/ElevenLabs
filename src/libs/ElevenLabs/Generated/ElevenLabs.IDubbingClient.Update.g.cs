#nullable enable

namespace ElevenLabs
{
    public partial interface IDubbingClient
    {
        /// <summary>
        /// Update Dubbing Language Target<br/>
        /// Enterprise only. Change which voices a language dubs its speakers with. A language not yet dubbed uses them for its first dub. On a dubbed language, the segments of every speaker whose voice changed are marked for a fresh take, so the language turns `stale` and the next regenerate re-dubs them, charged like an edit.
        /// </summary>
        /// <param name="projectId">
        /// Identifier of the parent dubbing project.
        /// </param>
        /// <param name="languageId">
        /// Identifier of the language target to update.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.DubbingLanguageUpdateResponse> UpdateAsync(
            string projectId,
            string languageId,

            global::ElevenLabs.BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Dubbing Language Target<br/>
        /// Enterprise only. Change which voices a language dubs its speakers with. A language not yet dubbed uses them for its first dub. On a dubbed language, the segments of every speaker whose voice changed are marked for a fresh take, so the language turns `stale` and the next regenerate re-dubs them, charged like an edit.
        /// </summary>
        /// <param name="projectId">
        /// Identifier of the parent dubbing project.
        /// </param>
        /// <param name="languageId">
        /// Identifier of the language target to update.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.DubbingLanguageUpdateResponse>> UpdateAsResponseAsync(
            string projectId,
            string languageId,

            global::ElevenLabs.BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Dubbing Language Target<br/>
        /// Enterprise only. Change which voices a language dubs its speakers with. A language not yet dubbed uses them for its first dub. On a dubbed language, the segments of every speaker whose voice changed are marked for a fresh take, so the language turns `stale` and the next regenerate re-dubs them, charged like an edit.
        /// </summary>
        /// <param name="projectId">
        /// Identifier of the parent dubbing project.
        /// </param>
        /// <param name="languageId">
        /// Identifier of the language target to update.
        /// </param>
        /// <param name="voiceSettings"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.DubbingLanguageUpdateResponse> UpdateAsync(
            string projectId,
            string languageId,
            global::ElevenLabs.SpeakerVoicesUpdate voiceSettings,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}