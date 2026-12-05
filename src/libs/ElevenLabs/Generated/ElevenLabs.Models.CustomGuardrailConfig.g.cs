
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Single custom guardrail configuration
    /// </summary>
    public sealed partial class CustomGuardrailConfig
    {
        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// User-facing name for this guardrail
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Instruction describing what to block, e.g. 'don't talk about politics'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// Default Value: streaming
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.GuardrailExecutionModeJsonConverter))]
        public global::ElevenLabs.GuardrailExecutionMode? ExecutionMode { get; set; }

        /// <summary>
        /// LLM model to use for custom guardrail evaluation<br/>
        /// Default Value: gemini-3.1-flash-lite
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.CustomGuardrailConfigModelJsonConverter))]
        public global::ElevenLabs.CustomGuardrailConfigModel? Model { get; set; }

        /// <summary>
        /// Service tier of the model, trading a per-token price premium for higher token throughput. Only available for some models.<br/>
        /// Default Value: standard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.LLMServiceTierJsonConverter))]
        public global::ElevenLabs.LLMServiceTier? ServiceTier { get; set; }

        /// <summary>
        /// How much recent history the guardrail sees before the reply it evaluates, counted in user messages (the agent replies between them are included too). The guardrail always gets a single &lt;conversation_history&gt; transcript ending in the evaluated reply, marked 'AGENT [current reply]:'. 0 (default) adds no prior history (just that line); 1 adds the latest user message onward.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("history_message_count")]
        public int? HistoryMessageCount { get; set; }

        /// <summary>
        /// When enabled, the history also renders the agent's tool calls, their input arguments, and the tool results, interleaved with the text, so an action between two agent messages is visible. Off by default: history shows only user and agent text. Tool payloads can be large and can mislead smaller evaluator models, so enabling this raises token cost.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("history_include_tool_calls")]
        public bool? HistoryIncludeToolCalls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trigger_action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TriggerActionJsonConverter))]
        public global::ElevenLabs.TriggerAction? TriggerAction { get; set; }

        /// <summary>
        /// Have the LLM write a rationale before each decision. This improves accuracy and records why the guardrail triggered, but adds latency and token cost. Disabling is recommended only for simple rules or models with adaptive reasoning.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_rationale")]
        public bool? IncludeRationale { get; set; }

        /// <summary>
        /// Evaluate once against the complete non-TTS response instead of cumulative partials. Requires blocking mode.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluate_full_response_only")]
        public bool? EvaluateFullResponseOnly { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomGuardrailConfig" /> class.
        /// </summary>
        /// <param name="name">
        /// User-facing name for this guardrail
        /// </param>
        /// <param name="prompt">
        /// Instruction describing what to block, e.g. 'don't talk about politics'
        /// </param>
        /// <param name="isEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="executionMode">
        /// Default Value: streaming
        /// </param>
        /// <param name="model">
        /// LLM model to use for custom guardrail evaluation<br/>
        /// Default Value: gemini-3.1-flash-lite
        /// </param>
        /// <param name="serviceTier">
        /// Service tier of the model, trading a per-token price premium for higher token throughput. Only available for some models.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="historyMessageCount">
        /// How much recent history the guardrail sees before the reply it evaluates, counted in user messages (the agent replies between them are included too). The guardrail always gets a single &lt;conversation_history&gt; transcript ending in the evaluated reply, marked 'AGENT [current reply]:'. 0 (default) adds no prior history (just that line); 1 adds the latest user message onward.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="historyIncludeToolCalls">
        /// When enabled, the history also renders the agent's tool calls, their input arguments, and the tool results, interleaved with the text, so an action between two agent messages is visible. Off by default: history shows only user and agent text. Tool payloads can be large and can mislead smaller evaluator models, so enabling this raises token cost.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="triggerAction"></param>
        /// <param name="includeRationale">
        /// Have the LLM write a rationale before each decision. This improves accuracy and records why the guardrail triggered, but adds latency and token cost. Disabling is recommended only for simple rules or models with adaptive reasoning.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="evaluateFullResponseOnly">
        /// Evaluate once against the complete non-TTS response instead of cumulative partials. Requires blocking mode.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomGuardrailConfig(
            string name,
            string prompt,
            bool? isEnabled,
            global::ElevenLabs.GuardrailExecutionMode? executionMode,
            global::ElevenLabs.CustomGuardrailConfigModel? model,
            global::ElevenLabs.LLMServiceTier? serviceTier,
            int? historyMessageCount,
            bool? historyIncludeToolCalls,
            global::ElevenLabs.TriggerAction? triggerAction,
            bool? includeRationale,
            bool? evaluateFullResponseOnly)
        {
            this.IsEnabled = isEnabled;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.ExecutionMode = executionMode;
            this.Model = model;
            this.ServiceTier = serviceTier;
            this.HistoryMessageCount = historyMessageCount;
            this.HistoryIncludeToolCalls = historyIncludeToolCalls;
            this.TriggerAction = triggerAction;
            this.IncludeRationale = includeRationale;
            this.EvaluateFullResponseOnly = evaluateFullResponseOnly;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomGuardrailConfig" /> class.
        /// </summary>
        public CustomGuardrailConfig()
        {
        }

    }
}