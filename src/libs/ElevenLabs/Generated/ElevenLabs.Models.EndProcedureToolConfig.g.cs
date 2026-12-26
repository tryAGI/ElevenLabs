
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EndProcedureToolConfig
    {
        /// <summary>
        /// Default Value: end_procedure
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_tool_type")]
        public string? SystemToolType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("procedures")]
        public object? Procedures { get; set; }

        /// <summary>
        /// Default Value: continue
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completion_behavior")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.EndProcedureCompletionBehaviorJsonConverter))]
        public global::ElevenLabs.EndProcedureCompletionBehavior? CompletionBehavior { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EndProcedureToolConfig" /> class.
        /// </summary>
        /// <param name="systemToolType">
        /// Default Value: end_procedure
        /// </param>
        /// <param name="procedures"></param>
        /// <param name="completionBehavior">
        /// Default Value: continue
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EndProcedureToolConfig(
            string? systemToolType,
            object? procedures,
            global::ElevenLabs.EndProcedureCompletionBehavior? completionBehavior)
        {
            this.SystemToolType = systemToolType;
            this.Procedures = procedures;
            this.CompletionBehavior = completionBehavior;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EndProcedureToolConfig" /> class.
        /// </summary>
        public EndProcedureToolConfig()
        {
        }

    }
}