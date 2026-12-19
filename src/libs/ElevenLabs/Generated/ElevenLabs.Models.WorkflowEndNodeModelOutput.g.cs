
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WorkflowEndNodeModelOutput
    {
        /// <summary>
        /// Default Value: end
        /// </summary>
        /// <default>"end"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "end";

        /// <summary>
        /// Human-readable label for the node used throughout the UI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Position of the node in the workflow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PositionOutput Position { get; set; }

        /// <summary>
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edge_order")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EdgeOrder { get; set; }

        /// <summary>
        /// Whether reaching this End node ends the conversation as a success or a failure.<br/>
        /// Default Value: success
        /// </summary>
        /// <default>global::ElevenLabs.WorkflowEndNodeOutcome.Success</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WorkflowEndNodeOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.WorkflowEndNodeOutcome Outcome { get; set; } = global::ElevenLabs.WorkflowEndNodeOutcome.Success;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowEndNodeModelOutput" /> class.
        /// </summary>
        /// <param name="position">
        /// Position of the node in the workflow.
        /// </param>
        /// <param name="edgeOrder">
        /// The ids of outgoing edges in the order they should be evaluated.
        /// </param>
        /// <param name="outcome">
        /// Whether reaching this End node ends the conversation as a success or a failure.<br/>
        /// Default Value: success
        /// </param>
        /// <param name="label">
        /// Human-readable label for the node used throughout the UI.
        /// </param>
        /// <param name="type">
        /// Default Value: end
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WorkflowEndNodeModelOutput(
            global::ElevenLabs.PositionOutput position,
            global::System.Collections.Generic.IList<string> edgeOrder,
            global::ElevenLabs.WorkflowEndNodeOutcome outcome,
            string? label,
            string type = "end")
        {
            this.Type = type;
            this.Label = label;
            this.Position = position ?? throw new global::System.ArgumentNullException(nameof(position));
            this.EdgeOrder = edgeOrder ?? throw new global::System.ArgumentNullException(nameof(edgeOrder));
            this.Outcome = outcome;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowEndNodeModelOutput" /> class.
        /// </summary>
        public WorkflowEndNodeModelOutput()
        {
        }

    }
}