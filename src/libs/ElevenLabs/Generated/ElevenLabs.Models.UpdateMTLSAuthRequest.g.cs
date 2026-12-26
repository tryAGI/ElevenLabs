
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateMTLSAuthRequest
    {
        /// <summary>
        /// Default Value: mtls
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_type")]
        public string? AuthType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_certificate")]
        public string? ClientCertificate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_key")]
        public string? ClientKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ca_certificate")]
        public string? CaCertificate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key_passphrase")]
        public string? KeyPassphrase { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMTLSAuthRequest" /> class.
        /// </summary>
        /// <param name="authType">
        /// Default Value: mtls
        /// </param>
        /// <param name="provider"></param>
        /// <param name="clientCertificate"></param>
        /// <param name="clientKey"></param>
        /// <param name="caCertificate"></param>
        /// <param name="keyPassphrase"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateMTLSAuthRequest(
            string? authType,
            string? provider,
            string? clientCertificate,
            string? clientKey,
            string? caCertificate,
            string? keyPassphrase)
        {
            this.AuthType = authType;
            this.Provider = provider;
            this.ClientCertificate = clientCertificate;
            this.ClientKey = clientKey;
            this.CaCertificate = caCertificate;
            this.KeyPassphrase = keyPassphrase;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMTLSAuthRequest" /> class.
        /// </summary>
        public UpdateMTLSAuthRequest()
        {
        }

    }
}