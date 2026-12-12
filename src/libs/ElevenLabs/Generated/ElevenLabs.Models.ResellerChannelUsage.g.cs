
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerChannelUsage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.UsageChannelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.UsageChannel Channel { get; set; }

        /// <summary>
        /// Minutes, or messages for chat_message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Quantity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerChannelUsage" /> class.
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="quantity">
        /// Minutes, or messages for chat_message.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerChannelUsage(
            global::ElevenLabs.UsageChannel channel,
            double quantity)
        {
            this.Channel = channel;
            this.Quantity = quantity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerChannelUsage" /> class.
        /// </summary>
        public ResellerChannelUsage()
        {
        }

    }
}