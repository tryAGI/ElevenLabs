
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WorkflowStandaloneAgentNodeModelOutput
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
        public string? Label { get; set; }

        /// <summary>
        /// Position of the node in the workflow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PositionOutput Position { get; set; }

        /// <summary>
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edge_order")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EdgeOrder { get; set; }

        /// <summary>
        /// The ID of the agent to transfer the conversation to. None means transfer within the current agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Optional branch ID for the target agent. None follows the target agent's traffic deployment, or uses its main branch when node_id is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branch_id")]
        public string? BranchId { get; set; }

        /// <summary>
        /// Optional target node ID in the destination agent's workflow. When set, the transfer starts at this node instead of the default entry node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_id")]
        public string? NodeId { get; set; }

        /// <summary>
        /// Artificial delay in milliseconds applied before transferring the conversation.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delay_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int DelayMs { get; set; }

        /// <summary>
        /// Optional message sent to the user before the transfer is initiated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_message")]
        public string? TransferMessage { get; set; }

        /// <summary>
        /// Whether to enable the transferred agent to send its configured first message after the transfer.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_transferred_agent_first_message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnableTransferredAgentFirstMessage { get; set; }

        /// <summary>
        /// Defines whether TTS client overrides should be carried over to the transferred agent.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_client_tts_overrides")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PreserveClientTtsOverrides { get; set; }

        /// <summary>
        /// Defines whether the base voice, TTS model and voice settings should be carried over to the transferred agent.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_voice_settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PreserveVoiceSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowStandaloneAgentNodeModelOutput" /> class.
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
        public WorkflowStandaloneAgentNodeModelOutput(
            global::ElevenLabs.PositionOutput position,
            global::System.Collections.Generic.IList<string> edgeOrder,
            int delayMs,
            bool enableTransferredAgentFirstMessage,
            bool preserveClientTtsOverrides,
            bool preserveVoiceSettings,
            string? label,
            string? agentId,
            string? branchId,
            string? nodeId,
            string? transferMessage,
            string type = "standalone_agent")
        {
            this.Type = type;
            this.Label = label;
            this.Position = position ?? throw new global::System.ArgumentNullException(nameof(position));
            this.EdgeOrder = edgeOrder ?? throw new global::System.ArgumentNullException(nameof(edgeOrder));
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
        /// Initializes a new instance of the <see cref="WorkflowStandaloneAgentNodeModelOutput" /> class.
        /// </summary>
        public WorkflowStandaloneAgentNodeModelOutput()
        {
        }

    }
}