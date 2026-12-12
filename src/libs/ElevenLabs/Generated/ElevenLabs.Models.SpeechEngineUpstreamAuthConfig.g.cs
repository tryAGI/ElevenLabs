
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Public verification metadata for authenticating inbound Speech Engine connections from ElevenLabs.
    /// </summary>
    public sealed partial class SpeechEngineUpstreamAuthConfig
    {
        /// <summary>
        /// Expected JWT `iss` claim for `X-ElevenLabs-Speech-Engine-Signature` tokens minted by this stack for the workspace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        public string? Issuer { get; set; }

        /// <summary>
        /// Active ML-DSA-44 public JWKs (RFC 9964 `kty: AKP`) used to verify the ML-DSA-44 JWT carried in the `X-ElevenLabs-Speech-Engine-Signature` header on inbound Speech Engine WebSocket connections.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keys")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.SpeechEnginePublicJwk>? Keys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechEngineUpstreamAuthConfig" /> class.
        /// </summary>
        /// <param name="issuer">
        /// Expected JWT `iss` claim for `X-ElevenLabs-Speech-Engine-Signature` tokens minted by this stack for the workspace.
        /// </param>
        /// <param name="keys">
        /// Active ML-DSA-44 public JWKs (RFC 9964 `kty: AKP`) used to verify the ML-DSA-44 JWT carried in the `X-ElevenLabs-Speech-Engine-Signature` header on inbound Speech Engine WebSocket connections.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechEngineUpstreamAuthConfig(
            string? issuer,
            global::System.Collections.Generic.IList<global::ElevenLabs.SpeechEnginePublicJwk>? keys)
        {
            this.Issuer = issuer;
            this.Keys = keys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechEngineUpstreamAuthConfig" /> class.
        /// </summary>
        public SpeechEngineUpstreamAuthConfig()
        {
        }

    }
}