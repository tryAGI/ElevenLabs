
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedExotelColdBlindTransferConfigTransferDestinationVariant1Discriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorTypeJsonConverter))]
        public global::ElevenLabs.PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedExotelColdBlindTransferConfigTransferDestinationVariant1Discriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedExotelColdBlindTransferConfigTransferDestinationVariant1Discriminator(
            global::ElevenLabs.PermittedExotelColdBlindTransferConfigTransferDestinationVariant1DiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedExotelColdBlindTransferConfigTransferDestinationVariant1Discriminator" /> class.
        /// </summary>
        public PermittedExotelColdBlindTransferConfigTransferDestinationVariant1Discriminator()
        {
        }

    }
}