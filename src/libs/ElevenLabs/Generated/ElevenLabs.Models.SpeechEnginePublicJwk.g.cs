
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// RFC 9964 public AKP JWK for verifying upstream Speech Engine ML-DSA-44 JWTs.
    /// </summary>
    public sealed partial class SpeechEnginePublicJwk
    {
        /// <summary>
        /// Key identifier matching the JWT header `kid`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Kid { get; set; }

        /// <summary>
        /// JSON Web Key type (RFC 9964 Algorithm Key Pair).<br/>
        /// Default Value: AKP
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kty")]
        public string? Kty { get; set; }

        /// <summary>
        /// JWT signing algorithm (NIST FIPS 204 / RFC 9964).<br/>
        /// Default Value: ML-DSA-44
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alg")]
        public string? Alg { get; set; }

        /// <summary>
        /// Public key use.<br/>
        /// Default Value: sig
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use")]
        public string? Use { get; set; }

        /// <summary>
        /// Base64url-encoded 1,312-byte ML-DSA-44 public key (NIST FIPS 204 / RFC 9964).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pub")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pub { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechEnginePublicJwk" /> class.
        /// </summary>
        /// <param name="kid">
        /// Key identifier matching the JWT header `kid`.
        /// </param>
        /// <param name="pub">
        /// Base64url-encoded 1,312-byte ML-DSA-44 public key (NIST FIPS 204 / RFC 9964).
        /// </param>
        /// <param name="kty">
        /// JSON Web Key type (RFC 9964 Algorithm Key Pair).<br/>
        /// Default Value: AKP
        /// </param>
        /// <param name="alg">
        /// JWT signing algorithm (NIST FIPS 204 / RFC 9964).<br/>
        /// Default Value: ML-DSA-44
        /// </param>
        /// <param name="use">
        /// Public key use.<br/>
        /// Default Value: sig
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechEnginePublicJwk(
            string kid,
            string pub,
            string? kty,
            string? alg,
            string? use)
        {
            this.Kid = kid ?? throw new global::System.ArgumentNullException(nameof(kid));
            this.Kty = kty;
            this.Alg = alg;
            this.Use = use;
            this.Pub = pub ?? throw new global::System.ArgumentNullException(nameof(pub));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechEnginePublicJwk" /> class.
        /// </summary>
        public SpeechEnginePublicJwk()
        {
        }

    }
}