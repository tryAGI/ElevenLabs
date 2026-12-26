
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"disable_first_message_interruptions":false,"dynamic_variables":{"dynamic_variable_placeholders":{"user_name":"John Doe"}},"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}}
    /// </summary>
    public sealed partial class PermittedAgentConfigAPIModelWorkflowOverride
    {
        /// <summary>
        /// If non-empty, the first message the agent will say. If empty, the agent waits for the user to start the discussion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? FirstMessage { get; set; }

        /// <summary>
        /// Language of the agent - used for ASR and TTS
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Language { get; set; }

        /// <summary>
        /// When enabled, the agent mixes English words and phrases into responses in Hindi, Malayalam, Telugu, or Kannada.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hinglish_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? HinglishMode { get; set; }

        /// <summary>
        /// Configuration for dynamic variables
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.DynamicVariablesConfigWorkflowOverride, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.DynamicVariablesConfigWorkflowOverride, global::ElevenLabs.Withheld>? DynamicVariables { get; set; }

        /// <summary>
        /// If true, the user will not be able to interrupt the agent while the first message is being delivered.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_first_message_interruptions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? DisableFirstMessageInterruptions { get; set; }

        /// <summary>
        /// If non-empty, the message the agent will send when max conversation duration is reached.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_conversation_duration_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? MaxConversationDurationMessage { get; set; }

        /// <summary>
        /// Per-channel response behavior overrides for text conversations. Built-in channel defaults apply when unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_behavior_overrides")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.BehaviorOverride>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.BehaviorOverride>, global::ElevenLabs.Withheld>? TextBehaviorOverrides { get; set; }

        /// <summary>
        /// The prompt for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public global::ElevenLabs.PermittedPromptAgentAPIModelWorkflowOverride? Prompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentConfigAPIModelWorkflowOverride" /> class.
        /// </summary>
        /// <param name="firstMessage">
        /// If non-empty, the first message the agent will say. If empty, the agent waits for the user to start the discussion.
        /// </param>
        /// <param name="language">
        /// Language of the agent - used for ASR and TTS
        /// </param>
        /// <param name="hinglishMode">
        /// When enabled, the agent mixes English words and phrases into responses in Hindi, Malayalam, Telugu, or Kannada.
        /// </param>
        /// <param name="dynamicVariables">
        /// Configuration for dynamic variables
        /// </param>
        /// <param name="disableFirstMessageInterruptions">
        /// If true, the user will not be able to interrupt the agent while the first message is being delivered.
        /// </param>
        /// <param name="maxConversationDurationMessage">
        /// If non-empty, the message the agent will send when max conversation duration is reached.
        /// </param>
        /// <param name="textBehaviorOverrides">
        /// Per-channel response behavior overrides for text conversations. Built-in channel defaults apply when unset.
        /// </param>
        /// <param name="prompt">
        /// The prompt for the agent
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedAgentConfigAPIModelWorkflowOverride(
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? firstMessage,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? language,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? hinglishMode,
            global::ElevenLabs.AnyOf<global::ElevenLabs.DynamicVariablesConfigWorkflowOverride, global::ElevenLabs.Withheld>? dynamicVariables,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? disableFirstMessageInterruptions,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? maxConversationDurationMessage,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.BehaviorOverride>, global::ElevenLabs.Withheld>? textBehaviorOverrides,
            global::ElevenLabs.PermittedPromptAgentAPIModelWorkflowOverride? prompt)
        {
            this.FirstMessage = firstMessage;
            this.Language = language;
            this.HinglishMode = hinglishMode;
            this.DynamicVariables = dynamicVariables;
            this.DisableFirstMessageInterruptions = disableFirstMessageInterruptions;
            this.MaxConversationDurationMessage = maxConversationDurationMessage;
            this.TextBehaviorOverrides = textBehaviorOverrides;
            this.Prompt = prompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentConfigAPIModelWorkflowOverride" /> class.
        /// </summary>
        public PermittedAgentConfigAPIModelWorkflowOverride()
        {
        }

    }
}