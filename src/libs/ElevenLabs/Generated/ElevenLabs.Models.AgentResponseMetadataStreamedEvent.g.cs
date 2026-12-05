
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentResponseMetadataStreamedEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_response_metadata_event")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AgentResponseMetadataClientEventData AgentResponseMetadataEvent { get; set; }

        /// <summary>
        /// Default Value: agent_response_metadata
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentResponseMetadataStreamedEvent" /> class.
        /// </summary>
        /// <param name="agentResponseMetadataEvent"></param>
        /// <param name="type">
        /// Default Value: agent_response_metadata
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentResponseMetadataStreamedEvent(
            global::ElevenLabs.AgentResponseMetadataClientEventData agentResponseMetadataEvent,
            string? type)
        {
            this.AgentResponseMetadataEvent = agentResponseMetadataEvent ?? throw new global::System.ArgumentNullException(nameof(agentResponseMetadataEvent));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentResponseMetadataStreamedEvent" /> class.
        /// </summary>
        public AgentResponseMetadataStreamedEvent()
        {
        }

    }
}