
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The conversation's usage, in the same shape as the usage API.
    /// </summary>
    public sealed partial class ReceptionConversationUsage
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
        /// Where the usage stood against the plan's allowance; null when the conversation drew nothing or ended before this was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        public global::ElevenLabs.ReceptionUsageState? State { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationUsage" /> class.
        /// </summary>
        /// <param name="channels"></param>
        /// <param name="llmTokens"></param>
        /// <param name="state">
        /// Where the usage stood against the plan's allowance; null when the conversation drew nothing or ended before this was recorded.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionConversationUsage(
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelUsage> channels,
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerLLMTokenUsage> llmTokens,
            global::ElevenLabs.ReceptionUsageState? state)
        {
            this.Channels = channels ?? throw new global::System.ArgumentNullException(nameof(channels));
            this.LlmTokens = llmTokens ?? throw new global::System.ArgumentNullException(nameof(llmTokens));
            this.State = state;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationUsage" /> class.
        /// </summary>
        public ReceptionConversationUsage()
        {
        }

    }
}