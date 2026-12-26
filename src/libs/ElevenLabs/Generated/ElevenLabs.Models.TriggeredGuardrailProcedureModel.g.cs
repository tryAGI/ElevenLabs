
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The procedure that defines a triggered guardrail.
    /// </summary>
    public sealed partial class TriggeredGuardrailProcedureModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("procedure_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProcedureId { get; set; }

        /// <summary>
        /// The procedure version the guardrail came from. Not set for draft procedures.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        public string? VersionId { get; set; }

        /// <summary>
        /// The procedure's name in that version. It can change between versions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("procedure_name")]
        public string? ProcedureName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TriggeredGuardrailProcedureModel" /> class.
        /// </summary>
        /// <param name="procedureId"></param>
        /// <param name="versionId">
        /// The procedure version the guardrail came from. Not set for draft procedures.
        /// </param>
        /// <param name="procedureName">
        /// The procedure's name in that version. It can change between versions.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TriggeredGuardrailProcedureModel(
            string procedureId,
            string? versionId,
            string? procedureName)
        {
            this.ProcedureId = procedureId ?? throw new global::System.ArgumentNullException(nameof(procedureId));
            this.VersionId = versionId;
            this.ProcedureName = procedureName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TriggeredGuardrailProcedureModel" /> class.
        /// </summary>
        public TriggeredGuardrailProcedureModel()
        {
        }

    }
}