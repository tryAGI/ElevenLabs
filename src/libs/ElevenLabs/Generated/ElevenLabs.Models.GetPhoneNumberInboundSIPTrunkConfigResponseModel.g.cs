
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetPhoneNumberInboundSIPTrunkConfigResponseModel
    {
        /// <summary>
        /// List of IP addresses that are allowed to use the trunk. Each item in the list can be an individual IP address or a Classless Inter-Domain Routing notation representing a CIDR block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_addresses")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedAddresses { get; set; }

        /// <summary>
        /// List of phone numbers that are allowed to use the trunk.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_numbers")]
        public global::System.Collections.Generic.IList<string>? AllowedNumbers { get; set; }

        /// <summary>
        /// Default Value: allowed
        /// </summary>
        /// <default>global::ElevenLabs.SIPMediaEncryptionEnum.Allowed</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_encryption")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.SIPMediaEncryptionEnumJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SIPMediaEncryptionEnum MediaEncryption { get; set; } = global::ElevenLabs.SIPMediaEncryptionEnum.Allowed;

        /// <summary>
        /// Whether authentication credentials are configured
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_auth_credentials")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasAuthCredentials { get; set; }

        /// <summary>
        /// SIP trunk username (if available)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// Domains of remote SIP servers used to validate TLS certificates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remote_domains")]
        public global::System.Collections.Generic.IList<string>? RemoteDomains { get; set; }

        /// <summary>
        /// Map of dynamic variable name to header name for attributes_to_headers
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attributes_to_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? AttributesToHeaders { get; set; }

        /// <summary>
        /// Whether a call starts only once the caller has confirmed the answer with a SIP ACK.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wait_for_ack")]
        public bool? WaitForAck { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPhoneNumberInboundSIPTrunkConfigResponseModel" /> class.
        /// </summary>
        /// <param name="allowedAddresses">
        /// List of IP addresses that are allowed to use the trunk. Each item in the list can be an individual IP address or a Classless Inter-Domain Routing notation representing a CIDR block.
        /// </param>
        /// <param name="mediaEncryption">
        /// Default Value: allowed
        /// </param>
        /// <param name="hasAuthCredentials">
        /// Whether authentication credentials are configured
        /// </param>
        /// <param name="allowedNumbers">
        /// List of phone numbers that are allowed to use the trunk.
        /// </param>
        /// <param name="username">
        /// SIP trunk username (if available)
        /// </param>
        /// <param name="remoteDomains">
        /// Domains of remote SIP servers used to validate TLS certificates.
        /// </param>
        /// <param name="attributesToHeaders">
        /// Map of dynamic variable name to header name for attributes_to_headers
        /// </param>
        /// <param name="waitForAck">
        /// Whether a call starts only once the caller has confirmed the answer with a SIP ACK.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPhoneNumberInboundSIPTrunkConfigResponseModel(
            global::System.Collections.Generic.IList<string> allowedAddresses,
            global::ElevenLabs.SIPMediaEncryptionEnum mediaEncryption,
            bool hasAuthCredentials,
            global::System.Collections.Generic.IList<string>? allowedNumbers,
            string? username,
            global::System.Collections.Generic.IList<string>? remoteDomains,
            global::System.Collections.Generic.Dictionary<string, string>? attributesToHeaders,
            bool? waitForAck)
        {
            this.AllowedAddresses = allowedAddresses ?? throw new global::System.ArgumentNullException(nameof(allowedAddresses));
            this.AllowedNumbers = allowedNumbers;
            this.MediaEncryption = mediaEncryption;
            this.HasAuthCredentials = hasAuthCredentials;
            this.Username = username;
            this.RemoteDomains = remoteDomains;
            this.AttributesToHeaders = attributesToHeaders;
            this.WaitForAck = waitForAck;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPhoneNumberInboundSIPTrunkConfigResponseModel" /> class.
        /// </summary>
        public GetPhoneNumberInboundSIPTrunkConfigResponseModel()
        {
        }

    }
}