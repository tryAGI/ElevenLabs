#nullable enable

namespace ElevenLabs
{
    public partial interface IAgentsPlatformClient
    {
        /// <summary>
        /// Calculate Scoped Expected Llm Usage<br/>
        /// Calculates expected number of LLM tokens needed for the specified agent, withholding fields the caller lacks permission to view.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.PermittedLLMUsageCalculatorResponseModel> Calculate2Async(
            string agentId,

            global::ElevenLabs.LLMUsageCalculatorRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Calculate Scoped Expected Llm Usage<br/>
        /// Calculates expected number of LLM tokens needed for the specified agent, withholding fields the caller lacks permission to view.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.PermittedLLMUsageCalculatorResponseModel>> Calculate2AsResponseAsync(
            string agentId,

            global::ElevenLabs.LLMUsageCalculatorRequestModel request,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Calculate Scoped Expected Llm Usage<br/>
        /// Calculates expected number of LLM tokens needed for the specified agent, withholding fields the caller lacks permission to view.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="promptLength">
        /// Length of the prompt in characters.
        /// </param>
        /// <param name="numberOfPages">
        /// Pages of content in pdf documents OR urls in agent's Knowledge Base.
        /// </param>
        /// <param name="ragEnabled">
        /// Whether RAG is enabled.
        /// </param>
        /// <param name="serviceTier">
        /// Service tier to price against. Only affects models that offer the tier; others fall back to their standard price.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.PermittedLLMUsageCalculatorResponseModel> Calculate2Async(
            string agentId,
            int? promptLength = default,
            int? numberOfPages = default,
            bool? ragEnabled = default,
            global::ElevenLabs.LLMServiceTier? serviceTier = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}