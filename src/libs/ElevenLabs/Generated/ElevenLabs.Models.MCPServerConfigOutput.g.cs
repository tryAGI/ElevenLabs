
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MCPServerConfigOutput
    {
        /// <summary>
        /// Defines the MCP server-level approval policy for tool execution.<br/>
        /// Default Value: require_approval_all
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approval_policy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.MCPApprovalPolicyJsonConverter))]
        public global::ElevenLabs.MCPApprovalPolicy? ApprovalPolicy { get; set; }

        /// <summary>
        /// List of tool approval hashes for per-tool approval when approval_policy is REQUIRE_APPROVAL_PER_TOOL
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_approval_hashes")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.MCPToolApprovalHash>? ToolApprovalHashes { get; set; }

        /// <summary>
        /// The transport type used to connect to the MCP server<br/>
        /// Default Value: SSE
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.MCPServerTransportJsonConverter))]
        public global::ElevenLabs.MCPServerTransport? Transport { get; set; }

        /// <summary>
        /// The URL of the MCP server, if this contains a secret please store as a workspace secret, otherwise store as a plain string. Must use https
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.ConvAISecretLocator>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<string, global::ElevenLabs.ConvAISecretLocator> Url { get; set; }

        /// <summary>
        /// The secret token (Authorization header) stored as a workspace secret or in-place secret
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_token")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ConvAISecretLocator, global::ElevenLabs.ConvAIUserSecretDBModel>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ConvAISecretLocator, global::ElevenLabs.ConvAIUserSecretDBModel>? SecretToken { get; set; }

        /// <summary>
        /// The headers included in the request
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_headers")]
        public object? RequestHeaders { get; set; }

        /// <summary>
        /// Entries sent in the MCP `_meta` field of tools/call requests. Values may be JSON scalars, or references to a workspace secret, dynamic variable, or environment variable resolved per call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_meta")]
        public object? RequestMeta { get; set; }

        /// <summary>
        /// Optional auth connection to use for authentication with this MCP server
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_connection")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AuthConnectionLocator, global::ElevenLabs.EnvironmentAuthConnectionLocator>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AuthConnectionLocator, global::ElevenLabs.EnvironmentAuthConnectionLocator>? AuthConnection { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// DEPRECATED: use `pre_tool_speech` instead. If true, all tools from this MCP server will require pre-tool execution speech.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("force_pre_tool_speech")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? ForcePreToolSpeech { get; set; }

        /// <summary>
        /// Controls whether the agent speaks before this tool is called. 'auto' (default) decides based on recent tool latency, 'force' always asks the agent to speak, 'off' fully opts out regardless of latency. Applies to every tool from this MCP server unless overridden per tool.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PreToolSpeechModeJsonConverter))]
        public global::ElevenLabs.PreToolSpeechMode? PreToolSpeech { get; set; }

        /// <summary>
        /// DEPRECATED: use `interruption_mode` instead. If true, the user will not be able to interrupt the agent while any tool from this MCP server is running.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_interruptions")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? DisableInterruptions { get; set; }

        /// <summary>
        /// Controls whether the user can interrupt the agent around this tool call. 'allow' (default) lets the user interrupt at any time, 'disable_during_tool' suppresses interruptions only while the tool is running, 'disable_during_tool_and_turn' suppresses interruptions while the tool runs and for the agent response that follows it. Applies to every tool from this MCP server unless overridden per tool.<br/>
        /// Default Value: allow
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruption_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolInterruptionModeJsonConverter))]
        public global::ElevenLabs.ToolInterruptionMode? InterruptionMode { get; set; }

        /// <summary>
        /// Predefined tool call sound type to play during tool execution for all tools from this MCP server
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_sound")]
        public global::ElevenLabs.ToolCallSoundType? ToolCallSound { get; set; }

        /// <summary>
        /// Determines when the tool call sound should play for all tools from this MCP server<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_sound_behavior")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolCallSoundBehaviorJsonConverter))]
        public global::ElevenLabs.ToolCallSoundBehavior? ToolCallSoundBehavior { get; set; }

        /// <summary>
        /// Determines when and how all tools from this MCP server execute: 'immediate' executes the tool right away when requested by the LLM, 'post_tool_speech' waits for the agent to finish speaking before executing, 'async' runs the tool in the background without blocking - best for long-running operations.<br/>
        /// Default Value: immediate
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ToolExecutionModeJsonConverter))]
        public global::ElevenLabs.ToolExecutionMode? ExecutionMode { get; set; }

        /// <summary>
        /// How the agent receives a result too large to keep in the conversation. With enabled true, the agent sees a preview and reads the parts it needs; with enabled false, it always gets the whole result. A new server that leaves this out gets enabled true. Applies to every tool from this MCP server unless overridden per tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("large_result_handling")]
        public global::ElevenLabs.LargeResultHandling? LargeResultHandling { get; set; }

        /// <summary>
        /// The maximum time in seconds to wait for each MCP tool call to complete. Must be between 5 and 300 seconds (inclusive).<br/>
        /// Default Value: 30
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_timeout_secs")]
        public int? ResponseTimeoutSecs { get; set; }

        /// <summary>
        /// List of per-tool configuration overrides that override the server-level defaults for specific tools
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_config_overrides")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.MCPToolConfigOverrideOutput>? ToolConfigOverrides { get; set; }

        /// <summary>
        /// Whether to disable HTTP compression for this MCP server. Enable this if the server does not support compressed responses.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_compression")]
        public bool? DisableCompression { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPServerConfigOutput" /> class.
        /// </summary>
        /// <param name="url">
        /// The URL of the MCP server, if this contains a secret please store as a workspace secret, otherwise store as a plain string. Must use https
        /// </param>
        /// <param name="name"></param>
        /// <param name="approvalPolicy">
        /// Defines the MCP server-level approval policy for tool execution.<br/>
        /// Default Value: require_approval_all
        /// </param>
        /// <param name="toolApprovalHashes">
        /// List of tool approval hashes for per-tool approval when approval_policy is REQUIRE_APPROVAL_PER_TOOL
        /// </param>
        /// <param name="transport">
        /// The transport type used to connect to the MCP server<br/>
        /// Default Value: SSE
        /// </param>
        /// <param name="secretToken">
        /// The secret token (Authorization header) stored as a workspace secret or in-place secret
        /// </param>
        /// <param name="requestHeaders">
        /// The headers included in the request
        /// </param>
        /// <param name="requestMeta">
        /// Entries sent in the MCP `_meta` field of tools/call requests. Values may be JSON scalars, or references to a workspace secret, dynamic variable, or environment variable resolved per call.
        /// </param>
        /// <param name="authConnection">
        /// Optional auth connection to use for authentication with this MCP server
        /// </param>
        /// <param name="description"></param>
        /// <param name="preToolSpeech">
        /// Controls whether the agent speaks before this tool is called. 'auto' (default) decides based on recent tool latency, 'force' always asks the agent to speak, 'off' fully opts out regardless of latency. Applies to every tool from this MCP server unless overridden per tool.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="interruptionMode">
        /// Controls whether the user can interrupt the agent around this tool call. 'allow' (default) lets the user interrupt at any time, 'disable_during_tool' suppresses interruptions only while the tool is running, 'disable_during_tool_and_turn' suppresses interruptions while the tool runs and for the agent response that follows it. Applies to every tool from this MCP server unless overridden per tool.<br/>
        /// Default Value: allow
        /// </param>
        /// <param name="toolCallSound">
        /// Predefined tool call sound type to play during tool execution for all tools from this MCP server
        /// </param>
        /// <param name="toolCallSoundBehavior">
        /// Determines when the tool call sound should play for all tools from this MCP server<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="executionMode">
        /// Determines when and how all tools from this MCP server execute: 'immediate' executes the tool right away when requested by the LLM, 'post_tool_speech' waits for the agent to finish speaking before executing, 'async' runs the tool in the background without blocking - best for long-running operations.<br/>
        /// Default Value: immediate
        /// </param>
        /// <param name="largeResultHandling">
        /// How the agent receives a result too large to keep in the conversation. With enabled true, the agent sees a preview and reads the parts it needs; with enabled false, it always gets the whole result. A new server that leaves this out gets enabled true. Applies to every tool from this MCP server unless overridden per tool.
        /// </param>
        /// <param name="responseTimeoutSecs">
        /// The maximum time in seconds to wait for each MCP tool call to complete. Must be between 5 and 300 seconds (inclusive).<br/>
        /// Default Value: 30
        /// </param>
        /// <param name="toolConfigOverrides">
        /// List of per-tool configuration overrides that override the server-level defaults for specific tools
        /// </param>
        /// <param name="disableCompression">
        /// Whether to disable HTTP compression for this MCP server. Enable this if the server does not support compressed responses.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MCPServerConfigOutput(
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.ConvAISecretLocator> url,
            string name,
            global::ElevenLabs.MCPApprovalPolicy? approvalPolicy,
            global::System.Collections.Generic.IList<global::ElevenLabs.MCPToolApprovalHash>? toolApprovalHashes,
            global::ElevenLabs.MCPServerTransport? transport,
            global::ElevenLabs.AnyOf<global::ElevenLabs.ConvAISecretLocator, global::ElevenLabs.ConvAIUserSecretDBModel>? secretToken,
            object? requestHeaders,
            object? requestMeta,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AuthConnectionLocator, global::ElevenLabs.EnvironmentAuthConnectionLocator>? authConnection,
            string? description,
            global::ElevenLabs.PreToolSpeechMode? preToolSpeech,
            global::ElevenLabs.ToolInterruptionMode? interruptionMode,
            global::ElevenLabs.ToolCallSoundType? toolCallSound,
            global::ElevenLabs.ToolCallSoundBehavior? toolCallSoundBehavior,
            global::ElevenLabs.ToolExecutionMode? executionMode,
            global::ElevenLabs.LargeResultHandling? largeResultHandling,
            int? responseTimeoutSecs,
            global::System.Collections.Generic.IList<global::ElevenLabs.MCPToolConfigOverrideOutput>? toolConfigOverrides,
            bool? disableCompression)
        {
            this.ApprovalPolicy = approvalPolicy;
            this.ToolApprovalHashes = toolApprovalHashes;
            this.Transport = transport;
            this.Url = url;
            this.SecretToken = secretToken;
            this.RequestHeaders = requestHeaders;
            this.RequestMeta = requestMeta;
            this.AuthConnection = authConnection;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.PreToolSpeech = preToolSpeech;
            this.InterruptionMode = interruptionMode;
            this.ToolCallSound = toolCallSound;
            this.ToolCallSoundBehavior = toolCallSoundBehavior;
            this.ExecutionMode = executionMode;
            this.LargeResultHandling = largeResultHandling;
            this.ResponseTimeoutSecs = responseTimeoutSecs;
            this.ToolConfigOverrides = toolConfigOverrides;
            this.DisableCompression = disableCompression;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPServerConfigOutput" /> class.
        /// </summary>
        public MCPServerConfigOutput()
        {
        }

    }
}