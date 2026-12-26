
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedWorkflowPhoneNumberNodeModel
    {
        /// <summary>
        /// Custom SIP headers to include when transferring the call. Each header can be either a static value or a dynamic variable reference.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_sip_headers")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.CustomSipHeadersVariant1Item3>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.CustomSipHeadersVariant1Item3>, global::ElevenLabs.Withheld> CustomSipHeaders { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_destination")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TransferDestinationVariant14?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.TransferDestinationVariant14?, global::ElevenLabs.Withheld> TransferDestination { get; set; }

        /// <summary>
        /// Default Value: conference
        /// </summary>
        /// <default>global::ElevenLabs.TransferTypeEnum.Conference</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TransferTypeEnum?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.TransferTypeEnum?, global::ElevenLabs.Withheld> TransferType { get; set; } = global::ElevenLabs.TransferTypeEnum.Conference;

        /// <summary>
        /// When True, a ringing tone is played on the original call leg while a SIP REFER transfer completes. The tone is carried over RTP to the SIP peer executing the REFER, so disable this if the receiving system (e.g. an SBC or contact center) should not hear it. When disabled the caller hears silence until the transfer completes. SIP REFER transfers only.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sip_refer_play_dialtone")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> SipReferPlayDialtone { get; set; }

        /// <summary>
        /// User-to-User Information (RFC 7433) to attach to SIP REFER transfers. Carries call context such as CRM identifiers or escalation reason across the transfer boundary.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uui")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.UUITransferConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.UUITransferConfig, global::ElevenLabs.Withheld>? Uui { get; set; }

        /// <summary>
        /// DTMF digits to send after call connects (e.g., 'ww1234' for extension). Can be either a static value or a dynamic variable reference. Use 'w' for 0.5s pause. Only supported for Twilio transfers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_dial_digits")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PostDialDigitsVariant17?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PostDialDigitsVariant17?, global::ElevenLabs.Withheld>? PostDialDigits { get; set; }

        /// <summary>
        /// Default Value: phone_number
        /// </summary>
        /// <default>"phone_number"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "phone_number";

        /// <summary>
        /// Human-readable label for the node used throughout the UI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? Label { get; set; }

        /// <summary>
        /// Position of the node in the workflow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld> Position { get; set; }

        /// <summary>
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edge_order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> EdgeOrder { get; set; }

        /// <summary>
        /// Per-provider transfer configuration. Mutually exclusive with a non-empty `transfer_destination`: when present, the configuration matching the call's telephony provider is executed and the legacy transfer fields are ignored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_configs")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.ProviderConfigsVariant1Item>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.ProviderConfigsVariant1Item>, global::ElevenLabs.Withheld> ProviderConfigs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowPhoneNumberNodeModel" /> class.
        /// </summary>
        /// <param name="customSipHeaders">
        /// Custom SIP headers to include when transferring the call. Each header can be either a static value or a dynamic variable reference.
        /// </param>
        /// <param name="transferDestination"></param>
        /// <param name="transferType">
        /// Default Value: conference
        /// </param>
        /// <param name="sipReferPlayDialtone">
        /// When True, a ringing tone is played on the original call leg while a SIP REFER transfer completes. The tone is carried over RTP to the SIP peer executing the REFER, so disable this if the receiving system (e.g. an SBC or contact center) should not hear it. When disabled the caller hears silence until the transfer completes. SIP REFER transfers only.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="position">
        /// Position of the node in the workflow.
        /// </param>
        /// <param name="edgeOrder">
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </param>
        /// <param name="providerConfigs">
        /// Per-provider transfer configuration. Mutually exclusive with a non-empty `transfer_destination`: when present, the configuration matching the call's telephony provider is executed and the legacy transfer fields are ignored.
        /// </param>
        /// <param name="uui">
        /// User-to-User Information (RFC 7433) to attach to SIP REFER transfers. Carries call context such as CRM identifiers or escalation reason across the transfer boundary.
        /// </param>
        /// <param name="postDialDigits">
        /// DTMF digits to send after call connects (e.g., 'ww1234' for extension). Can be either a static value or a dynamic variable reference. Use 'w' for 0.5s pause. Only supported for Twilio transfers.
        /// </param>
        /// <param name="label">
        /// Human-readable label for the node used throughout the UI.
        /// </param>
        /// <param name="type">
        /// Default Value: phone_number
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedWorkflowPhoneNumberNodeModel(
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.CustomSipHeadersVariant1Item3>, global::ElevenLabs.Withheld> customSipHeaders,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TransferDestinationVariant14?, global::ElevenLabs.Withheld> transferDestination,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TransferTypeEnum?, global::ElevenLabs.Withheld> transferType,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld> sipReferPlayDialtone,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedPosition, global::ElevenLabs.Withheld> position,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<string>, global::ElevenLabs.Withheld> edgeOrder,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.ProviderConfigsVariant1Item>, global::ElevenLabs.Withheld> providerConfigs,
            global::ElevenLabs.AnyOf<global::ElevenLabs.UUITransferConfig, global::ElevenLabs.Withheld>? uui,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PostDialDigitsVariant17?, global::ElevenLabs.Withheld>? postDialDigits,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? label,
            string type = "phone_number")
        {
            this.CustomSipHeaders = customSipHeaders;
            this.TransferDestination = transferDestination;
            this.TransferType = transferType;
            this.SipReferPlayDialtone = sipReferPlayDialtone;
            this.Uui = uui;
            this.PostDialDigits = postDialDigits;
            this.Type = type;
            this.Label = label;
            this.Position = position;
            this.EdgeOrder = edgeOrder;
            this.ProviderConfigs = providerConfigs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowPhoneNumberNodeModel" /> class.
        /// </summary>
        public PermittedWorkflowPhoneNumberNodeModel()
        {
        }

    }
}