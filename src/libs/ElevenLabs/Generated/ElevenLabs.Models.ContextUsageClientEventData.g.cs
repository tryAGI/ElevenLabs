
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ContextUsageClientEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EventId { get; set; }

        /// <summary>
        /// Identifier of the LLM whose context window is reported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Prompt size of the turn's last LLM generation in provider tokens (uncached input plus cache reads and writes).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ContextTokens { get; set; }

        /// <summary>
        /// The model's maximum context window size in tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_limit_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ContextLimitTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextUsageClientEventData" /> class.
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="model">
        /// Identifier of the LLM whose context window is reported.
        /// </param>
        /// <param name="contextTokens">
        /// Prompt size of the turn's last LLM generation in provider tokens (uncached input plus cache reads and writes).
        /// </param>
        /// <param name="contextLimitTokens">
        /// The model's maximum context window size in tokens.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContextUsageClientEventData(
            int eventId,
            string model,
            int contextTokens,
            int contextLimitTokens)
        {
            this.EventId = eventId;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.ContextTokens = contextTokens;
            this.ContextLimitTokens = contextLimitTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextUsageClientEventData" /> class.
        /// </summary>
        public ContextUsageClientEventData()
        {
        }

    }
}