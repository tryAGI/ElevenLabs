
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"disable_first_message_interruptions":false,"first_message":"Hello, how can I help you today?","language":"en"}
    /// </summary>
    public sealed partial class PermittedAgentConfigAPIModel
    {
        /// <summary>
        /// If non-empty, the first message the agent will say. If empty, the agent waits for the user to start the discussion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? FirstMessage { get; set; }

        /// <summary>
        /// Language of the agent - used for ASR and TTS<br/>
        /// Default Value: en
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Language { get; set; }

        /// <summary>
        /// When enabled, the agent mixes English words and phrases into responses in Hindi, Malayalam, Telugu, or Kannada.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hinglish_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? HinglishMode { get; set; }

        /// <summary>
        /// Configuration for dynamic variables<br/>
        /// Example: {"dynamic_variable_placeholders":{"user_name":"John Doe"}}
        /// </summary>
        /// <example>{"dynamic_variable_placeholders":{"user_name":"John Doe"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        public global::ElevenLabs.PermittedDynamicVariablesConfig? DynamicVariables { get; set; }

        /// <summary>
        /// If true, the user will not be able to interrupt the agent while the first message is being delivered.<br/>
        /// Default Value: false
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
        /// Agents this agent can hand a single turn to. They don't see this conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subagent_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.SubagentConfigOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.SubagentConfigOutput, global::ElevenLabs.Withheld>? SubagentConfig { get; set; }

        /// <summary>
        /// The prompt for the agent<br/>
        /// Example: {"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}
        /// </summary>
        /// <example>{"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public global::ElevenLabs.PermittedPromptAgentAPIModel? Prompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentConfigAPIModel" /> class.
        /// </summary>
        /// <param name="firstMessage">
        /// If non-empty, the first message the agent will say. If empty, the agent waits for the user to start the discussion.
        /// </param>
        /// <param name="language">
        /// Language of the agent - used for ASR and TTS<br/>
        /// Default Value: en
        /// </param>
        /// <param name="hinglishMode">
        /// When enabled, the agent mixes English words and phrases into responses in Hindi, Malayalam, Telugu, or Kannada.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="dynamicVariables">
        /// Configuration for dynamic variables<br/>
        /// Example: {"dynamic_variable_placeholders":{"user_name":"John Doe"}}
        /// </param>
        /// <param name="disableFirstMessageInterruptions">
        /// If true, the user will not be able to interrupt the agent while the first message is being delivered.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="maxConversationDurationMessage">
        /// If non-empty, the message the agent will send when max conversation duration is reached.
        /// </param>
        /// <param name="textBehaviorOverrides">
        /// Per-channel response behavior overrides for text conversations. Built-in channel defaults apply when unset.
        /// </param>
        /// <param name="subagentConfig">
        /// Agents this agent can hand a single turn to. They don't see this conversation.
        /// </param>
        /// <param name="prompt">
        /// The prompt for the agent<br/>
        /// Example: {"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedAgentConfigAPIModel(
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? firstMessage,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? language,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? hinglishMode,
            global::ElevenLabs.PermittedDynamicVariablesConfig? dynamicVariables,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? disableFirstMessageInterruptions,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? maxConversationDurationMessage,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.BehaviorOverride>, global::ElevenLabs.Withheld>? textBehaviorOverrides,
            global::ElevenLabs.AnyOf<global::ElevenLabs.SubagentConfigOutput, global::ElevenLabs.Withheld>? subagentConfig,
            global::ElevenLabs.PermittedPromptAgentAPIModel? prompt)
        {
            this.FirstMessage = firstMessage;
            this.Language = language;
            this.HinglishMode = hinglishMode;
            this.DynamicVariables = dynamicVariables;
            this.DisableFirstMessageInterruptions = disableFirstMessageInterruptions;
            this.MaxConversationDurationMessage = maxConversationDurationMessage;
            this.TextBehaviorOverrides = textBehaviorOverrides;
            this.SubagentConfig = subagentConfig;
            this.Prompt = prompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentConfigAPIModel" /> class.
        /// </summary>
        public PermittedAgentConfigAPIModel()
        {
        }

    }
}