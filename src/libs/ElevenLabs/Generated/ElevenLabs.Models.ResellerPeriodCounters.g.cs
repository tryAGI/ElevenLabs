
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerPeriodCounters
    {
        /// <summary>
        /// Null on a per-channel tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits_used")]
        public double? CreditsUsed { get; set; }

        /// <summary>
        /// Credits past the allowance billed as overage; null on a per-channel tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overage_credits")]
        public double? OverageCredits { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel_pools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelPoolCounter> ChannelPools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerPeriodCounters" /> class.
        /// </summary>
        /// <param name="channelPools"></param>
        /// <param name="creditsUsed">
        /// Null on a per-channel tier.
        /// </param>
        /// <param name="overageCredits">
        /// Credits past the allowance billed as overage; null on a per-channel tier.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerPeriodCounters(
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelPoolCounter> channelPools,
            double? creditsUsed,
            double? overageCredits)
        {
            this.CreditsUsed = creditsUsed;
            this.OverageCredits = overageCredits;
            this.ChannelPools = channelPools ?? throw new global::System.ArgumentNullException(nameof(channelPools));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerPeriodCounters" /> class.
        /// </summary>
        public ResellerPeriodCounters()
        {
        }

    }
}