
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedWorkflowEdgeModelBackwardConditionVariant1Discriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorTypeJsonConverter))]
        public global::ElevenLabs.PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowEdgeModelBackwardConditionVariant1Discriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedWorkflowEdgeModelBackwardConditionVariant1Discriminator(
            global::ElevenLabs.PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowEdgeModelBackwardConditionVariant1Discriminator" /> class.
        /// </summary>
        public PermittedWorkflowEdgeModelBackwardConditionVariant1Discriminator()
        {
        }

    }
}