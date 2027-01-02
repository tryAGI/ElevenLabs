
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedWorkflowSayNodeModel
    {
        /// <summary>
        /// Default Value: say
        /// </summary>
        /// <default>"say"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "say";

        /// <summary>
        /// Human-readable label for the node used throughout the UI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Label { get; set; }

        /// <summary>
        /// Position of the node in the workflow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld> Position { get; set; }

        /// <summary>
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edge_order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> EdgeOrder { get; set; }

        /// <summary>
        /// Configuration overrides applied while the subagent is conducting the conversation.<br/>
        /// Example: {"agent":{"disable_first_message_interruptions":false,"dynamic_variables":{"dynamic_variable_placeholders":{"user_name":"John Doe"}},"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}},"asr":{"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"},"conversation":{"client_events":["audio","interruption"],"max_duration_seconds":600},"tts":{"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"soft_timeout_config":{"message":"Hhmmmm...yeah.","timeout_seconds":-1.0,"use_llm_generated_message":false},"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_model":"turn_v3","turn_timeout":7.0},"vad":{"background_voice_detection":true}}
        /// </summary>
        /// <example>{"agent":{"disable_first_message_interruptions":false,"dynamic_variables":{"dynamic_variable_placeholders":{"user_name":"John Doe"}},"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}},"asr":{"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"},"conversation":{"client_events":["audio","interruption"],"max_duration_seconds":600},"tts":{"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"soft_timeout_config":{"message":"Hhmmmm...yeah.","timeout_seconds":-1.0,"use_llm_generated_message":false},"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_model":"turn_v3","turn_timeout":7.0},"vad":{"background_voice_detection":true}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PermittedConversationalConfigAPIModelWorkflowOverride ConversationConfig { get; set; }

        /// <summary>
        /// Specific goal for this subagent. It will be added to the system prompt and can be used to further refine the agent's behavior in this specific context.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_prompt")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld> AdditionalPrompt { get; set; }

        /// <summary>
        /// Additional knowledge base documents that the subagent has access to. These will be used in addition to the main agent's documents.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_knowledge_base")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.KnowledgeBaseLocator>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.KnowledgeBaseLocator>, global::ElevenLabs.Withheld> AdditionalKnowledgeBase { get; set; }

        /// <summary>
        /// IDs of additional tools that the subagent has access to. These will be used in addition to the main agent's tools.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_tool_ids")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> AdditionalToolIds { get; set; }

        /// <summary>
        /// Message to be said by this node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.MessageVariant1?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.MessageVariant1?, global::ElevenLabs.Withheld> Message { get; set; }

        /// <summary>
        /// When enabled, the say node will wait for the speech output to be fully delivered before progressing to the next node in the workflow.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wait_for_speech_completion")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> WaitForSpeechCompletion { get; set; }

        /// <summary>
        /// When enabled, the say node speaks its message and then waits for the user to respond before evaluating outgoing edges and progressing. On silence, advances after the conversation turn timeout.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wait_for_user_response")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> WaitForUserResponse { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowSayNodeModel" /> class.
        /// </summary>
        /// <param name="position">
        /// Position of the node in the workflow.
        /// </param>
        /// <param name="edgeOrder">
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </param>
        /// <param name="conversationConfig">
        /// Configuration overrides applied while the subagent is conducting the conversation.<br/>
        /// Example: {"agent":{"disable_first_message_interruptions":false,"dynamic_variables":{"dynamic_variable_placeholders":{"user_name":"John Doe"}},"first_message":"Hello, how can I help you today?","language":"en","prompt":{"knowledge_base":[],"llm":"gemini-2.0-flash-001","max_tokens":-1,"prompt":"You are a helpful assistant that can answer questions about the topic of the conversation.","temperature":0.0,"tool_ids":[],"tools":[]}},"asr":{"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"},"conversation":{"client_events":["audio","interruption"],"max_duration_seconds":600},"tts":{"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"soft_timeout_config":{"message":"Hhmmmm...yeah.","timeout_seconds":-1.0,"use_llm_generated_message":false},"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_model":"turn_v3","turn_timeout":7.0},"vad":{"background_voice_detection":true}}
        /// </param>
        /// <param name="additionalPrompt">
        /// Specific goal for this subagent. It will be added to the system prompt and can be used to further refine the agent's behavior in this specific context.
        /// </param>
        /// <param name="additionalKnowledgeBase">
        /// Additional knowledge base documents that the subagent has access to. These will be used in addition to the main agent's documents.
        /// </param>
        /// <param name="additionalToolIds">
        /// IDs of additional tools that the subagent has access to. These will be used in addition to the main agent's tools.
        /// </param>
        /// <param name="message">
        /// Message to be said by this node.
        /// </param>
        /// <param name="waitForSpeechCompletion">
        /// When enabled, the say node will wait for the speech output to be fully delivered before progressing to the next node in the workflow.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="waitForUserResponse">
        /// When enabled, the say node speaks its message and then waits for the user to respond before evaluating outgoing edges and progressing. On silence, advances after the conversation turn timeout.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="label">
        /// Human-readable label for the node used throughout the UI.
        /// </param>
        /// <param name="type">
        /// Default Value: say
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedWorkflowSayNodeModel(
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld> position,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> edgeOrder,
            global::ElevenLabs.PermittedConversationalConfigAPIModelWorkflowOverride conversationConfig,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld> additionalPrompt,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.KnowledgeBaseLocator>, global::ElevenLabs.Withheld> additionalKnowledgeBase,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> additionalToolIds,
            global::ElevenLabs.AnyOf<global::ElevenLabs.MessageVariant1?, global::ElevenLabs.Withheld> message,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> waitForSpeechCompletion,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> waitForUserResponse,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? label,
            string type = "say")
        {
            this.Type = type;
            this.Label = label;
            this.Position = position;
            this.EdgeOrder = edgeOrder;
            this.ConversationConfig = conversationConfig ?? throw new global::System.ArgumentNullException(nameof(conversationConfig));
            this.AdditionalPrompt = additionalPrompt;
            this.AdditionalKnowledgeBase = additionalKnowledgeBase;
            this.AdditionalToolIds = additionalToolIds;
            this.Message = message;
            this.WaitForSpeechCompletion = waitForSpeechCompletion;
            this.WaitForUserResponse = waitForUserResponse;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowSayNodeModel" /> class.
        /// </summary>
        public PermittedWorkflowSayNodeModel()
        {
        }

    }
}