
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProviderJsonConverter))]
        public global::ElevenLabs.PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider? Provider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminator" /> class.
        /// </summary>
        /// <param name="provider"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminator(
            global::ElevenLabs.PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider? provider)
        {
            this.Provider = provider;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminator" /> class.
        /// </summary>
        public PermittedGetAgentResponseModelPhoneNumbersVariant1ItemDiscriminator()
        {
        }

    }
}