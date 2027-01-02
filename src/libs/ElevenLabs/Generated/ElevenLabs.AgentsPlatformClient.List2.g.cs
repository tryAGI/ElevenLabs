
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace ElevenLabs
{
    public partial class AgentsPlatformClient
    {


        private static readonly global::ElevenLabs.EndPointSecurityRequirement s_List2SecurityRequirement0 =
            new global::ElevenLabs.EndPointSecurityRequirement
            {
                Authorizations = new global::ElevenLabs.EndPointAuthorizationRequirement[]
                {                    new global::ElevenLabs.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApikeyXiApiKey",
                        Location = "Header",
                        Name = "xi-api-key",
                        FriendlyName = "ApiKeyInHeader",
                    },
                },
            };
        private static readonly global::ElevenLabs.EndPointSecurityRequirement[] s_List2SecurityRequirements =
            new global::ElevenLabs.EndPointSecurityRequirement[]
            {                s_List2SecurityRequirement0,
            };
        partial void PrepareList2Arguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string? cursor,
            ref string? agentId,
            global::System.Collections.Generic.IList<string>? visitedAgentIds,
            global::System.Collections.Generic.IList<string>? visitedAgentBranchIds,
            global::System.Collections.Generic.IList<string>? triggeredProcedureIds,
            ref global::ElevenLabs.EvaluationResultFilter? callSuccessful,
            int? callStartBeforeUnix,
            int? callStartAfterUnix,
            int? callDurationMinSecs,
            int? callDurationMaxSecs,
            int? ratingMax,
            int? ratingMin,
            bool? hasFeedbackComment,
            ref string? userId,
            global::System.Collections.Generic.IList<string>? evaluationParams,
            global::System.Collections.Generic.IList<string>? dataCollectionParams,
            global::System.Collections.Generic.IList<string>? dynamicVariableParams,
            ref string? dataCollectionFilter,
            ref string? dynamicVariableFilter,
            global::System.Collections.Generic.IList<string>? dataCollectionIds,
            global::System.Collections.Generic.IList<string>? evaluationCriteriaIds,
            global::System.Collections.Generic.IList<string>? toolNames,
            global::System.Collections.Generic.IList<string>? toolNamesSuccessful,
            global::System.Collections.Generic.IList<string>? toolNamesErrored,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::System.Collections.Generic.IList<string>? toolIdsSuccessful,
            global::System.Collections.Generic.IList<string>? toolIdsErrored,
            ref bool? includeInvalidToolCalls,
            global::System.Collections.Generic.IList<string>? mainLanguages,
            global::System.Collections.Generic.IList<string>? phoneNumberIds,
            global::System.Collections.Generic.IList<string>? whatsappPhoneNumberIds,
            ref int? pageSize,
            ref global::ElevenLabs.GetConversationHistoriesRouteSummaryMode? summaryMode,
            ref string? search,
            ref global::ElevenLabs.ConversationInitiationSource? conversationInitiationSource,
            bool? textOnly,
            ref global::ElevenLabs.ConversationProduct? conversationProductType,
            ref string? branchId,
            ref string? versionId,
            ref string? parentConversationId,
            global::System.Collections.Generic.IList<string>? topicIds,
            global::System.Collections.Generic.IList<global::ElevenLabs.GetConversationHistoriesRouteExcludeStatusesVariant1Item>? excludeStatuses,
            global::System.Collections.Generic.IList<string>? tagIds,
            ref string? workflowNodeEnteredId,
            global::System.Collections.Generic.IList<string>? terminationReasons,
            global::System.Collections.Generic.IList<global::ElevenLabs.GuardrailType>? guardrailTypes,
            global::System.Collections.Generic.IList<string>? customGuardrailNames,
            ref global::ElevenLabs.SortDirection? sortDirection);
        partial void PrepareList2Request(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string? cursor,
            string? agentId,
            global::System.Collections.Generic.IList<string>? visitedAgentIds,
            global::System.Collections.Generic.IList<string>? visitedAgentBranchIds,
            global::System.Collections.Generic.IList<string>? triggeredProcedureIds,
            global::ElevenLabs.EvaluationResultFilter? callSuccessful,
            int? callStartBeforeUnix,
            int? callStartAfterUnix,
            int? callDurationMinSecs,
            int? callDurationMaxSecs,
            int? ratingMax,
            int? ratingMin,
            bool? hasFeedbackComment,
            string? userId,
            global::System.Collections.Generic.IList<string>? evaluationParams,
            global::System.Collections.Generic.IList<string>? dataCollectionParams,
            global::System.Collections.Generic.IList<string>? dynamicVariableParams,
            string? dataCollectionFilter,
            string? dynamicVariableFilter,
            global::System.Collections.Generic.IList<string>? dataCollectionIds,
            global::System.Collections.Generic.IList<string>? evaluationCriteriaIds,
            global::System.Collections.Generic.IList<string>? toolNames,
            global::System.Collections.Generic.IList<string>? toolNamesSuccessful,
            global::System.Collections.Generic.IList<string>? toolNamesErrored,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::System.Collections.Generic.IList<string>? toolIdsSuccessful,
            global::System.Collections.Generic.IList<string>? toolIdsErrored,
            bool? includeInvalidToolCalls,
            global::System.Collections.Generic.IList<string>? mainLanguages,
            global::System.Collections.Generic.IList<string>? phoneNumberIds,
            global::System.Collections.Generic.IList<string>? whatsappPhoneNumberIds,
            int? pageSize,
            global::ElevenLabs.GetConversationHistoriesRouteSummaryMode? summaryMode,
            string? search,
            global::ElevenLabs.ConversationInitiationSource? conversationInitiationSource,
            bool? textOnly,
            global::ElevenLabs.ConversationProduct? conversationProductType,
            string? branchId,
            string? versionId,
            string? parentConversationId,
            global::System.Collections.Generic.IList<string>? topicIds,
            global::System.Collections.Generic.IList<global::ElevenLabs.GetConversationHistoriesRouteExcludeStatusesVariant1Item>? excludeStatuses,
            global::System.Collections.Generic.IList<string>? tagIds,
            string? workflowNodeEnteredId,
            global::System.Collections.Generic.IList<string>? terminationReasons,
            global::System.Collections.Generic.IList<global::ElevenLabs.GuardrailType>? guardrailTypes,
            global::System.Collections.Generic.IList<string>? customGuardrailNames,
            global::ElevenLabs.SortDirection? sortDirection);
        partial void ProcessList2Response(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessList2ResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Get Conversations<br/>
        /// Get all conversations of agents that user owns. With option to restrict to a specific agent.
        /// </summary>
        /// <param name="cursor">
        /// Used for fetching next page. Cursor is returned in the response.
        /// </param>
        /// <param name="agentId">
        /// Agent id (agent_…) or speech engine external id (seng_), resolved to the same underlying resource.
        /// </param>
        /// <param name="visitedAgentIds">
        /// Filter conversations where any of these agents participated. Can not exceed 50 values.
        /// </param>
        /// <param name="visitedAgentBranchIds">
        /// Filter conversations where any of these agent branches participated. Can not exceed 50 values.
        /// </param>
        /// <param name="triggeredProcedureIds">
        /// Filter conversations where any of these procedures were triggered. Can not exceed 50 values.
        /// </param>
        /// <param name="callSuccessful">
        /// The result of the success evaluation
        /// </param>
        /// <param name="callStartBeforeUnix">
        /// Unix timestamp (in seconds) to filter conversations up to this start date.
        /// </param>
        /// <param name="callStartAfterUnix">
        /// Unix timestamp (in seconds) to filter conversations after to this start date.
        /// </param>
        /// <param name="callDurationMinSecs">
        /// Minimum call duration in seconds.
        /// </param>
        /// <param name="callDurationMaxSecs">
        /// Maximum call duration in seconds.
        /// </param>
        /// <param name="ratingMax">
        /// Maximum overall rating (1-5).
        /// </param>
        /// <param name="ratingMin">
        /// Minimum overall rating (1-5).
        /// </param>
        /// <param name="hasFeedbackComment">
        /// Filter conversations with user feedback comments.
        /// </param>
        /// <param name="userId">
        /// Filter conversations by the user ID who initiated them.
        /// </param>
        /// <param name="evaluationParams">
        /// Evaluation filters. Repeat param. Format: criteria_id:result where result is one of success|failure|unknown. Example: eval=value_framing:success
        /// </param>
        /// <param name="dataCollectionParams">
        /// Data collection filters. Repeat param. Format: id:op:value where op is one of eq|neq|gt|gte|lt|lte|in. For in, pipe-delimit values. An empty value matches conversations where the field was not collected (id:eq:), and neq with an empty value matches where it was (id:neq:). eq is exact equality. gt|gte|lt|lte require a numeric value.
        /// </param>
        /// <param name="dynamicVariableParams">
        /// Dynamic variable filters. Repeat param. Format: name:op:value where op is one of eq|neq|gt|gte|lt|lte|in. For in, pipe-delimit values. An empty value matches conversations where the variable was not set (name:eq:), and neq with an empty value matches where it was (name:neq:). eq is exact equality. gt|gte|lt|lte require a numeric value. Names containing ':' cannot be expressed.
        /// </param>
        /// <param name="dataCollectionFilter">
        /// A single data collection filter, for callers that can only send one scalar value per query param. Same format as data_collection_params (id:op:value); combined with it when both are given.
        /// </param>
        /// <param name="dynamicVariableFilter">
        /// A single dynamic variable filter, for callers that can only send one scalar value per query param. Same format as dynamic_variable_params (name:op:value); combined with it when both are given.
        /// </param>
        /// <param name="dataCollectionIds">
        /// Data collection field IDs to include in each conversation summary. Repeat param. When omitted, data_collection_results is not returned.
        /// </param>
        /// <param name="evaluationCriteriaIds">
        /// Evaluation criteria IDs to include in each conversation summary. Repeat param. When omitted, evaluation_criteria_results is not returned.
        /// </param>
        /// <param name="toolNames">
        /// Filter conversations by tool names used during the call.
        /// </param>
        /// <param name="toolNamesSuccessful">
        /// Filter conversations by tool names that had successful calls.
        /// </param>
        /// <param name="toolNamesErrored">
        /// Filter conversations by tool names that had errored calls.
        /// </param>
        /// <param name="toolIds">
        /// Filter conversations by IDs of tools used during the call. Use '__system_&lt;tool_name&gt;' for system tools. Unlike tool_names, distinguishes between tools that share a name.
        /// </param>
        /// <param name="toolIdsSuccessful">
        /// Filter conversations by IDs of tools that had successful calls.
        /// </param>
        /// <param name="toolIdsErrored">
        /// Filter conversations by IDs of tools that had errored calls.
        /// </param>
        /// <param name="includeInvalidToolCalls">
        /// Also match tool calls that never ran.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="mainLanguages">
        /// Filter conversations by detected main language (language code).
        /// </param>
        /// <param name="phoneNumberIds">
        /// Filter conversations by agent phone number IDs.
        /// </param>
        /// <param name="whatsappPhoneNumberIds">
        /// Filter conversations by agent WhatsApp number IDs.
        /// </param>
        /// <param name="pageSize">
        /// How many conversations to return at maximum. Can not exceed 100, defaults to 30.<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="summaryMode">
        /// Whether to include transcript summaries in the response.<br/>
        /// Default Value: exclude
        /// </param>
        /// <param name="search">
        /// Full-text or fuzzy search over transcript messages
        /// </param>
        /// <param name="conversationInitiationSource"></param>
        /// <param name="textOnly"></param>
        /// <param name="conversationProductType">
        /// Restrict results to a single conversation product surface.
        /// </param>
        /// <param name="branchId">
        /// Filter conversations by branch ID.
        /// </param>
        /// <param name="versionId">
        /// Filter conversations by version ID.
        /// </param>
        /// <param name="parentConversationId">
        /// Filter conversations by parent conversation ID for subagent conversations.
        /// </param>
        /// <param name="topicIds">
        /// Filter conversations by topic IDs assigned during topic discovery.
        /// </param>
        /// <param name="excludeStatuses">
        /// Exclude conversations with the given statuses. Useful for hiding in-progress / processing conversations from list views.
        /// </param>
        /// <param name="tagIds">
        /// Filter conversations by conversation tag IDs assigned via the conversation-tags endpoints.
        /// </param>
        /// <param name="workflowNodeEnteredId">
        /// Filter conversations to only those that entered the given node.
        /// </param>
        /// <param name="terminationReasons">
        /// Filter conversations by their stored termination_reason (metadata.termination_reason). Repeat param to match any of several.
        /// </param>
        /// <param name="guardrailTypes">
        /// Filter to conversations where a guardrail of any of these types triggered (metadata.triggered_guardrails.guardrail_type). Repeat param to match any of several.
        /// </param>
        /// <param name="customGuardrailNames">
        /// Filter to conversations where a custom guardrail with any of these names triggered (metadata.triggered_guardrails.guardrail_name). Only custom guardrails carry a name. Repeat param to match any of several.
        /// </param>
        /// <param name="sortDirection">
        /// The direction to sort conversations by call start time. Defaults to descending (newest first).<br/>
        /// Default Value: desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::ElevenLabs.GetConversationsPageResponseModel> List2Async(
            string? cursor = default,
            string? agentId = default,
            global::System.Collections.Generic.IList<string>? visitedAgentIds = default,
            global::System.Collections.Generic.IList<string>? visitedAgentBranchIds = default,
            global::System.Collections.Generic.IList<string>? triggeredProcedureIds = default,
            global::ElevenLabs.EvaluationResultFilter? callSuccessful = default,
            int? callStartBeforeUnix = default,
            int? callStartAfterUnix = default,
            int? callDurationMinSecs = default,
            int? callDurationMaxSecs = default,
            int? ratingMax = default,
            int? ratingMin = default,
            bool? hasFeedbackComment = default,
            string? userId = default,
            global::System.Collections.Generic.IList<string>? evaluationParams = default,
            global::System.Collections.Generic.IList<string>? dataCollectionParams = default,
            global::System.Collections.Generic.IList<string>? dynamicVariableParams = default,
            string? dataCollectionFilter = default,
            string? dynamicVariableFilter = default,
            global::System.Collections.Generic.IList<string>? dataCollectionIds = default,
            global::System.Collections.Generic.IList<string>? evaluationCriteriaIds = default,
            global::System.Collections.Generic.IList<string>? toolNames = default,
            global::System.Collections.Generic.IList<string>? toolNamesSuccessful = default,
            global::System.Collections.Generic.IList<string>? toolNamesErrored = default,
            global::System.Collections.Generic.IList<string>? toolIds = default,
            global::System.Collections.Generic.IList<string>? toolIdsSuccessful = default,
            global::System.Collections.Generic.IList<string>? toolIdsErrored = default,
            bool? includeInvalidToolCalls = default,
            global::System.Collections.Generic.IList<string>? mainLanguages = default,
            global::System.Collections.Generic.IList<string>? phoneNumberIds = default,
            global::System.Collections.Generic.IList<string>? whatsappPhoneNumberIds = default,
            int? pageSize = default,
            global::ElevenLabs.GetConversationHistoriesRouteSummaryMode? summaryMode = default,
            string? search = default,
            global::ElevenLabs.ConversationInitiationSource? conversationInitiationSource = default,
            bool? textOnly = default,
            global::ElevenLabs.ConversationProduct? conversationProductType = default,
            string? branchId = default,
            string? versionId = default,
            string? parentConversationId = default,
            global::System.Collections.Generic.IList<string>? topicIds = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GetConversationHistoriesRouteExcludeStatusesVariant1Item>? excludeStatuses = default,
            global::System.Collections.Generic.IList<string>? tagIds = default,
            string? workflowNodeEnteredId = default,
            global::System.Collections.Generic.IList<string>? terminationReasons = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GuardrailType>? guardrailTypes = default,
            global::System.Collections.Generic.IList<string>? customGuardrailNames = default,
            global::ElevenLabs.SortDirection? sortDirection = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await List2AsResponseAsync(
                cursor: cursor,
                agentId: agentId,
                visitedAgentIds: visitedAgentIds,
                visitedAgentBranchIds: visitedAgentBranchIds,
                triggeredProcedureIds: triggeredProcedureIds,
                callSuccessful: callSuccessful,
                callStartBeforeUnix: callStartBeforeUnix,
                callStartAfterUnix: callStartAfterUnix,
                callDurationMinSecs: callDurationMinSecs,
                callDurationMaxSecs: callDurationMaxSecs,
                ratingMax: ratingMax,
                ratingMin: ratingMin,
                hasFeedbackComment: hasFeedbackComment,
                userId: userId,
                evaluationParams: evaluationParams,
                dataCollectionParams: dataCollectionParams,
                dynamicVariableParams: dynamicVariableParams,
                dataCollectionFilter: dataCollectionFilter,
                dynamicVariableFilter: dynamicVariableFilter,
                dataCollectionIds: dataCollectionIds,
                evaluationCriteriaIds: evaluationCriteriaIds,
                toolNames: toolNames,
                toolNamesSuccessful: toolNamesSuccessful,
                toolNamesErrored: toolNamesErrored,
                toolIds: toolIds,
                toolIdsSuccessful: toolIdsSuccessful,
                toolIdsErrored: toolIdsErrored,
                includeInvalidToolCalls: includeInvalidToolCalls,
                mainLanguages: mainLanguages,
                phoneNumberIds: phoneNumberIds,
                whatsappPhoneNumberIds: whatsappPhoneNumberIds,
                pageSize: pageSize,
                summaryMode: summaryMode,
                search: search,
                conversationInitiationSource: conversationInitiationSource,
                textOnly: textOnly,
                conversationProductType: conversationProductType,
                branchId: branchId,
                versionId: versionId,
                parentConversationId: parentConversationId,
                topicIds: topicIds,
                excludeStatuses: excludeStatuses,
                tagIds: tagIds,
                workflowNodeEnteredId: workflowNodeEnteredId,
                terminationReasons: terminationReasons,
                guardrailTypes: guardrailTypes,
                customGuardrailNames: customGuardrailNames,
                sortDirection: sortDirection,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Get Conversations<br/>
        /// Get all conversations of agents that user owns. With option to restrict to a specific agent.
        /// </summary>
        /// <param name="cursor">
        /// Used for fetching next page. Cursor is returned in the response.
        /// </param>
        /// <param name="agentId">
        /// Agent id (agent_…) or speech engine external id (seng_), resolved to the same underlying resource.
        /// </param>
        /// <param name="visitedAgentIds">
        /// Filter conversations where any of these agents participated. Can not exceed 50 values.
        /// </param>
        /// <param name="visitedAgentBranchIds">
        /// Filter conversations where any of these agent branches participated. Can not exceed 50 values.
        /// </param>
        /// <param name="triggeredProcedureIds">
        /// Filter conversations where any of these procedures were triggered. Can not exceed 50 values.
        /// </param>
        /// <param name="callSuccessful">
        /// The result of the success evaluation
        /// </param>
        /// <param name="callStartBeforeUnix">
        /// Unix timestamp (in seconds) to filter conversations up to this start date.
        /// </param>
        /// <param name="callStartAfterUnix">
        /// Unix timestamp (in seconds) to filter conversations after to this start date.
        /// </param>
        /// <param name="callDurationMinSecs">
        /// Minimum call duration in seconds.
        /// </param>
        /// <param name="callDurationMaxSecs">
        /// Maximum call duration in seconds.
        /// </param>
        /// <param name="ratingMax">
        /// Maximum overall rating (1-5).
        /// </param>
        /// <param name="ratingMin">
        /// Minimum overall rating (1-5).
        /// </param>
        /// <param name="hasFeedbackComment">
        /// Filter conversations with user feedback comments.
        /// </param>
        /// <param name="userId">
        /// Filter conversations by the user ID who initiated them.
        /// </param>
        /// <param name="evaluationParams">
        /// Evaluation filters. Repeat param. Format: criteria_id:result where result is one of success|failure|unknown. Example: eval=value_framing:success
        /// </param>
        /// <param name="dataCollectionParams">
        /// Data collection filters. Repeat param. Format: id:op:value where op is one of eq|neq|gt|gte|lt|lte|in. For in, pipe-delimit values. An empty value matches conversations where the field was not collected (id:eq:), and neq with an empty value matches where it was (id:neq:). eq is exact equality. gt|gte|lt|lte require a numeric value.
        /// </param>
        /// <param name="dynamicVariableParams">
        /// Dynamic variable filters. Repeat param. Format: name:op:value where op is one of eq|neq|gt|gte|lt|lte|in. For in, pipe-delimit values. An empty value matches conversations where the variable was not set (name:eq:), and neq with an empty value matches where it was (name:neq:). eq is exact equality. gt|gte|lt|lte require a numeric value. Names containing ':' cannot be expressed.
        /// </param>
        /// <param name="dataCollectionFilter">
        /// A single data collection filter, for callers that can only send one scalar value per query param. Same format as data_collection_params (id:op:value); combined with it when both are given.
        /// </param>
        /// <param name="dynamicVariableFilter">
        /// A single dynamic variable filter, for callers that can only send one scalar value per query param. Same format as dynamic_variable_params (name:op:value); combined with it when both are given.
        /// </param>
        /// <param name="dataCollectionIds">
        /// Data collection field IDs to include in each conversation summary. Repeat param. When omitted, data_collection_results is not returned.
        /// </param>
        /// <param name="evaluationCriteriaIds">
        /// Evaluation criteria IDs to include in each conversation summary. Repeat param. When omitted, evaluation_criteria_results is not returned.
        /// </param>
        /// <param name="toolNames">
        /// Filter conversations by tool names used during the call.
        /// </param>
        /// <param name="toolNamesSuccessful">
        /// Filter conversations by tool names that had successful calls.
        /// </param>
        /// <param name="toolNamesErrored">
        /// Filter conversations by tool names that had errored calls.
        /// </param>
        /// <param name="toolIds">
        /// Filter conversations by IDs of tools used during the call. Use '__system_&lt;tool_name&gt;' for system tools. Unlike tool_names, distinguishes between tools that share a name.
        /// </param>
        /// <param name="toolIdsSuccessful">
        /// Filter conversations by IDs of tools that had successful calls.
        /// </param>
        /// <param name="toolIdsErrored">
        /// Filter conversations by IDs of tools that had errored calls.
        /// </param>
        /// <param name="includeInvalidToolCalls">
        /// Also match tool calls that never ran.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="mainLanguages">
        /// Filter conversations by detected main language (language code).
        /// </param>
        /// <param name="phoneNumberIds">
        /// Filter conversations by agent phone number IDs.
        /// </param>
        /// <param name="whatsappPhoneNumberIds">
        /// Filter conversations by agent WhatsApp number IDs.
        /// </param>
        /// <param name="pageSize">
        /// How many conversations to return at maximum. Can not exceed 100, defaults to 30.<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="summaryMode">
        /// Whether to include transcript summaries in the response.<br/>
        /// Default Value: exclude
        /// </param>
        /// <param name="search">
        /// Full-text or fuzzy search over transcript messages
        /// </param>
        /// <param name="conversationInitiationSource"></param>
        /// <param name="textOnly"></param>
        /// <param name="conversationProductType">
        /// Restrict results to a single conversation product surface.
        /// </param>
        /// <param name="branchId">
        /// Filter conversations by branch ID.
        /// </param>
        /// <param name="versionId">
        /// Filter conversations by version ID.
        /// </param>
        /// <param name="parentConversationId">
        /// Filter conversations by parent conversation ID for subagent conversations.
        /// </param>
        /// <param name="topicIds">
        /// Filter conversations by topic IDs assigned during topic discovery.
        /// </param>
        /// <param name="excludeStatuses">
        /// Exclude conversations with the given statuses. Useful for hiding in-progress / processing conversations from list views.
        /// </param>
        /// <param name="tagIds">
        /// Filter conversations by conversation tag IDs assigned via the conversation-tags endpoints.
        /// </param>
        /// <param name="workflowNodeEnteredId">
        /// Filter conversations to only those that entered the given node.
        /// </param>
        /// <param name="terminationReasons">
        /// Filter conversations by their stored termination_reason (metadata.termination_reason). Repeat param to match any of several.
        /// </param>
        /// <param name="guardrailTypes">
        /// Filter to conversations where a guardrail of any of these types triggered (metadata.triggered_guardrails.guardrail_type). Repeat param to match any of several.
        /// </param>
        /// <param name="customGuardrailNames">
        /// Filter to conversations where a custom guardrail with any of these names triggered (metadata.triggered_guardrails.guardrail_name). Only custom guardrails carry a name. Repeat param to match any of several.
        /// </param>
        /// <param name="sortDirection">
        /// The direction to sort conversations by call start time. Defaults to descending (newest first).<br/>
        /// Default Value: desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.GetConversationsPageResponseModel>> List2AsResponseAsync(
            string? cursor = default,
            string? agentId = default,
            global::System.Collections.Generic.IList<string>? visitedAgentIds = default,
            global::System.Collections.Generic.IList<string>? visitedAgentBranchIds = default,
            global::System.Collections.Generic.IList<string>? triggeredProcedureIds = default,
            global::ElevenLabs.EvaluationResultFilter? callSuccessful = default,
            int? callStartBeforeUnix = default,
            int? callStartAfterUnix = default,
            int? callDurationMinSecs = default,
            int? callDurationMaxSecs = default,
            int? ratingMax = default,
            int? ratingMin = default,
            bool? hasFeedbackComment = default,
            string? userId = default,
            global::System.Collections.Generic.IList<string>? evaluationParams = default,
            global::System.Collections.Generic.IList<string>? dataCollectionParams = default,
            global::System.Collections.Generic.IList<string>? dynamicVariableParams = default,
            string? dataCollectionFilter = default,
            string? dynamicVariableFilter = default,
            global::System.Collections.Generic.IList<string>? dataCollectionIds = default,
            global::System.Collections.Generic.IList<string>? evaluationCriteriaIds = default,
            global::System.Collections.Generic.IList<string>? toolNames = default,
            global::System.Collections.Generic.IList<string>? toolNamesSuccessful = default,
            global::System.Collections.Generic.IList<string>? toolNamesErrored = default,
            global::System.Collections.Generic.IList<string>? toolIds = default,
            global::System.Collections.Generic.IList<string>? toolIdsSuccessful = default,
            global::System.Collections.Generic.IList<string>? toolIdsErrored = default,
            bool? includeInvalidToolCalls = default,
            global::System.Collections.Generic.IList<string>? mainLanguages = default,
            global::System.Collections.Generic.IList<string>? phoneNumberIds = default,
            global::System.Collections.Generic.IList<string>? whatsappPhoneNumberIds = default,
            int? pageSize = default,
            global::ElevenLabs.GetConversationHistoriesRouteSummaryMode? summaryMode = default,
            string? search = default,
            global::ElevenLabs.ConversationInitiationSource? conversationInitiationSource = default,
            bool? textOnly = default,
            global::ElevenLabs.ConversationProduct? conversationProductType = default,
            string? branchId = default,
            string? versionId = default,
            string? parentConversationId = default,
            global::System.Collections.Generic.IList<string>? topicIds = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GetConversationHistoriesRouteExcludeStatusesVariant1Item>? excludeStatuses = default,
            global::System.Collections.Generic.IList<string>? tagIds = default,
            string? workflowNodeEnteredId = default,
            global::System.Collections.Generic.IList<string>? terminationReasons = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GuardrailType>? guardrailTypes = default,
            global::System.Collections.Generic.IList<string>? customGuardrailNames = default,
            global::ElevenLabs.SortDirection? sortDirection = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var JsonSerializerContext = JsonSerializerContextProvider?.Value ??
                global::ElevenLabs.SourceGenerationContextOperation_3CE13D28B68AF988.Default;
            PrepareArguments(
                client: HttpClient);
            PrepareList2Arguments(
                httpClient: HttpClient,
                cursor: ref cursor,
                agentId: ref agentId,
                visitedAgentIds: visitedAgentIds,
                visitedAgentBranchIds: visitedAgentBranchIds,
                triggeredProcedureIds: triggeredProcedureIds,
                callSuccessful: ref callSuccessful,
                callStartBeforeUnix: callStartBeforeUnix,
                callStartAfterUnix: callStartAfterUnix,
                callDurationMinSecs: callDurationMinSecs,
                callDurationMaxSecs: callDurationMaxSecs,
                ratingMax: ratingMax,
                ratingMin: ratingMin,
                hasFeedbackComment: hasFeedbackComment,
                userId: ref userId,
                evaluationParams: evaluationParams,
                dataCollectionParams: dataCollectionParams,
                dynamicVariableParams: dynamicVariableParams,
                dataCollectionFilter: ref dataCollectionFilter,
                dynamicVariableFilter: ref dynamicVariableFilter,
                dataCollectionIds: dataCollectionIds,
                evaluationCriteriaIds: evaluationCriteriaIds,
                toolNames: toolNames,
                toolNamesSuccessful: toolNamesSuccessful,
                toolNamesErrored: toolNamesErrored,
                toolIds: toolIds,
                toolIdsSuccessful: toolIdsSuccessful,
                toolIdsErrored: toolIdsErrored,
                includeInvalidToolCalls: ref includeInvalidToolCalls,
                mainLanguages: mainLanguages,
                phoneNumberIds: phoneNumberIds,
                whatsappPhoneNumberIds: whatsappPhoneNumberIds,
                pageSize: ref pageSize,
                summaryMode: ref summaryMode,
                search: ref search,
                conversationInitiationSource: ref conversationInitiationSource,
                textOnly: textOnly,
                conversationProductType: ref conversationProductType,
                branchId: ref branchId,
                versionId: ref versionId,
                parentConversationId: ref parentConversationId,
                topicIds: topicIds,
                excludeStatuses: excludeStatuses,
                tagIds: tagIds,
                workflowNodeEnteredId: ref workflowNodeEnteredId,
                terminationReasons: terminationReasons,
                guardrailTypes: guardrailTypes,
                customGuardrailNames: customGuardrailNames,
                sortDirection: ref sortDirection);


            var __authorizations = global::ElevenLabs.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_List2SecurityRequirements,
                operationName: "List2Async");

            using var __timeoutCancellationTokenSource = global::ElevenLabs.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::ElevenLabs.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::ElevenLabs.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::ElevenLabs.PathBuilder(
                                path: "/v1/convai/conversations",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("cursor", cursor)
                                .AddOptionalParameter("agent_id", agentId)
                                .AddOptionalParameter("visited_agent_ids", visitedAgentIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("visited_agent_branch_ids", visitedAgentBranchIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("triggered_procedure_ids", triggeredProcedureIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("call_successful", callSuccessful?.ToValueString())
                                .AddOptionalParameter("call_start_before_unix", callStartBeforeUnix?.ToString())
                                .AddOptionalParameter("call_start_after_unix", callStartAfterUnix?.ToString())
                                .AddOptionalParameter("call_duration_min_secs", callDurationMinSecs?.ToString())
                                .AddOptionalParameter("call_duration_max_secs", callDurationMaxSecs?.ToString())
                                .AddOptionalParameter("rating_max", ratingMax?.ToString())
                                .AddOptionalParameter("rating_min", ratingMin?.ToString())
                                .AddOptionalParameter("has_feedback_comment", hasFeedbackComment?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("user_id", userId)
                                .AddOptionalParameter("evaluation_params", evaluationParams, delimiter: ",", explode: true)
                                .AddOptionalParameter("data_collection_params", dataCollectionParams, delimiter: ",", explode: true)
                                .AddOptionalParameter("dynamic_variable_params", dynamicVariableParams, delimiter: ",", explode: true)
                                .AddOptionalParameter("data_collection_filter", dataCollectionFilter)
                                .AddOptionalParameter("dynamic_variable_filter", dynamicVariableFilter)
                                .AddOptionalParameter("data_collection_ids", dataCollectionIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("evaluation_criteria_ids", evaluationCriteriaIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("tool_names", toolNames, delimiter: ",", explode: true)
                                .AddOptionalParameter("tool_names_successful", toolNamesSuccessful, delimiter: ",", explode: true)
                                .AddOptionalParameter("tool_names_errored", toolNamesErrored, delimiter: ",", explode: true)
                                .AddOptionalParameter("tool_ids", toolIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("tool_ids_successful", toolIdsSuccessful, delimiter: ",", explode: true)
                                .AddOptionalParameter("tool_ids_errored", toolIdsErrored, delimiter: ",", explode: true)
                                .AddOptionalParameter("include_invalid_tool_calls", includeInvalidToolCalls?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("main_languages", mainLanguages, delimiter: ",", explode: true)
                                .AddOptionalParameter("phone_number_ids", phoneNumberIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("whatsapp_phone_number_ids", whatsappPhoneNumberIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("page_size", pageSize?.ToString())
                                .AddOptionalParameter("summary_mode", summaryMode?.ToValueString())
                                .AddOptionalParameter("search", search)
                                .AddOptionalParameter("conversation_initiation_source", conversationInitiationSource?.ToValueString())
                                .AddOptionalParameter("text_only", textOnly?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("conversation_product_type", conversationProductType?.ToValueString())
                                .AddOptionalParameter("branch_id", branchId)
                                .AddOptionalParameter("version_id", versionId)
                                .AddOptionalParameter("parent_conversation_id", parentConversationId)
                                .AddOptionalParameter("topic_ids", topicIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("exclude_statuses", excludeStatuses, selector: static x => x.ToValueString(), delimiter: ",", explode: true)
                                .AddOptionalParameter("tag_ids", tagIds, delimiter: ",", explode: true)
                                .AddOptionalParameter("workflow_node_entered_id", workflowNodeEnteredId)
                                .AddOptionalParameter("termination_reasons", terminationReasons, delimiter: ",", explode: true)
                                .AddOptionalParameter("guardrail_types", guardrailTypes, selector: static x => x.ToValueString(), delimiter: ",", explode: true)
                                .AddOptionalParameter("custom_guardrail_names", customGuardrailNames, delimiter: ",", explode: true)
                                .AddOptionalParameter("sort_direction", sortDirection?.ToValueString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::ElevenLabs.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                global::ElevenLabs.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareList2Request(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    cursor: cursor,
                    agentId: agentId,
                    visitedAgentIds: visitedAgentIds,
                    visitedAgentBranchIds: visitedAgentBranchIds,
                    triggeredProcedureIds: triggeredProcedureIds,
                    callSuccessful: callSuccessful,
                    callStartBeforeUnix: callStartBeforeUnix,
                    callStartAfterUnix: callStartAfterUnix,
                    callDurationMinSecs: callDurationMinSecs,
                    callDurationMaxSecs: callDurationMaxSecs,
                    ratingMax: ratingMax,
                    ratingMin: ratingMin,
                    hasFeedbackComment: hasFeedbackComment,
                    userId: userId,
                    evaluationParams: evaluationParams,
                    dataCollectionParams: dataCollectionParams,
                    dynamicVariableParams: dynamicVariableParams,
                    dataCollectionFilter: dataCollectionFilter,
                    dynamicVariableFilter: dynamicVariableFilter,
                    dataCollectionIds: dataCollectionIds,
                    evaluationCriteriaIds: evaluationCriteriaIds,
                    toolNames: toolNames,
                    toolNamesSuccessful: toolNamesSuccessful,
                    toolNamesErrored: toolNamesErrored,
                    toolIds: toolIds,
                    toolIdsSuccessful: toolIdsSuccessful,
                    toolIdsErrored: toolIdsErrored,
                    includeInvalidToolCalls: includeInvalidToolCalls,
                    mainLanguages: mainLanguages,
                    phoneNumberIds: phoneNumberIds,
                    whatsappPhoneNumberIds: whatsappPhoneNumberIds,
                    pageSize: pageSize,
                    summaryMode: summaryMode,
                    search: search,
                    conversationInitiationSource: conversationInitiationSource,
                    textOnly: textOnly,
                    conversationProductType: conversationProductType,
                    branchId: branchId,
                    versionId: versionId,
                    parentConversationId: parentConversationId,
                    topicIds: topicIds,
                    excludeStatuses: excludeStatuses,
                    tagIds: tagIds,
                    workflowNodeEnteredId: workflowNodeEnteredId,
                    terminationReasons: terminationReasons,
                    guardrailTypes: guardrailTypes,
                    customGuardrailNames: customGuardrailNames,
                    sortDirection: sortDirection);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::ElevenLabs.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::ElevenLabs.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List2",
                                methodName: "List2Async",
                                pathTemplate: "\"/v1/convai/conversations\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::ElevenLabs.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::ElevenLabs.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::ElevenLabs.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::ElevenLabs.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List2",
                                methodName: "List2Async",
                                pathTemplate: "\"/v1/convai/conversations\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::ElevenLabs.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::ElevenLabs.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::ElevenLabs.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::ElevenLabs.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::ElevenLabs.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::ElevenLabs.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List2",
                                methodName: "List2Async",
                                pathTemplate: "\"/v1/convai/conversations\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::ElevenLabs.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessList2Response(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::ElevenLabs.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::ElevenLabs.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List2",
                                methodName: "List2Async",
                                pathTemplate: "\"/v1/convai/conversations\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::ElevenLabs.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::ElevenLabs.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "List2",
                                methodName: "List2Async",
                                pathTemplate: "\"/v1/convai/conversations\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::ElevenLabs.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::ElevenLabs.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::ElevenLabs.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::ElevenLabs.ApiException<global::ElevenLabs.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessList2ResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::ElevenLabs.GetConversationsPageResponseModel.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.GetConversationsPageResponseModel>(
                                        statusCode: __response.StatusCode,
                                        headers: global::ElevenLabs.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::ElevenLabs.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::ElevenLabs.GetConversationsPageResponseModel.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::ElevenLabs.AutoSDKHttpResponse<global::ElevenLabs.GetConversationsPageResponseModel>(
                                        statusCode: __response.StatusCode,
                                        headers: global::ElevenLabs.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::ElevenLabs.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }

        /// <summary>
        /// Wraps List2Async as an IAsyncEnumerable&lt;global::ElevenLabs.ConversationSummaryResponseModel&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="agentId">
        /// Agent id (agent_…) or speech engine external id (seng_), resolved to the same underlying resource.
        /// </param>
        /// <param name="visitedAgentIds">
        /// Filter conversations where any of these agents participated. Can not exceed 50 values.
        /// </param>
        /// <param name="visitedAgentBranchIds">
        /// Filter conversations where any of these agent branches participated. Can not exceed 50 values.
        /// </param>
        /// <param name="triggeredProcedureIds">
        /// Filter conversations where any of these procedures were triggered. Can not exceed 50 values.
        /// </param>
        /// <param name="callSuccessful">
        /// The result of the success evaluation
        /// </param>
        /// <param name="callStartBeforeUnix">
        /// Unix timestamp (in seconds) to filter conversations up to this start date.
        /// </param>
        /// <param name="callStartAfterUnix">
        /// Unix timestamp (in seconds) to filter conversations after to this start date.
        /// </param>
        /// <param name="callDurationMinSecs">
        /// Minimum call duration in seconds.
        /// </param>
        /// <param name="callDurationMaxSecs">
        /// Maximum call duration in seconds.
        /// </param>
        /// <param name="ratingMax">
        /// Maximum overall rating (1-5).
        /// </param>
        /// <param name="ratingMin">
        /// Minimum overall rating (1-5).
        /// </param>
        /// <param name="hasFeedbackComment">
        /// Filter conversations with user feedback comments.
        /// </param>
        /// <param name="userId">
        /// Filter conversations by the user ID who initiated them.
        /// </param>
        /// <param name="evaluationParams">
        /// Evaluation filters. Repeat param. Format: criteria_id:result where result is one of success|failure|unknown. Example: eval=value_framing:success
        /// </param>
        /// <param name="dataCollectionParams">
        /// Data collection filters. Repeat param. Format: id:op:value where op is one of eq|neq|gt|gte|lt|lte|in. For in, pipe-delimit values. An empty value matches conversations where the field was not collected (id:eq:), and neq with an empty value matches where it was (id:neq:). eq is exact equality. gt|gte|lt|lte require a numeric value.
        /// </param>
        /// <param name="dynamicVariableParams">
        /// Dynamic variable filters. Repeat param. Format: name:op:value where op is one of eq|neq|gt|gte|lt|lte|in. For in, pipe-delimit values. An empty value matches conversations where the variable was not set (name:eq:), and neq with an empty value matches where it was (name:neq:). eq is exact equality. gt|gte|lt|lte require a numeric value. Names containing ':' cannot be expressed.
        /// </param>
        /// <param name="dataCollectionFilter">
        /// A single data collection filter, for callers that can only send one scalar value per query param. Same format as data_collection_params (id:op:value); combined with it when both are given.
        /// </param>
        /// <param name="dynamicVariableFilter">
        /// A single dynamic variable filter, for callers that can only send one scalar value per query param. Same format as dynamic_variable_params (name:op:value); combined with it when both are given.
        /// </param>
        /// <param name="dataCollectionIds">
        /// Data collection field IDs to include in each conversation summary. Repeat param. When omitted, data_collection_results is not returned.
        /// </param>
        /// <param name="evaluationCriteriaIds">
        /// Evaluation criteria IDs to include in each conversation summary. Repeat param. When omitted, evaluation_criteria_results is not returned.
        /// </param>
        /// <param name="toolNames">
        /// Filter conversations by tool names used during the call.
        /// </param>
        /// <param name="toolNamesSuccessful">
        /// Filter conversations by tool names that had successful calls.
        /// </param>
        /// <param name="toolNamesErrored">
        /// Filter conversations by tool names that had errored calls.
        /// </param>
        /// <param name="toolIds">
        /// Filter conversations by IDs of tools used during the call. Use '__system_&lt;tool_name&gt;' for system tools. Unlike tool_names, distinguishes between tools that share a name.
        /// </param>
        /// <param name="toolIdsSuccessful">
        /// Filter conversations by IDs of tools that had successful calls.
        /// </param>
        /// <param name="toolIdsErrored">
        /// Filter conversations by IDs of tools that had errored calls.
        /// </param>
        /// <param name="includeInvalidToolCalls">
        /// Also match tool calls that never ran.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="mainLanguages">
        /// Filter conversations by detected main language (language code).
        /// </param>
        /// <param name="phoneNumberIds">
        /// Filter conversations by agent phone number IDs.
        /// </param>
        /// <param name="whatsappPhoneNumberIds">
        /// Filter conversations by agent WhatsApp number IDs.
        /// </param>
        /// <param name="pageSize">
        /// How many conversations to return at maximum. Can not exceed 100, defaults to 30.<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="summaryMode">
        /// Whether to include transcript summaries in the response.<br/>
        /// Default Value: exclude
        /// </param>
        /// <param name="search">
        /// Full-text or fuzzy search over transcript messages
        /// </param>
        /// <param name="conversationInitiationSource"></param>
        /// <param name="textOnly"></param>
        /// <param name="conversationProductType">
        /// Restrict results to a single conversation product surface.
        /// </param>
        /// <param name="branchId">
        /// Filter conversations by branch ID.
        /// </param>
        /// <param name="versionId">
        /// Filter conversations by version ID.
        /// </param>
        /// <param name="parentConversationId">
        /// Filter conversations by parent conversation ID for subagent conversations.
        /// </param>
        /// <param name="topicIds">
        /// Filter conversations by topic IDs assigned during topic discovery.
        /// </param>
        /// <param name="excludeStatuses">
        /// Exclude conversations with the given statuses. Useful for hiding in-progress / processing conversations from list views.
        /// </param>
        /// <param name="tagIds">
        /// Filter conversations by conversation tag IDs assigned via the conversation-tags endpoints.
        /// </param>
        /// <param name="workflowNodeEnteredId">
        /// Filter conversations to only those that entered the given node.
        /// </param>
        /// <param name="terminationReasons">
        /// Filter conversations by their stored termination_reason (metadata.termination_reason). Repeat param to match any of several.
        /// </param>
        /// <param name="guardrailTypes">
        /// Filter to conversations where a guardrail of any of these types triggered (metadata.triggered_guardrails.guardrail_type). Repeat param to match any of several.
        /// </param>
        /// <param name="customGuardrailNames">
        /// Filter to conversations where a custom guardrail with any of these names triggered (metadata.triggered_guardrails.guardrail_name). Only custom guardrails carry a name. Repeat param to match any of several.
        /// </param>
        /// <param name="sortDirection">
        /// The direction to sort conversations by call start time. Defaults to descending (newest first).<br/>
        /// Default Value: desc
        /// </param>
        /// <param name="cursor">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        public global::System.Collections.Generic.IAsyncEnumerable<global::ElevenLabs.ConversationSummaryResponseModel> List2AutoPagingAsync(
              string? agentId = default,
            global::System.Collections.Generic.IList<string>? visitedAgentIds = default,
            global::System.Collections.Generic.IList<string>? visitedAgentBranchIds = default,
            global::System.Collections.Generic.IList<string>? triggeredProcedureIds = default,
            global::ElevenLabs.EvaluationResultFilter? callSuccessful = default,
            int? callStartBeforeUnix = default,
            int? callStartAfterUnix = default,
            int? callDurationMinSecs = default,
            int? callDurationMaxSecs = default,
            int? ratingMax = default,
            int? ratingMin = default,
            bool? hasFeedbackComment = default,
            string? userId = default,
            global::System.Collections.Generic.IList<string>? evaluationParams = default,
            global::System.Collections.Generic.IList<string>? dataCollectionParams = default,
            global::System.Collections.Generic.IList<string>? dynamicVariableParams = default,
            string? dataCollectionFilter = default,
            string? dynamicVariableFilter = default,
            global::System.Collections.Generic.IList<string>? dataCollectionIds = default,
            global::System.Collections.Generic.IList<string>? evaluationCriteriaIds = default,
            global::System.Collections.Generic.IList<string>? toolNames = default,
            global::System.Collections.Generic.IList<string>? toolNamesSuccessful = default,
            global::System.Collections.Generic.IList<string>? toolNamesErrored = default,
            global::System.Collections.Generic.IList<string>? toolIds = default,
            global::System.Collections.Generic.IList<string>? toolIdsSuccessful = default,
            global::System.Collections.Generic.IList<string>? toolIdsErrored = default,
            bool? includeInvalidToolCalls = default,
            global::System.Collections.Generic.IList<string>? mainLanguages = default,
            global::System.Collections.Generic.IList<string>? phoneNumberIds = default,
            global::System.Collections.Generic.IList<string>? whatsappPhoneNumberIds = default,
            int? pageSize = default,
            global::ElevenLabs.GetConversationHistoriesRouteSummaryMode? summaryMode = default,
            string? search = default,
            global::ElevenLabs.ConversationInitiationSource? conversationInitiationSource = default,
            bool? textOnly = default,
            global::ElevenLabs.ConversationProduct? conversationProductType = default,
            string? branchId = default,
            string? versionId = default,
            string? parentConversationId = default,
            global::System.Collections.Generic.IList<string>? topicIds = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GetConversationHistoriesRouteExcludeStatusesVariant1Item>? excludeStatuses = default,
            global::System.Collections.Generic.IList<string>? tagIds = default,
            string? workflowNodeEnteredId = default,
            global::System.Collections.Generic.IList<string>? terminationReasons = default,
            global::System.Collections.Generic.IList<global::ElevenLabs.GuardrailType>? guardrailTypes = default,
            global::System.Collections.Generic.IList<string>? customGuardrailNames = default,
            global::ElevenLabs.SortDirection? sortDirection = default,
            string? cursor = null,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            return global::ElevenLabs.AutoSDKPager.CursorAsync<global::ElevenLabs.GetConversationsPageResponseModel, global::ElevenLabs.ConversationSummaryResponseModel>(
                fetchPage: (__cursor, __ct) => List2Async(
                    cursor: __cursor,
                    agentId: agentId,
                    visitedAgentIds: visitedAgentIds,
                    visitedAgentBranchIds: visitedAgentBranchIds,
                    triggeredProcedureIds: triggeredProcedureIds,
                    callSuccessful: callSuccessful,
                    callStartBeforeUnix: callStartBeforeUnix,
                    callStartAfterUnix: callStartAfterUnix,
                    callDurationMinSecs: callDurationMinSecs,
                    callDurationMaxSecs: callDurationMaxSecs,
                    ratingMax: ratingMax,
                    ratingMin: ratingMin,
                    hasFeedbackComment: hasFeedbackComment,
                    userId: userId,
                    evaluationParams: evaluationParams,
                    dataCollectionParams: dataCollectionParams,
                    dynamicVariableParams: dynamicVariableParams,
                    dataCollectionFilter: dataCollectionFilter,
                    dynamicVariableFilter: dynamicVariableFilter,
                    dataCollectionIds: dataCollectionIds,
                    evaluationCriteriaIds: evaluationCriteriaIds,
                    toolNames: toolNames,
                    toolNamesSuccessful: toolNamesSuccessful,
                    toolNamesErrored: toolNamesErrored,
                    toolIds: toolIds,
                    toolIdsSuccessful: toolIdsSuccessful,
                    toolIdsErrored: toolIdsErrored,
                    includeInvalidToolCalls: includeInvalidToolCalls,
                    mainLanguages: mainLanguages,
                    phoneNumberIds: phoneNumberIds,
                    whatsappPhoneNumberIds: whatsappPhoneNumberIds,
                    pageSize: pageSize,
                    summaryMode: summaryMode,
                    search: search,
                    conversationInitiationSource: conversationInitiationSource,
                    textOnly: textOnly,
                    conversationProductType: conversationProductType,
                    branchId: branchId,
                    versionId: versionId,
                    parentConversationId: parentConversationId,
                    topicIds: topicIds,
                    excludeStatuses: excludeStatuses,
                    tagIds: tagIds,
                    workflowNodeEnteredId: workflowNodeEnteredId,
                    terminationReasons: terminationReasons,
                    guardrailTypes: guardrailTypes,
                    customGuardrailNames: customGuardrailNames,
                    sortDirection: sortDirection,
                    cancellationToken: __ct),
                extractItems: static __response => __response is null
                    ? null
                    : (global::System.Collections.Generic.IEnumerable<global::ElevenLabs.ConversationSummaryResponseModel>?)__response.Conversations,
                extractNextCursor: static __response => __response is null ? null : __response.NextCursor,
                initialCursor: cursor,
                cancellationToken: cancellationToken);
        }

    }
}