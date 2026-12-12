
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateBulkOperationRequest
    {
        /// <summary>
        /// Which bulk operation each row runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Operation { get; set; }

        /// <summary>
        /// Client-generated key for this batch. Submitting the same key and rows again returns the batch already started; the same key with other rows gets 400 `idempotency_key_reused`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idempotency_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IdempotencyKey { get; set; }

        /// <summary>
        /// Every row is checked before any runs: one invalid row refuses the batch with a 400 listing each row's problem.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rows")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<object> Rows { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateBulkOperationRequest" /> class.
        /// </summary>
        /// <param name="operation">
        /// Which bulk operation each row runs.
        /// </param>
        /// <param name="idempotencyKey">
        /// Client-generated key for this batch. Submitting the same key and rows again returns the batch already started; the same key with other rows gets 400 `idempotency_key_reused`.
        /// </param>
        /// <param name="rows">
        /// Every row is checked before any runs: one invalid row refuses the batch with a 400 listing each row's problem.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateBulkOperationRequest(
            string operation,
            string idempotencyKey,
            global::System.Collections.Generic.IList<object> rows)
        {
            this.Operation = operation ?? throw new global::System.ArgumentNullException(nameof(operation));
            this.IdempotencyKey = idempotencyKey ?? throw new global::System.ArgumentNullException(nameof(idempotencyKey));
            this.Rows = rows ?? throw new global::System.ArgumentNullException(nameof(rows));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateBulkOperationRequest" /> class.
        /// </summary>
        public CreateBulkOperationRequest()
        {
        }

    }
}