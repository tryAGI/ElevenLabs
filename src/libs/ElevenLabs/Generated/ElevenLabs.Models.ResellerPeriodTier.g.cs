
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerPeriodTier
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TierId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TierName { get; set; }

        /// <summary>
        /// Credits the shared pool granted, rollover included; null on a per-channel tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public double? Credits { get; set; }

        /// <summary>
        /// Allowances per channel; empty on a shared-pool tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel_pools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelPoolAllowance> ChannelPools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerPeriodTier" /> class.
        /// </summary>
        /// <param name="tierId"></param>
        /// <param name="tierName"></param>
        /// <param name="channelPools">
        /// Allowances per channel; empty on a shared-pool tier.
        /// </param>
        /// <param name="credits">
        /// Credits the shared pool granted, rollover included; null on a per-channel tier.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerPeriodTier(
            string tierId,
            string tierName,
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelPoolAllowance> channelPools,
            double? credits)
        {
            this.TierId = tierId ?? throw new global::System.ArgumentNullException(nameof(tierId));
            this.TierName = tierName ?? throw new global::System.ArgumentNullException(nameof(tierName));
            this.Credits = credits;
            this.ChannelPools = channelPools ?? throw new global::System.ArgumentNullException(nameof(channelPools));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerPeriodTier" /> class.
        /// </summary>
        public ResellerPeriodTier()
        {
        }

    }
}