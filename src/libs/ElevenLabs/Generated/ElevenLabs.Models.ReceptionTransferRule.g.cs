
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// A configured phone number that the agent can transfer calls to.
    /// </summary>
    public sealed partial class ReceptionTransferRule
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
        /// ID of the transfer rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// When the transfer rule was created, as a Unix timestamp in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at_unix")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter))]
        public global::System.DateTimeOffset? CreatedAtUnix { get; set; }

        /// <summary>
        /// When the transfer rule was last edited, as a Unix timestamp in seconds; unset until its first edit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at_unix")]
        public global::System.DateTimeOffset? UpdatedAtUnix { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionTransferRule" /> class.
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
        /// <param name="id">
        /// ID of the transfer rule.
        /// </param>
        /// <param name="createdAtUnix">
        /// When the transfer rule was created, as a Unix timestamp in seconds.
        /// </param>
        /// <param name="updatedAtUnix">
        /// When the transfer rule was last edited, as a Unix timestamp in seconds; unset until its first edit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionTransferRule(
            string label,
            string condition,
            global::ElevenLabs.ReceptionTransferMethod? transferMethod,
            string? phoneNumber,
            string? sipUri,
            string? extension,
            string? postDialDigits,
            string? id,
            global::System.DateTimeOffset? createdAtUnix,
            global::System.DateTimeOffset? updatedAtUnix)
        {
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.TransferMethod = transferMethod;
            this.PhoneNumber = phoneNumber;
            this.SipUri = sipUri;
            this.Extension = extension;
            this.Condition = condition ?? throw new global::System.ArgumentNullException(nameof(condition));
            this.PostDialDigits = postDialDigits;
            this.Id = id;
            this.CreatedAtUnix = createdAtUnix;
            this.UpdatedAtUnix = updatedAtUnix;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionTransferRule" /> class.
        /// </summary>
        public ReceptionTransferRule()
        {
        }

    }
}