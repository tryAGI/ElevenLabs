
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// SMB tool configuration that wraps SMB tool parameters.
    /// </summary>
    public sealed partial class SMBToolConfig
    {
        /// <summary>
        /// Tool type identifier<br/>
        /// Default Value: smb
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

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
        public string? Description { get; set; }

        /// <summary>
        /// The maximum time in seconds to wait for the tool call to complete.<br/>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_timeout_secs")]
        public int? ResponseTimeoutSecs { get; set; }

        /// <summary>
        /// DEPRECATED: use `interruption_mode` instead. If true, the user will not be able to interrupt the agent while this tool is running.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_interruptions")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? DisableInterruptions { get; set; }

        /// <summary>
        /// Controls whether the user can interrupt the agent around this tool call. 'allow' (default) lets the user interrupt at any time, 'disable_during_tool' suppresses interruptions only while the tool is running, 'disable_during_tool_and_turn' suppresses interruptions while the tool runs and for the agent response that follows it.<br/>
        /// Default Value: allow
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruption_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolInterruptionModeJsonConverter))]
        public global::ElevenLabs.ToolInterruptionMode? InterruptionMode { get; set; }

        /// <summary>
        /// DEPRECATED: use `pre_tool_speech` instead. If true, the agent will speak before the tool call.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("force_pre_tool_speech")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? ForcePreToolSpeech { get; set; }

        /// <summary>
        /// Controls whether the agent speaks before this tool is called. 'auto' (default) decides based on recent tool latency, 'force' always asks the agent to speak, 'off' fully opts out regardless of latency.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PreToolSpeechModeJsonConverter))]
        public global::ElevenLabs.PreToolSpeechMode? PreToolSpeech { get; set; }

        /// <summary>
        /// Configuration for extracting values from tool responses and assigning them to dynamic variables
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignments")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.DynamicVariableAssignment>? Assignments { get; set; }

        /// <summary>
        /// Predefined tool call sound type to play during tool execution. If not specified, no tool call sound will be played.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_sound")]
        public global::ElevenLabs.ToolCallSoundType? ToolCallSound { get; set; }

        /// <summary>
        /// Determines when the tool call sound should play. 'auto' only plays when there's pre-tool speech, 'always' plays for every tool call.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_sound_behavior")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolCallSoundBehaviorJsonConverter))]
        public global::ElevenLabs.ToolCallSoundBehavior? ToolCallSoundBehavior { get; set; }

        /// <summary>
        /// Controls how tool errors are processed before being shared with the agent. 'auto' determines handling based on tool type (summarized for native integrations, hide for others), 'summarized' sends an LLM-generated summary, 'passthrough' sends the raw error, 'hide' does not share the error with the agent.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_error_handling_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolErrorHandlingModeJsonConverter))]
        public global::ElevenLabs.ToolErrorHandlingMode? ToolErrorHandlingMode { get; set; }

        /// <summary>
        /// How the agent receives a result too large to keep in the conversation. With enabled true, the agent sees a preview of a large result and reads the parts it needs; webhook and API integration tools then accept responses up to 2 MiB when the conversation has read_tool_result. With enabled false, the agent always gets the whole result, and webhook and API integration responses over 256 KiB fail. When omitted or null, a new tool gets enabled true and an update keeps the stored value. A tool returned with null behaves as enabled false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("large_result_handling")]
        public global::ElevenLabs.LargeResultHandling? LargeResultHandling { get; set; }

        /// <summary>
        /// User-facing tooltip for the procedure reference picker. Not sent to the LLM.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("human_description")]
        public string? HumanDescription { get; set; }

        /// <summary>
        /// Whether this tool is enabled for the agent<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("params")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ParamsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.Params Params { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SMBToolConfig" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="params"></param>
        /// <param name="type">
        /// Tool type identifier<br/>
        /// Default Value: smb
        /// </param>
        /// <param name="description">
        /// Description of when the tool should be used and what it does.
        /// </param>
        /// <param name="responseTimeoutSecs">
        /// The maximum time in seconds to wait for the tool call to complete.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="interruptionMode">
        /// Controls whether the user can interrupt the agent around this tool call. 'allow' (default) lets the user interrupt at any time, 'disable_during_tool' suppresses interruptions only while the tool is running, 'disable_during_tool_and_turn' suppresses interruptions while the tool runs and for the agent response that follows it.<br/>
        /// Default Value: allow
        /// </param>
        /// <param name="preToolSpeech">
        /// Controls whether the agent speaks before this tool is called. 'auto' (default) decides based on recent tool latency, 'force' always asks the agent to speak, 'off' fully opts out regardless of latency.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="assignments">
        /// Configuration for extracting values from tool responses and assigning them to dynamic variables
        /// </param>
        /// <param name="toolCallSound">
        /// Predefined tool call sound type to play during tool execution. If not specified, no tool call sound will be played.
        /// </param>
        /// <param name="toolCallSoundBehavior">
        /// Determines when the tool call sound should play. 'auto' only plays when there's pre-tool speech, 'always' plays for every tool call.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="toolErrorHandlingMode">
        /// Controls how tool errors are processed before being shared with the agent. 'auto' determines handling based on tool type (summarized for native integrations, hide for others), 'summarized' sends an LLM-generated summary, 'passthrough' sends the raw error, 'hide' does not share the error with the agent.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="largeResultHandling">
        /// How the agent receives a result too large to keep in the conversation. With enabled true, the agent sees a preview of a large result and reads the parts it needs; webhook and API integration tools then accept responses up to 2 MiB when the conversation has read_tool_result. With enabled false, the agent always gets the whole result, and webhook and API integration responses over 256 KiB fail. When omitted or null, a new tool gets enabled true and an update keeps the stored value. A tool returned with null behaves as enabled false.
        /// </param>
        /// <param name="humanDescription">
        /// User-facing tooltip for the procedure reference picker. Not sent to the LLM.
        /// </param>
        /// <param name="enabled">
        /// Whether this tool is enabled for the agent<br/>
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SMBToolConfig(
            string name,
            global::ElevenLabs.Params @params,
            string? type,
            string? description,
            int? responseTimeoutSecs,
            global::ElevenLabs.ToolInterruptionMode? interruptionMode,
            global::ElevenLabs.PreToolSpeechMode? preToolSpeech,
            global::System.Collections.Generic.IList<global::ElevenLabs.DynamicVariableAssignment>? assignments,
            global::ElevenLabs.ToolCallSoundType? toolCallSound,
            global::ElevenLabs.ToolCallSoundBehavior? toolCallSoundBehavior,
            global::ElevenLabs.ToolErrorHandlingMode? toolErrorHandlingMode,
            global::ElevenLabs.LargeResultHandling? largeResultHandling,
            string? humanDescription,
            bool? enabled)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.ResponseTimeoutSecs = responseTimeoutSecs;
            this.InterruptionMode = interruptionMode;
            this.PreToolSpeech = preToolSpeech;
            this.Assignments = assignments;
            this.ToolCallSound = toolCallSound;
            this.ToolCallSoundBehavior = toolCallSoundBehavior;
            this.ToolErrorHandlingMode = toolErrorHandlingMode;
            this.LargeResultHandling = largeResultHandling;
            this.HumanDescription = humanDescription;
            this.Enabled = enabled;
            this.Params = @params;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SMBToolConfig" /> class.
        /// </summary>
        public SMBToolConfig()
        {
        }

    }
}