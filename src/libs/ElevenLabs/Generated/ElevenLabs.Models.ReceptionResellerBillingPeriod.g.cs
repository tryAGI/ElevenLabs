
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionResellerBillingPeriod
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billing_cycle_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingCycleId { get; set; }

        /// <summary>
        /// An annual term has one period per monthly allowance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billing_period")]
        public global::ElevenLabs.BillingPeriod? BillingPeriod { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_unix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int StartUnix { get; set; }

        /// <summary>
        /// When the period closed; earlier than scheduled after a tier change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_unix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EndUnix { get; set; }

        /// <summary>
        /// Why a period ended. Stripe values map from ``invoice.billing_reason``.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("closed_by")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ReceptionGrantReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ReceptionGrantReason ClosedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ResellerPeriodTier Tier { get; set; }

        /// <summary>
        /// As of the close.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("counters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ResellerPeriodCounters Counters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionResellerBillingPeriod" /> class.
        /// </summary>
        /// <param name="billingCycleId"></param>
        /// <param name="startUnix"></param>
        /// <param name="endUnix">
        /// When the period closed; earlier than scheduled after a tier change.
        /// </param>
        /// <param name="closedBy">
        /// Why a period ended. Stripe values map from ``invoice.billing_reason``.
        /// </param>
        /// <param name="tier"></param>
        /// <param name="counters">
        /// As of the close.
        /// </param>
        /// <param name="billingPeriod">
        /// An annual term has one period per monthly allowance.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionResellerBillingPeriod(
            string billingCycleId,
            int startUnix,
            int endUnix,
            global::ElevenLabs.ReceptionGrantReason closedBy,
            global::ElevenLabs.ResellerPeriodTier tier,
            global::ElevenLabs.ResellerPeriodCounters counters,
            global::ElevenLabs.BillingPeriod? billingPeriod)
        {
            this.BillingCycleId = billingCycleId ?? throw new global::System.ArgumentNullException(nameof(billingCycleId));
            this.BillingPeriod = billingPeriod;
            this.StartUnix = startUnix;
            this.EndUnix = endUnix;
            this.ClosedBy = closedBy;
            this.Tier = tier ?? throw new global::System.ArgumentNullException(nameof(tier));
            this.Counters = counters ?? throw new global::System.ArgumentNullException(nameof(counters));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionResellerBillingPeriod" /> class.
        /// </summary>
        public ReceptionResellerBillingPeriod()
        {
        }

    }
}