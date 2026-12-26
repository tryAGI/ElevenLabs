
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentToolResponseFullPayloadStreamedEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_tool_response_full_payload")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AgentToolResponseFullPayloadClientEventData AgentToolResponseFullPayload { get; set; }

        /// <summary>
        /// Default Value: agent_tool_response_full_payload
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentToolResponseFullPayloadStreamedEvent" /> class.
        /// </summary>
        /// <param name="agentToolResponseFullPayload"></param>
        /// <param name="type">
        /// Default Value: agent_tool_response_full_payload
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentToolResponseFullPayloadStreamedEvent(
            global::ElevenLabs.AgentToolResponseFullPayloadClientEventData agentToolResponseFullPayload,
            string? type)
        {
            this.AgentToolResponseFullPayload = agentToolResponseFullPayload ?? throw new global::System.ArgumentNullException(nameof(agentToolResponseFullPayload));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentToolResponseFullPayloadStreamedEvent" /> class.
        /// </summary>
        public AgentToolResponseFullPayloadStreamedEvent()
        {
        }

    }
}