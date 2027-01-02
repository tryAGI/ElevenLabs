#nullable enable

namespace ElevenLabs
{
    public partial interface ISmbClient
    {
        /// <summary>
        /// List Receptionist Conversations<br/>
        /// Page through one receptionist's conversations, newest first.
        /// </summary>
        /// <param name="agentId">
        /// ID of the receptionist. List them with `GET /v1/reception/customer-facing-agents`.
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from previous response
        /// </param>
        /// <param name="pageSize">
        /// Number of conversations per page<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="callStartAfterUnix">
        /// Only conversations that started after this Unix time
        /// </param>
        /// <param name="callStartBeforeUnix">
        /// Only conversations that started before this Unix time
        /// </param>
        /// <param name="xiWorkspaceId">
        /// The customer workspace a reseller's API key acts on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.ReceptionConversationsPage> List19Async(
            string agentId,
            string xiWorkspaceId,
            string? cursor = default,
            int? pageSize = default,
            int? callStartAfterUnix = default,
            int? callStartBeforeUnix = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Receptionist Conversations<br/>
        /// Page through one receptionist's conversations, newest first.
        /// </summary>
        /// <param name="agentId">
        /// ID of the receptionist. List them with `GET /v1/reception/customer-facing-agents`.
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from previous response
        /// </param>
        /// <param name="pageSize">
        /// Number of conversations per page<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="callStartAfterUnix">
        /// Only conversations that started after this Unix time
        /// </param>
        /// <param name="callStartBeforeUnix">
        /// Only conversations that started before this Unix time
        /// </param>
        /// <param name="xiWorkspaceId">
        /// The customer workspace a reseller's API key acts on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.ReceptionConversationsPage>> List19AsResponseAsync(
            string agentId,
            string xiWorkspaceId,
            string? cursor = default,
            int? pageSize = default,
            int? callStartAfterUnix = default,
            int? callStartBeforeUnix = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps List19Async as an IAsyncEnumerable&lt;global::ElevenLabs.ReceptionConversation&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="agentId">
        /// ID of the receptionist. List them with `GET /v1/reception/customer-facing-agents`.
        /// </param>
        /// <param name="pageSize">
        /// Number of conversations per page<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="callStartAfterUnix">
        /// Only conversations that started after this Unix time
        /// </param>
        /// <param name="callStartBeforeUnix">
        /// Only conversations that started before this Unix time
        /// </param>
        /// <param name="xiWorkspaceId">
        /// The customer workspace a reseller's API key acts on.
        /// </param>
        /// <param name="cursor">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::ElevenLabs.ReceptionConversation> List19AutoPagingAsync(
            string agentId,
            string xiWorkspaceId,             int? pageSize = default,
            int? callStartAfterUnix = default,
            int? callStartBeforeUnix = default,
            string? cursor = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}