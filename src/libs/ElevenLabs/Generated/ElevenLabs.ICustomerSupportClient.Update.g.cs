#nullable enable

namespace ElevenLabs
{
    public partial interface ICustomerSupportClient
    {
        /// <summary>
        /// Update Ticket Custom Field Definition<br/>
        /// Update a ticket custom field definition using optimistic concurrency on `revision`. Option edits merge by ID and preserve omitted options. Requires workspace admin access and support write permission.
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "ELEVENLABS_ALPHA_001")]
#endif
        global::System.Threading.Tasks.Task<global::ElevenLabs.TicketCustomFieldDefinitionResponse> UpdateAsync(
            string fieldId,

            global::ElevenLabs.UpdateTicketCustomFieldRequest request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Ticket Custom Field Definition<br/>
        /// Update a ticket custom field definition using optimistic concurrency on `revision`. Option edits merge by ID and preserve omitted options. Requires workspace admin access and support write permission.
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "ELEVENLABS_ALPHA_001")]
#endif
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.TicketCustomFieldDefinitionResponse>> UpdateAsResponseAsync(
            string fieldId,

            global::ElevenLabs.UpdateTicketCustomFieldRequest request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Ticket Custom Field Definition<br/>
        /// Update a ticket custom field definition using optimistic concurrency on `revision`. Option edits merge by ID and preserve omitted options. Requires workspace admin access and support write permission.
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="revision"></param>
        /// <param name="archived"></param>
        /// <param name="label"></param>
        /// <param name="options"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "ELEVENLABS_ALPHA_001")]
#endif
        global::System.Threading.Tasks.Task<global::ElevenLabs.TicketCustomFieldDefinitionResponse> UpdateAsync(
            string fieldId,
            int revision,
            bool? archived = default,
            string? label = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.TicketCustomFieldOptionEdit>? options = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}