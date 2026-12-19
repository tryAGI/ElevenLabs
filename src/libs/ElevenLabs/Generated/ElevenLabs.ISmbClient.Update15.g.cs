#nullable enable

namespace ElevenLabs
{
    public partial interface ISmbClient
    {
        /// <summary>
        /// Update Reseller Welcome Email<br/>
        /// Replace the welcome email sent to businesses you create, for `language` (the current email language when left out). Each language keeps its own text.
        /// </summary>
        /// <param name="language"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.ResellerWelcomeEmailResponse> Update15Async(

            global::ElevenLabs.ResellerWelcomeCopyRequest request,
            global::ElevenLabs.SmbUpdateResellerWelcomeEmailLanguage? language = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Reseller Welcome Email<br/>
        /// Replace the welcome email sent to businesses you create, for `language` (the current email language when left out). Each language keeps its own text.
        /// </summary>
        /// <param name="language"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.ResellerWelcomeEmailResponse>> Update15AsResponseAsync(

            global::ElevenLabs.ResellerWelcomeCopyRequest request,
            global::ElevenLabs.SmbUpdateResellerWelcomeEmailLanguage? language = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Reseller Welcome Email<br/>
        /// Replace the welcome email sent to businesses you create, for `language` (the current email language when left out). Each language keeps its own text.
        /// </summary>
        /// <param name="language"></param>
        /// <param name="detailsTable"></param>
        /// <param name="subject"></param>
        /// <param name="heading"></param>
        /// <param name="greeting"></param>
        /// <param name="intro"></param>
        /// <param name="body"></param>
        /// <param name="ctaLabel"></param>
        /// <param name="closing"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.ResellerWelcomeEmailResponse> Update15Async(
            global::ElevenLabs.SmbUpdateResellerWelcomeEmailLanguage? language = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.BookingDetailRow>? detailsTable = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.SubjectItem2>? subject = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.HeadingItem2>? heading = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GreetingItem2>? greeting = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.IntroItem2>? intro = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.BodyItem2>? body = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.CtaLabelItem2>? ctaLabel = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.ClosingItem2>? closing = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}