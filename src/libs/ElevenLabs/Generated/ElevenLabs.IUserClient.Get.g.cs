#nullable enable

namespace ElevenLabs
{
    public partial interface IUserClient
    {
        /// <summary>
        /// Get User Info<br/>
        /// Gets information about the user
        /// </summary>
        /// <param name="includePicture">
        /// Whether to include `picture`, the photo from the user's sign-in provider.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.UserResponseModel> GetAsync(
            bool? includePicture = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get User Info<br/>
        /// Gets information about the user
        /// </summary>
        /// <param name="includePicture">
        /// Whether to include `picture`, the photo from the user's sign-in provider.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.UserResponseModel>> GetAsResponseAsync(
            bool? includePicture = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}