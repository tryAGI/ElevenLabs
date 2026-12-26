
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedWorkflowEdgeModel
    {
        /// <summary>
        /// ID of the source node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld> Source { get; set; }

        /// <summary>
        /// ID of the target node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld> Target { get; set; }

        /// <summary>
        /// Condition that must be met for the edge to be traversed in the forward direction (source to target).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("forward_condition")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.ForwardConditionVariant13?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.ForwardConditionVariant13?, global::ElevenLabs.Withheld>? ForwardCondition { get; set; }

        /// <summary>
        /// Condition that must be met for the edge to be traversed in the backward direction (target to source).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backward_condition")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.BackwardConditionVariant13?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.BackwardConditionVariant13?, global::ElevenLabs.Withheld>? BackwardCondition { get; set; }

        /// <summary>
        /// Points the edge is routed through between its source and target, in order. Layout only, no effect on execution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reroutes")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.PermittedPosition>, global::ElevenLabs.Withheld>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.PermittedPosition>, global::ElevenLabs.Withheld> Reroutes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowEdgeModel" /> class.
        /// </summary>
        /// <param name="source">
        /// ID of the source node.
        /// </param>
        /// <param name="target">
        /// ID of the target node.
        /// </param>
        /// <param name="reroutes">
        /// Points the edge is routed through between its source and target, in order. Layout only, no effect on execution.
        /// </param>
        /// <param name="forwardCondition">
        /// Condition that must be met for the edge to be traversed in the forward direction (source to target).
        /// </param>
        /// <param name="backwardCondition">
        /// Condition that must be met for the edge to be traversed in the backward direction (target to source).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedWorkflowEdgeModel(
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld> source,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld> target,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.PermittedPosition>, global::ElevenLabs.Withheld> reroutes,
            global::ElevenLabs.AnyOf<global::ElevenLabs.ForwardConditionVariant13?, global::ElevenLabs.Withheld>? forwardCondition,
            global::ElevenLabs.AnyOf<global::ElevenLabs.BackwardConditionVariant13?, global::ElevenLabs.Withheld>? backwardCondition)
        {
            this.Source = source;
            this.Target = target;
            this.ForwardCondition = forwardCondition;
            this.BackwardCondition = backwardCondition;
            this.Reroutes = reroutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedWorkflowEdgeModel" /> class.
        /// </summary>
        public PermittedWorkflowEdgeModel()
        {
        }

    }
}