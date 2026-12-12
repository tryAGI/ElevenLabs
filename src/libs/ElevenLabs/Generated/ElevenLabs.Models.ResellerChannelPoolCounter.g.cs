
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerChannelPoolCounter
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.UsageChannel> Channels { get; set; }

        /// <summary>
        /// Minutes, or messages for chat.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("units_used")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double UnitsUsed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerChannelPoolCounter" /> class.
        /// </summary>
        /// <param name="channels"></param>
        /// <param name="unitsUsed">
        /// Minutes, or messages for chat.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerChannelPoolCounter(
            global::System.Collections.Generic.IList<global::ElevenLabs.UsageChannel> channels,
            double unitsUsed)
        {
            this.Channels = channels ?? throw new global::System.ArgumentNullException(nameof(channels));
            this.UnitsUsed = unitsUsed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerChannelPoolCounter" /> class.
        /// </summary>
        public ResellerChannelPoolCounter()
        {
        }

    }
}