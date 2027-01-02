
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedSIPColdConferenceTransferConfig
    {
        /// <summary>
        /// Custom SIP headers to include when transferring the call. Each header can be either a static value or a dynamic variable reference.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_sip_headers")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.CustomSipHeadersVariant1Item4>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.CustomSipHeadersVariant1Item4>, global::ElevenLabs.Withheld> CustomSipHeaders { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_destination")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TransferDestinationVariant17?, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.TransferDestinationVariant17?, global::ElevenLabs.Withheld> TransferDestination { get; set; }

        /// <summary>
        /// Default Value: sip_cold_conference_transfer
        /// </summary>
        /// <default>"sip_cold_conference_transfer"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sip_cold_conference_transfer";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSIPColdConferenceTransferConfig" /> class.
        /// </summary>
        /// <param name="customSipHeaders">
        /// Custom SIP headers to include when transferring the call. Each header can be either a static value or a dynamic variable reference.
        /// </param>
        /// <param name="transferDestination"></param>
        /// <param name="type">
        /// Default Value: sip_cold_conference_transfer
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedSIPColdConferenceTransferConfig(
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.CustomSipHeadersVariant1Item4>, global::ElevenLabs.Withheld> customSipHeaders,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TransferDestinationVariant17?, global::ElevenLabs.Withheld> transferDestination,
            string type = "sip_cold_conference_transfer")
        {
            this.CustomSipHeaders = customSipHeaders;
            this.TransferDestination = transferDestination;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSIPColdConferenceTransferConfig" /> class.
        /// </summary>
        public PermittedSIPColdConferenceTransferConfig()
        {
        }

    }
}