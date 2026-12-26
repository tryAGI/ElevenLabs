#nullable enable

namespace ElevenLabs
{
    public partial interface ICustomerSupportClient
    {
        /// <summary>
        /// List Ticket Custom Field Definitions<br/>
        /// List ticket custom field definitions for the workspace, newest first. Requires support read permission.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="ids">
        /// Only return ticket custom fields with these IDs.
        /// </param>
        /// <param name="cursor">
        /// Used for fetching next page. Cursor is returned in the response.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "ELEVENLABS_ALPHA_001")]
#endif
        global::System.Threading.Tasks.Task<global::ElevenLabs.PaginatedResultTicketCustomFieldDefinitionResponse> ListAsync(
            int? pageSize = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? cursor = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Ticket Custom Field Definitions<br/>
        /// List ticket custom field definitions for the workspace, newest first. Requires support read permission.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="ids">
        /// Only return ticket custom fields with these IDs.
        /// </param>
        /// <param name="cursor">
        /// Used for fetching next page. Cursor is returned in the response.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "ELEVENLABS_ALPHA_001")]
#endif
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.PaginatedResultTicketCustomFieldDefinitionResponse>> ListAsResponseAsync(
            int? pageSize = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? cursor = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps ListAsync as an IAsyncEnumerable&lt;global::ElevenLabs.TicketCustomFieldDefinitionResponse&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="ids">
        /// Only return ticket custom fields with these IDs.
        /// </param>
        /// <param name="cursor">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::ElevenLabs.TicketCustomFieldDefinitionResponse> ListAutoPagingAsync(
              int? pageSize = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? cursor = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}