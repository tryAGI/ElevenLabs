
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedLLMUsageCalculatorLLMResponseModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.LlmJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.Llm Llm { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("price_per_minute")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld> PricePerMinute { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("price_per_message")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld> PricePerMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedLLMUsageCalculatorLLMResponseModel" /> class.
        /// </summary>
        /// <param name="llm"></param>
        /// <param name="pricePerMinute"></param>
        /// <param name="pricePerMessage"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedLLMUsageCalculatorLLMResponseModel(
            global::ElevenLabs.Llm llm,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld> pricePerMinute,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld> pricePerMessage)
        {
            this.Llm = llm;
            this.PricePerMinute = pricePerMinute;
            this.PricePerMessage = pricePerMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedLLMUsageCalculatorLLMResponseModel" /> class.
        /// </summary>
        public PermittedLLMUsageCalculatorLLMResponseModel()
        {
        }

    }
}