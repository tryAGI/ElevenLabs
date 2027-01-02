
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedApiIntegrationWebhookToolConfig
    {
        /// <summary>
        /// Default Value: api_integration_webhook
        /// </summary>
        /// <default>"api_integration_webhook"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "api_integration_webhook";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of when the tool should be used and what it does.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// The maximum time in seconds to wait for the tool call to complete. Must be between 5 and 300 seconds (inclusive).<br/>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_timeout_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ResponseTimeoutSecs { get; set; }

        /// <summary>
        /// DEPRECATED: use `interruption_mode` instead. If true, the user will not be able to interrupt the agent while this tool is running.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_interruptions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool DisableInterruptions { get; set; }

        /// <summary>
        /// Controls whether the user can interrupt the agent around this tool call. 'allow' (default) lets the user interrupt at any time, 'disable_during_tool' suppresses interruptions only while the tool is running, 'disable_during_tool_and_turn' suppresses interruptions while the tool runs and for the agent response that follows it.<br/>
        /// Default Value: allow
        /// </summary>
        /// <default>global::ElevenLabs.ToolInterruptionMode.Allow</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruption_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolInterruptionModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ToolInterruptionMode InterruptionMode { get; set; } = global::ElevenLabs.ToolInterruptionMode.Allow;

        /// <summary>
        /// DEPRECATED: use `pre_tool_speech` instead. If true, the agent will speak before the tool call.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("force_pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ForcePreToolSpeech { get; set; }

        /// <summary>
        /// Controls whether the agent speaks before this tool is called. 'auto' (default) decides based on recent tool latency, 'force' always asks the agent to speak, 'off' fully opts out regardless of latency.<br/>
        /// Default Value: auto
        /// </summary>
        /// <default>global::ElevenLabs.PreToolSpeechMode.Auto</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PreToolSpeechModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PreToolSpeechMode PreToolSpeech { get; set; } = global::ElevenLabs.PreToolSpeechMode.Auto;

        /// <summary>
        /// Configuration for extracting values from tool responses and assigning them to dynamic variables
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.DynamicVariableAssignment> Assignments { get; set; }

        /// <summary>
        /// Predefined tool call sound type to play during tool execution. If not specified, no tool call sound will be played.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_sound")]
        public global::ElevenLabs.ToolCallSoundType? ToolCallSound { get; set; }

        /// <summary>
        /// Determines when the tool call sound should play. 'auto' only plays when there's pre-tool speech, 'always' plays for every tool call.<br/>
        /// Default Value: auto
        /// </summary>
        /// <default>global::ElevenLabs.ToolCallSoundBehavior.Auto</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_sound_behavior")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolCallSoundBehaviorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ToolCallSoundBehavior ToolCallSoundBehavior { get; set; } = global::ElevenLabs.ToolCallSoundBehavior.Auto;

        /// <summary>
        /// Controls how tool errors are processed before being shared with the agent. 'auto' determines handling based on tool type (summarized for native integrations, hide for others), 'summarized' sends an LLM-generated summary, 'passthrough' sends the raw error, 'hide' does not share the error with the agent.<br/>
        /// Default Value: auto
        /// </summary>
        /// <default>global::ElevenLabs.ToolErrorHandlingMode.Auto</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_error_handling_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolErrorHandlingModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ToolErrorHandlingMode ToolErrorHandlingMode { get; set; } = global::ElevenLabs.ToolErrorHandlingMode.Auto;

        /// <summary>
        /// How the agent receives a result too large to keep in the conversation. With enabled true, the agent sees a preview of a large result and reads the parts it needs; webhook and API integration tools then accept responses up to 2 MiB when the conversation has read_tool_result. With enabled false, the agent always gets the whole result, and webhook and API integration responses over 256 KiB fail. When omitted or null, a new tool gets enabled true and an update keeps the stored value. A tool returned with null behaves as enabled false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("large_result_handling")]
        public global::ElevenLabs.LargeResultHandling? LargeResultHandling { get; set; }

        /// <summary>
        /// Configuration for dynamic variables<br/>
        /// Example: {"dynamic_variable_placeholders":{"user_name":"John Doe"}}
        /// </summary>
        /// <example>{"dynamic_variable_placeholders":{"user_name":"John Doe"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PermittedDynamicVariablesConfig DynamicVariables { get; set; }

        /// <summary>
        /// Determines when and how the tool executes: 'immediate' executes the tool right away when requested by the LLM, 'post_tool_speech' waits for the agent to finish speaking before executing, 'async' runs the tool in the background without blocking - best for long-running operations.<br/>
        /// Default Value: immediate
        /// </summary>
        /// <default>global::ElevenLabs.ToolExecutionMode.Immediate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolExecutionModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ToolExecutionMode ExecutionMode { get; set; } = global::ElevenLabs.ToolExecutionMode.Immediate;

        /// <summary>
        /// The version of the API integration tool<br/>
        /// Default Value: 1.0.0
        /// </summary>
        /// <default>"1.0.0"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolVersion { get; set; } = "1.0.0";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_integration_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ApiIntegrationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_integration_connection_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ApiIntegrationConnectionId { get; set; }

        /// <summary>
        /// User overrides applied on top of the base api_schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_schema_overrides")]
        public global::ElevenLabs.ApiIntegrationWebhookOverrides? ApiSchemaOverrides { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedApiIntegrationWebhookToolConfig" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// Description of when the tool should be used and what it does.
        /// </param>
        /// <param name="responseTimeoutSecs">
        /// The maximum time in seconds to wait for the tool call to complete. Must be between 5 and 300 seconds (inclusive).<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="disableInterruptions">
        /// DEPRECATED: use `interruption_mode` instead. If true, the user will not be able to interrupt the agent while this tool is running.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="interruptionMode">
        /// Controls whether the user can interrupt the agent around this tool call. 'allow' (default) lets the user interrupt at any time, 'disable_during_tool' suppresses interruptions only while the tool is running, 'disable_during_tool_and_turn' suppresses interruptions while the tool runs and for the agent response that follows it.<br/>
        /// Default Value: allow
        /// </param>
        /// <param name="forcePreToolSpeech">
        /// DEPRECATED: use `pre_tool_speech` instead. If true, the agent will speak before the tool call.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="preToolSpeech">
        /// Controls whether the agent speaks before this tool is called. 'auto' (default) decides based on recent tool latency, 'force' always asks the agent to speak, 'off' fully opts out regardless of latency.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="assignments">
        /// Configuration for extracting values from tool responses and assigning them to dynamic variables
        /// </param>
        /// <param name="toolCallSoundBehavior">
        /// Determines when the tool call sound should play. 'auto' only plays when there's pre-tool speech, 'always' plays for every tool call.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="toolErrorHandlingMode">
        /// Controls how tool errors are processed before being shared with the agent. 'auto' determines handling based on tool type (summarized for native integrations, hide for others), 'summarized' sends an LLM-generated summary, 'passthrough' sends the raw error, 'hide' does not share the error with the agent.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="dynamicVariables">
        /// Configuration for dynamic variables<br/>
        /// Example: {"dynamic_variable_placeholders":{"user_name":"John Doe"}}
        /// </param>
        /// <param name="executionMode">
        /// Determines when and how the tool executes: 'immediate' executes the tool right away when requested by the LLM, 'post_tool_speech' waits for the agent to finish speaking before executing, 'async' runs the tool in the background without blocking - best for long-running operations.<br/>
        /// Default Value: immediate
        /// </param>
        /// <param name="toolVersion">
        /// The version of the API integration tool<br/>
        /// Default Value: 1.0.0
        /// </param>
        /// <param name="apiIntegrationId"></param>
        /// <param name="apiIntegrationConnectionId"></param>
        /// <param name="toolCallSound">
        /// Predefined tool call sound type to play during tool execution. If not specified, no tool call sound will be played.
        /// </param>
        /// <param name="largeResultHandling">
        /// How the agent receives a result too large to keep in the conversation. With enabled true, the agent sees a preview of a large result and reads the parts it needs; webhook and API integration tools then accept responses up to 2 MiB when the conversation has read_tool_result. With enabled false, the agent always gets the whole result, and webhook and API integration responses over 256 KiB fail. When omitted or null, a new tool gets enabled true and an update keeps the stored value. A tool returned with null behaves as enabled false.
        /// </param>
        /// <param name="apiSchemaOverrides">
        /// User overrides applied on top of the base api_schema
        /// </param>
        /// <param name="type">
        /// Default Value: api_integration_webhook
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedApiIntegrationWebhookToolConfig(
            string name,
            string description,
            int responseTimeoutSecs,
            bool disableInterruptions,
            global::ElevenLabs.ToolInterruptionMode interruptionMode,
            bool forcePreToolSpeech,
            global::ElevenLabs.PreToolSpeechMode preToolSpeech,
            global::System.Collections.Generic.IList<global::ElevenLabs.DynamicVariableAssignment> assignments,
            global::ElevenLabs.ToolCallSoundBehavior toolCallSoundBehavior,
            global::ElevenLabs.ToolErrorHandlingMode toolErrorHandlingMode,
            global::ElevenLabs.PermittedDynamicVariablesConfig dynamicVariables,
            global::ElevenLabs.ToolExecutionMode executionMode,
            string toolVersion,
            string apiIntegrationId,
            string apiIntegrationConnectionId,
            global::ElevenLabs.ToolCallSoundType? toolCallSound,
            global::ElevenLabs.LargeResultHandling? largeResultHandling,
            global::ElevenLabs.ApiIntegrationWebhookOverrides? apiSchemaOverrides,
            string type = "api_integration_webhook")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.ResponseTimeoutSecs = responseTimeoutSecs;
            this.DisableInterruptions = disableInterruptions;
            this.InterruptionMode = interruptionMode;
            this.ForcePreToolSpeech = forcePreToolSpeech;
            this.PreToolSpeech = preToolSpeech;
            this.Assignments = assignments ?? throw new global::System.ArgumentNullException(nameof(assignments));
            this.ToolCallSound = toolCallSound;
            this.ToolCallSoundBehavior = toolCallSoundBehavior;
            this.ToolErrorHandlingMode = toolErrorHandlingMode;
            this.LargeResultHandling = largeResultHandling;
            this.DynamicVariables = dynamicVariables ?? throw new global::System.ArgumentNullException(nameof(dynamicVariables));
            this.ExecutionMode = executionMode;
            this.ToolVersion = toolVersion ?? throw new global::System.ArgumentNullException(nameof(toolVersion));
            this.ApiIntegrationId = apiIntegrationId ?? throw new global::System.ArgumentNullException(nameof(apiIntegrationId));
            this.ApiIntegrationConnectionId = apiIntegrationConnectionId ?? throw new global::System.ArgumentNullException(nameof(apiIntegrationConnectionId));
            this.ApiSchemaOverrides = apiSchemaOverrides;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedApiIntegrationWebhookToolConfig" /> class.
        /// </summary>
        public PermittedApiIntegrationWebhookToolConfig()
        {
        }

    }
}