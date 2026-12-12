
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// An allowance; each of its channels draws one unit per minute or message.
    /// </summary>
    public sealed partial class ChannelPool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.UsageChannel> Channels { get; set; }

        /// <summary>
        /// Minutes for voice pools, messages for chat.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("included_units")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double IncludedUnits { get; set; }

        /// <summary>
        /// Shown per minute or message past the allowance; never billed by us. Null for a hard cap.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overage_price_per_unit_usd")]
        public double? OveragePricePerUnitUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelPool" /> class.
        /// </summary>
        /// <param name="channels"></param>
        /// <param name="includedUnits">
        /// Minutes for voice pools, messages for chat.
        /// </param>
        /// <param name="overagePricePerUnitUsd">
        /// Shown per minute or message past the allowance; never billed by us. Null for a hard cap.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChannelPool(
            global::System.Collections.Generic.IList<global::ElevenLabs.UsageChannel> channels,
            double includedUnits,
            double? overagePricePerUnitUsd)
        {
            this.Channels = channels ?? throw new global::System.ArgumentNullException(nameof(channels));
            this.IncludedUnits = includedUnits;
            this.OveragePricePerUnitUsd = overagePricePerUnitUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelPool" /> class.
        /// </summary>
        public ChannelPool()
        {
        }

    }
}