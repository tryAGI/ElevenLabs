
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorTypeJsonConverter))]
        public global::ElevenLabs.PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminator(
            global::ElevenLabs.PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminator" /> class.
        /// </summary>
        public PermittedSIPColdConferenceTransferConfigCustomSipHeadersVariant1ItemDiscriminator()
        {
        }

    }
}