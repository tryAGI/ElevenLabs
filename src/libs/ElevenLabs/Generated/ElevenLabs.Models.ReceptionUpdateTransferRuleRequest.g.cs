
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Request model for updating an existing transfer rule.
    /// </summary>
    public sealed partial class ReceptionUpdateTransferRuleRequest
    {
        /// <summary>
        /// Name of the transfer destination, e.g. 'Alvin' or 'Billing team'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        /// 'standard' dials phone_number. 'sip_refer' asks the caller's PBX to take the call to phone_number, sip_uri or extension; it needs a SIP trunk from a reseller that enabled SIP REFER.<br/>
        /// Default Value: standard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ReceptionTransferMethodJsonConverter))]
        public global::ElevenLabs.ReceptionTransferMethod? TransferMethod { get; set; }

        /// <summary>
        /// Number to transfer to. Without a country code it is dialed locally in the business's country, so include the country code for a number abroad. Required for a standard transfer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// SIP address to transfer to over SIP REFER.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sip_uri")]
        public string? SipUri { get; set; }

        /// <summary>
        /// Extension on the reseller's PBX to transfer to over SIP REFER, sent as sip:&lt;extension&gt;@&lt;the reseller's PBX domain&gt;.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extension")]
        public string? Extension { get; set; }

        /// <summary>
        /// What the caller does that triggers the transfer, e.g. 'The caller asks to speak to a human or to Alvin'. Describe only the trigger; do not restate the phone number or the word 'transfer'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Condition { get; set; }

        /// <summary>
        /// DTMF digits automatically played after the transfer destination picks up (e.g. '1' to answer a 'press 1 to accept' screen, or 'www1234' to key an extension after a pause). Valid characters are 0-9, *, #, w (0.5s pause) and W (1s pause). Twilio transfers only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_dial_digits")]
        public string? PostDialDigits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionUpdateTransferRuleRequest" /> class.
        /// </summary>
        /// <param name="label">
        /// Name of the transfer destination, e.g. 'Alvin' or 'Billing team'.
        /// </param>
        /// <param name="condition">
        /// What the caller does that triggers the transfer, e.g. 'The caller asks to speak to a human or to Alvin'. Describe only the trigger; do not restate the phone number or the word 'transfer'.
        /// </param>
        /// <param name="transferMethod">
        /// 'standard' dials phone_number. 'sip_refer' asks the caller's PBX to take the call to phone_number, sip_uri or extension; it needs a SIP trunk from a reseller that enabled SIP REFER.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="phoneNumber">
        /// Number to transfer to. Without a country code it is dialed locally in the business's country, so include the country code for a number abroad. Required for a standard transfer.
        /// </param>
        /// <param name="sipUri">
        /// SIP address to transfer to over SIP REFER.
        /// </param>
        /// <param name="extension">
        /// Extension on the reseller's PBX to transfer to over SIP REFER, sent as sip:&lt;extension&gt;@&lt;the reseller's PBX domain&gt;.
        /// </param>
        /// <param name="postDialDigits">
        /// DTMF digits automatically played after the transfer destination picks up (e.g. '1' to answer a 'press 1 to accept' screen, or 'www1234' to key an extension after a pause). Valid characters are 0-9, *, #, w (0.5s pause) and W (1s pause). Twilio transfers only.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionUpdateTransferRuleRequest(
            string label,
            string condition,
            global::ElevenLabs.ReceptionTransferMethod? transferMethod,
            string? phoneNumber,
            string? sipUri,
            string? extension,
            string? postDialDigits)
        {
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.TransferMethod = transferMethod;
            this.PhoneNumber = phoneNumber;
            this.SipUri = sipUri;
            this.Extension = extension;
            this.Condition = condition ?? throw new global::System.ArgumentNullException(nameof(condition));
            this.PostDialDigits = postDialDigits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionUpdateTransferRuleRequest" /> class.
        /// </summary>
        public ReceptionUpdateTransferRuleRequest()
        {
        }

    }
}