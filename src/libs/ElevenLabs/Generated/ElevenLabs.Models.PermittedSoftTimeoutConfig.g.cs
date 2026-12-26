
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"message":"Hhmmmm...yeah.","timeout_seconds":2.0,"use_llm_generated_message":false}
    /// </summary>
    public sealed partial class PermittedSoftTimeoutConfig
    {
        /// <summary>
        /// Time in seconds before showing the predefined message while waiting for LLM response. Set to -1 to disable.<br/>
        /// Default Value: -1F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? TimeoutSeconds { get; set; }

        /// <summary>
        /// Message to show when the first soft timeout is reached while waiting for LLM response. Supports dynamic variables (e.g., {{system__time}}, {{custom_variable}}).<br/>
        /// Default Value: Hhmmmm...yeah.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Message { get; set; }

        /// <summary>
        /// Extra static filler messages for subsequent soft timeouts in the same LLM generation. The first timeout uses `message`. If fewer messages are configured than `max_soft_timeouts_per_generation`, the last configured message is repeated; otherwise a built-in filler is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_soft_timeout_messages")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? AdditionalSoftTimeoutMessages { get; set; }

        /// <summary>
        /// If enabled, the soft timeout message will be generated dynamically instead of using the static message.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_llm_generated_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? UseLlmGeneratedMessage { get; set; }

        /// <summary>
        /// If enabled, shuffle the order of static soft timeout messages once at the start of each turn. Only applies when use_llm_generated_message is false.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("randomize_fillers")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? RandomizeFillers { get; set; }

        /// <summary>
        /// Maximum filler messages while waiting for a single LLM response. Fires every timeout_seconds until the LLM streams content or this limit is reached.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_soft_timeouts_per_generation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? MaxSoftTimeoutsPerGeneration { get; set; }

        /// <summary>
        /// If enabled, leave a short pause after a filler message before the agent's response, so the two do not run together.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pause_after_filler")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? PauseAfterFiller { get; set; }

        /// <summary>
        /// Custom prompt for generating the soft timeout filler message when use_llm_generated_message is enabled. Recent conversation context is provided as a separate user message. If not set, the default prompt will be used. Supports dynamic variables (e.g., {{system__time}}, {{custom_variable}}).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_generated_message_prompt_override")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? LlmGeneratedMessagePromptOverride { get; set; }

        /// <summary>
        /// When true, soft timeout fillers are suppressed until the conversation has at least one real user message. Prevents fillers during the agent's opening turn (e.g. workflow generate-immediately / tool calls before the user speaks).<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_until_first_user_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? DisableUntilFirstUserMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSoftTimeoutConfig" /> class.
        /// </summary>
        /// <param name="timeoutSeconds">
        /// Time in seconds before showing the predefined message while waiting for LLM response. Set to -1 to disable.<br/>
        /// Default Value: -1F
        /// </param>
        /// <param name="message">
        /// Message to show when the first soft timeout is reached while waiting for LLM response. Supports dynamic variables (e.g., {{system__time}}, {{custom_variable}}).<br/>
        /// Default Value: Hhmmmm...yeah.
        /// </param>
        /// <param name="additionalSoftTimeoutMessages">
        /// Extra static filler messages for subsequent soft timeouts in the same LLM generation. The first timeout uses `message`. If fewer messages are configured than `max_soft_timeouts_per_generation`, the last configured message is repeated; otherwise a built-in filler is used.
        /// </param>
        /// <param name="useLlmGeneratedMessage">
        /// If enabled, the soft timeout message will be generated dynamically instead of using the static message.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="randomizeFillers">
        /// If enabled, shuffle the order of static soft timeout messages once at the start of each turn. Only applies when use_llm_generated_message is false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="maxSoftTimeoutsPerGeneration">
        /// Maximum filler messages while waiting for a single LLM response. Fires every timeout_seconds until the LLM streams content or this limit is reached.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="pauseAfterFiller">
        /// If enabled, leave a short pause after a filler message before the agent's response, so the two do not run together.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="llmGeneratedMessagePromptOverride">
        /// Custom prompt for generating the soft timeout filler message when use_llm_generated_message is enabled. Recent conversation context is provided as a separate user message. If not set, the default prompt will be used. Supports dynamic variables (e.g., {{system__time}}, {{custom_variable}}).
        /// </param>
        /// <param name="disableUntilFirstUserMessage">
        /// When true, soft timeout fillers are suppressed until the conversation has at least one real user message. Prevents fillers during the agent's opening turn (e.g. workflow generate-immediately / tool calls before the user speaks).<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedSoftTimeoutConfig(
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? timeoutSeconds,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? message,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>? additionalSoftTimeoutMessages,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? useLlmGeneratedMessage,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? randomizeFillers,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? maxSoftTimeoutsPerGeneration,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? pauseAfterFiller,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? llmGeneratedMessagePromptOverride,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? disableUntilFirstUserMessage)
        {
            this.TimeoutSeconds = timeoutSeconds;
            this.Message = message;
            this.AdditionalSoftTimeoutMessages = additionalSoftTimeoutMessages;
            this.UseLlmGeneratedMessage = useLlmGeneratedMessage;
            this.RandomizeFillers = randomizeFillers;
            this.MaxSoftTimeoutsPerGeneration = maxSoftTimeoutsPerGeneration;
            this.PauseAfterFiller = pauseAfterFiller;
            this.LlmGeneratedMessagePromptOverride = llmGeneratedMessagePromptOverride;
            this.DisableUntilFirstUserMessage = disableUntilFirstUserMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSoftTimeoutConfig" /> class.
        /// </summary>
        public PermittedSoftTimeoutConfig()
        {
        }

    }
}