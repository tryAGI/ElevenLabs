
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}
    /// </summary>
    public sealed partial class PermittedPromptAgentAPIModel
    {
        /// <summary>
        /// The prompt for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Prompt { get; set; }

        /// <summary>
        /// The LLM to query with the prompt and the chat history. If using data residency, the LLM must be supported in the data residency environment<br/>
        /// Default Value: gemini-3.5-flash
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.Llm?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.Llm?, global::ElevenLabs.Withheld>? Llm { get; set; }

        /// <summary>
        /// Reasoning effort of the model. Only available for some models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_effort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.LLMReasoningEffort?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.LLMReasoningEffort?, global::ElevenLabs.Withheld>? ReasoningEffort { get; set; }

        /// <summary>
        /// Service tier of the model, trading a per-token price premium for higher token throughput. Only available for some models.<br/>
        /// Default Value: standard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.LLMServiceTier?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.LLMServiceTier?, global::ElevenLabs.Withheld>? ServiceTier { get; set; }

        /// <summary>
        /// Max number of tokens used for thinking. Use 0 to turn off if supported by the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinking_budget")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? ThinkingBudget { get; set; }

        /// <summary>
        /// Enable model reasoning summaries. When disabled, we do not request summaries from provider if possible for faster TTFB. Not ZRM compatible.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_reasoning_summary")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? EnableReasoningSummary { get; set; }

        /// <summary>
        /// The temperature for the LLM. Defaults to 0. Set to null to omit the parameter from the LLM request entirely (useful for custom LLMs that reject the temperature field).<br/>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? Temperature { get; set; }

        /// <summary>
        /// If greater than 0, maximum number of tokens the LLM can predict<br/>
        /// Default Value: -1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_tokens")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? MaxTokens { get; set; }

        /// <summary>
        /// A list of IDs of tools used by the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_ids")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? ToolIds { get; set; }

        /// <summary>
        /// Only applies as a conversation override, allowed whenever tool_ids may be overridden. When true, the overridden tool_ids is the full list of tools allowed in the conversation, including tools on workflow nodes. Ignored when set on the agent.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_ids_strict")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? ToolIdsStrict { get; set; }

        /// <summary>
        /// Built-in system tools to be used by the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("built_in_tools")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedBuiltInTools, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedBuiltInTools, global::ElevenLabs.Withheld>? BuiltInTools { get; set; }

        /// <summary>
        /// Enable parallel tool calling. When enabled, the agent can execute multiple tools in parallel within a single turn. Not supported by all models.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_parallel_tool_calls")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? EnableParallelToolCalls { get; set; }

        /// <summary>
        /// A list of MCP server ids to be used by the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_server_ids")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? McpServerIds { get; set; }

        /// <summary>
        /// A list of Native MCP server ids to be used by the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("native_mcp_server_ids")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? NativeMcpServerIds { get; set; }

        /// <summary>
        /// A list of knowledge bases to be used by the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_base")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.KnowledgeBaseLocator>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.KnowledgeBaseLocator>, global::ElevenLabs.Withheld>? KnowledgeBase { get; set; }

        /// <summary>
        /// Definition for a custom LLM if LLM field is set to 'CUSTOM_LLM'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_llm")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.CustomLLM, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.CustomLLM, global::ElevenLabs.Withheld>? CustomLlm { get; set; }

        /// <summary>
        /// Whether to remove the default personality lines from the system prompt<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignore_default_personality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? IgnoreDefaultPersonality { get; set; }

        /// <summary>
        /// Configuration for RAG
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rag")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedRagConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedRagConfig, global::ElevenLabs.Withheld>? Rag { get; set; }

        /// <summary>
        /// Timezone for displaying current time in system prompt. If set, the current time will be included in the system prompt using this timezone. Must be a valid timezone name (e.g., 'America/New_York', 'Europe/London', 'UTC'). Recommended for accurate time-aware responses; without this, the agent has no knowledge of the current date/time unless you provide it via dynamic variables or tools, which can lead to incorrect or hallucinated time references.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Timezone { get; set; }

        /// <summary>
        /// Configuration for backup LLM cascading. Can be disabled, use system defaults, or specify custom order.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backup_llm_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.BackupLlmConfigVariant1?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.BackupLlmConfigVariant1?, global::ElevenLabs.Withheld>? BackupLlmConfig { get; set; }

        /// <summary>
        /// Time in seconds before cascading to backup LLM. Must be between 2 and 15 seconds.<br/>
        /// Default Value: 4F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cascade_timeout_seconds")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? CascadeTimeoutSeconds { get; set; }

        /// <summary>
        /// A list of tools that the agent can use over the course of the conversation, use tool_ids instead
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.ToolsVariant1Item>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.ToolsVariant1Item>, global::ElevenLabs.Withheld>? Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedPromptAgentAPIModel" /> class.
        /// </summary>
        /// <param name="prompt">
        /// The prompt for the agent
        /// </param>
        /// <param name="llm">
        /// The LLM to query with the prompt and the chat history. If using data residency, the LLM must be supported in the data residency environment<br/>
        /// Default Value: gemini-3.5-flash
        /// </param>
        /// <param name="reasoningEffort">
        /// Reasoning effort of the model. Only available for some models.
        /// </param>
        /// <param name="serviceTier">
        /// Service tier of the model, trading a per-token price premium for higher token throughput. Only available for some models.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="thinkingBudget">
        /// Max number of tokens used for thinking. Use 0 to turn off if supported by the model.
        /// </param>
        /// <param name="enableReasoningSummary">
        /// Enable model reasoning summaries. When disabled, we do not request summaries from provider if possible for faster TTFB. Not ZRM compatible.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="temperature">
        /// The temperature for the LLM. Defaults to 0. Set to null to omit the parameter from the LLM request entirely (useful for custom LLMs that reject the temperature field).<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="maxTokens">
        /// If greater than 0, maximum number of tokens the LLM can predict<br/>
        /// Default Value: -1
        /// </param>
        /// <param name="toolIds">
        /// A list of IDs of tools used by the agent
        /// </param>
        /// <param name="toolIdsStrict">
        /// Only applies as a conversation override, allowed whenever tool_ids may be overridden. When true, the overridden tool_ids is the full list of tools allowed in the conversation, including tools on workflow nodes. Ignored when set on the agent.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="builtInTools">
        /// Built-in system tools to be used by the agent
        /// </param>
        /// <param name="enableParallelToolCalls">
        /// Enable parallel tool calling. When enabled, the agent can execute multiple tools in parallel within a single turn. Not supported by all models.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="mcpServerIds">
        /// A list of MCP server ids to be used by the agent
        /// </param>
        /// <param name="nativeMcpServerIds">
        /// A list of Native MCP server ids to be used by the agent
        /// </param>
        /// <param name="knowledgeBase">
        /// A list of knowledge bases to be used by the agent
        /// </param>
        /// <param name="customLlm">
        /// Definition for a custom LLM if LLM field is set to 'CUSTOM_LLM'
        /// </param>
        /// <param name="ignoreDefaultPersonality">
        /// Whether to remove the default personality lines from the system prompt<br/>
        /// Default Value: true
        /// </param>
        /// <param name="rag">
        /// Configuration for RAG
        /// </param>
        /// <param name="timezone">
        /// Timezone for displaying current time in system prompt. If set, the current time will be included in the system prompt using this timezone. Must be a valid timezone name (e.g., 'America/New_York', 'Europe/London', 'UTC'). Recommended for accurate time-aware responses; without this, the agent has no knowledge of the current date/time unless you provide it via dynamic variables or tools, which can lead to incorrect or hallucinated time references.
        /// </param>
        /// <param name="backupLlmConfig">
        /// Configuration for backup LLM cascading. Can be disabled, use system defaults, or specify custom order.
        /// </param>
        /// <param name="cascadeTimeoutSeconds">
        /// Time in seconds before cascading to backup LLM. Must be between 2 and 15 seconds.<br/>
        /// Default Value: 4F
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedPromptAgentAPIModel(
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? prompt,
            global::ElevenLabs.AnyOf<global::ElevenLabs.Llm?, global::ElevenLabs.Withheld>? llm,
            global::ElevenLabs.AnyOf<global::ElevenLabs.LLMReasoningEffort?, global::ElevenLabs.Withheld>? reasoningEffort,
            global::ElevenLabs.AnyOf<global::ElevenLabs.LLMServiceTier?, global::ElevenLabs.Withheld>? serviceTier,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? thinkingBudget,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enableReasoningSummary,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? temperature,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? maxTokens,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? toolIds,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? toolIdsStrict,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedBuiltInTools, global::ElevenLabs.Withheld>? builtInTools,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enableParallelToolCalls,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? mcpServerIds,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? nativeMcpServerIds,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.KnowledgeBaseLocator>, global::ElevenLabs.Withheld>? knowledgeBase,
            global::ElevenLabs.AnyOf<global::ElevenLabs.CustomLLM, global::ElevenLabs.Withheld>? customLlm,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? ignoreDefaultPersonality,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedRagConfig, global::ElevenLabs.Withheld>? rag,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? timezone,
            global::ElevenLabs.AnyOf<global::ElevenLabs.BackupLlmConfigVariant1?, global::ElevenLabs.Withheld>? backupLlmConfig,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? cascadeTimeoutSeconds)
        {
            this.Prompt = prompt;
            this.Llm = llm;
            this.ReasoningEffort = reasoningEffort;
            this.ServiceTier = serviceTier;
            this.ThinkingBudget = thinkingBudget;
            this.EnableReasoningSummary = enableReasoningSummary;
            this.Temperature = temperature;
            this.MaxTokens = maxTokens;
            this.ToolIds = toolIds;
            this.ToolIdsStrict = toolIdsStrict;
            this.BuiltInTools = builtInTools;
            this.EnableParallelToolCalls = enableParallelToolCalls;
            this.McpServerIds = mcpServerIds;
            this.NativeMcpServerIds = nativeMcpServerIds;
            this.KnowledgeBase = knowledgeBase;
            this.CustomLlm = customLlm;
            this.IgnoreDefaultPersonality = ignoreDefaultPersonality;
            this.Rag = rag;
            this.Timezone = timezone;
            this.BackupLlmConfig = backupLlmConfig;
            this.CascadeTimeoutSeconds = cascadeTimeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedPromptAgentAPIModel" /> class.
        /// </summary>
        public PermittedPromptAgentAPIModel()
        {
        }

    }
}