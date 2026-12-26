
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedSystemToolConfigParamsDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_tool_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedSystemToolConfigParamsDiscriminatorSystemToolTypeJsonConverter))]
        public global::ElevenLabs.PermittedSystemToolConfigParamsDiscriminatorSystemToolType? SystemToolType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSystemToolConfigParamsDiscriminator" /> class.
        /// </summary>
        /// <param name="systemToolType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedSystemToolConfigParamsDiscriminator(
            global::ElevenLabs.PermittedSystemToolConfigParamsDiscriminatorSystemToolType? systemToolType)
        {
            this.SystemToolType = systemToolType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedSystemToolConfigParamsDiscriminator" /> class.
        /// </summary>
        public PermittedSystemToolConfigParamsDiscriminator()
        {
        }

    }
}