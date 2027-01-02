
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedWorkflowStandaloneAgentNodeModel
    {
        /// <summary>
        /// Default Value: standalone_agent
        /// </summary>
        /// <default>"standalone_agent"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "standalone_agent";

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
        /// The ID of the agent to transfer the conversation to. None means transfer within the current agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? AgentId { get; set; }

        /// <summary>
        /// Optional branch ID for the target agent. None follows the target agent's traffic deployment, or uses its main branch when node_id is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branch_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? BranchId { get; set; }

        /// <summary>
        /// Optional target node ID in the destination agent's workflow. When set, the transfer starts at this node instead of the default entry node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? NodeId { get; set; }

        /// <summary>
        /// Artificial delay in milliseconds applied before transferring the conversation.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delay_ms")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld> DelayMs { get; set; }

        /// <summary>
        /// Optional message sent to the user before the transfer is initiated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? TransferMessage { get; set; }

        /// <summary>
        /// Whether to enable the transferred agent to send its configured first message after the transfer.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_transferred_agent_first_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> EnableTransferredAgentFirstMessage { get; set; }

        /// <summary>
        /// Defines whether TTS client overrides should be carried over to the transferred agent.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_client_tts_overrides")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> PreserveClientTtsOverrides { get; set; }

        /// <summary>
        /// Defines whether the base voice, TTS model and voice settings should be carried over to the transferred agent.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_voice_settings")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> PreserveVoiceSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowStandaloneAgentNodeModel" /> class.
        /// </summary>
        /// <param name="position">
        /// Position of the node in the workflow.
        /// </param>
        /// <param name="edgeOrder">
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </param>
        /// <param name="delayMs">
        /// Artificial delay in milliseconds applied before transferring the conversation.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="enableTransferredAgentFirstMessage">
        /// Whether to enable the transferred agent to send its configured first message after the transfer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="preserveClientTtsOverrides">
        /// Defines whether TTS client overrides should be carried over to the transferred agent.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="preserveVoiceSettings">
        /// Defines whether the base voice, TTS model and voice settings should be carried over to the transferred agent.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="label">
        /// Human-readable label for the node used throughout the UI.
        /// </param>
        /// <param name="agentId">
        /// The ID of the agent to transfer the conversation to. None means transfer within the current agent.
        /// </param>
        /// <param name="branchId">
        /// Optional branch ID for the target agent. None follows the target agent's traffic deployment, or uses its main branch when node_id is set.
        /// </param>
        /// <param name="nodeId">
        /// Optional target node ID in the destination agent's workflow. When set, the transfer starts at this node instead of the default entry node.
        /// </param>
        /// <param name="transferMessage">
        /// Optional message sent to the user before the transfer is initiated.
        /// </param>
        /// <param name="type">
        /// Default Value: standalone_agent
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedWorkflowStandaloneAgentNodeModel(
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld> position,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> edgeOrder,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld> delayMs,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> enableTransferredAgentFirstMessage,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> preserveClientTtsOverrides,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> preserveVoiceSettings,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? label,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? agentId,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? branchId,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? nodeId,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? transferMessage,
            string type = "standalone_agent")
        {
            this.Type = type;
            this.Label = label;
            this.Position = position;
            this.EdgeOrder = edgeOrder;
            this.AgentId = agentId;
            this.BranchId = branchId;
            this.NodeId = nodeId;
            this.DelayMs = delayMs;
            this.TransferMessage = transferMessage;
            this.EnableTransferredAgentFirstMessage = enableTransferredAgentFirstMessage;
            this.PreserveClientTtsOverrides = preserveClientTtsOverrides;
            this.PreserveVoiceSettings = preserveVoiceSettings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowStandaloneAgentNodeModel" /> class.
        /// </summary>
        public PermittedWorkflowStandaloneAgentNodeModel()
        {
        }

    }
}