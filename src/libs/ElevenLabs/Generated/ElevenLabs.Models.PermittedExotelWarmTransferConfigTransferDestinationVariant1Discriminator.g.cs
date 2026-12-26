
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedExotelWarmTransferConfigTransferDestinationVariant1Discriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorTypeJsonConverter))]
        public global::ElevenLabs.PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedExotelWarmTransferConfigTransferDestinationVariant1Discriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedExotelWarmTransferConfigTransferDestinationVariant1Discriminator(
            global::ElevenLabs.PermittedExotelWarmTransferConfigTransferDestinationVariant1DiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedExotelWarmTransferConfigTransferDestinationVariant1Discriminator" /> class.
        /// </summary>
        public PermittedExotelWarmTransferConfigTransferDestinationVariant1Discriminator()
        {
        }

    }
}