
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerLLMTokenUsage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charge_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.LLMChargeTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.LLMChargeType ChargeType { get; set; }

        /// <summary>
        /// The LLM, as on your usage invoice; null for resellers not billed per model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public global::ElevenLabs.Llm? Model { get; set; }

        /// <summary>
        /// Tokens.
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
        /// Initializes a new instance of the <see cref="ResellerLLMTokenUsage" /> class.
        /// </summary>
        /// <param name="chargeType"></param>
        /// <param name="quantity">
        /// Tokens.
        /// </param>
        /// <param name="model">
        /// The LLM, as on your usage invoice; null for resellers not billed per model.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerLLMTokenUsage(
            global::ElevenLabs.LLMChargeType chargeType,
            double quantity,
            global::ElevenLabs.Llm? model)
        {
            this.ChargeType = chargeType;
            this.Model = model;
            this.Quantity = quantity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerLLMTokenUsage" /> class.
        /// </summary>
        public ResellerLLMTokenUsage()
        {
        }

    }
}