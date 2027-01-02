
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ContextUsageClientEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_usage_event")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ContextUsageClientEventData ContextUsageEvent { get; set; }

        /// <summary>
        /// Default Value: context_usage
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextUsageClientEvent" /> class.
        /// </summary>
        /// <param name="contextUsageEvent"></param>
        /// <param name="type">
        /// Default Value: context_usage
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContextUsageClientEvent(
            global::ElevenLabs.ContextUsageClientEventData contextUsageEvent,
            string? type)
        {
            this.ContextUsageEvent = contextUsageEvent ?? throw new global::System.ArgumentNullException(nameof(contextUsageEvent));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextUsageClientEvent" /> class.
        /// </summary>
        public ContextUsageClientEvent()
        {
        }

    }
}