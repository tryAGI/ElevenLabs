
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerReceptionistUsage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelUsage> Channels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerLLMTokenUsage> LlmTokens { get; set; }

        /// <summary>
        /// The receptionist; null for usage recorded before receptionists were stored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerReceptionistUsage" /> class.
        /// </summary>
        /// <param name="channels"></param>
        /// <param name="llmTokens"></param>
        /// <param name="agentId">
        /// The receptionist; null for usage recorded before receptionists were stored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerReceptionistUsage(
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelUsage> channels,
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerLLMTokenUsage> llmTokens,
            string? agentId)
        {
            this.Channels = channels ?? throw new global::System.ArgumentNullException(nameof(channels));
            this.LlmTokens = llmTokens ?? throw new global::System.ArgumentNullException(nameof(llmTokens));
            this.AgentId = agentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerReceptionistUsage" /> class.
        /// </summary>
        public ResellerReceptionistUsage()
        {
        }

    }
}