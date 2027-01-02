
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateStateToolSuccessModelInput
    {
        /// <summary>
        /// Default Value: update_state_success
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("result_type")]
        public string? ResultType { get; set; }

        /// <summary>
        /// Default Value: success
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updates")]
        public object? Updates { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolSuccessModelInput" /> class.
        /// </summary>
        /// <param name="resultType">
        /// Default Value: update_state_success
        /// </param>
        /// <param name="status">
        /// Default Value: success
        /// </param>
        /// <param name="updates"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateStateToolSuccessModelInput(
            string? resultType,
            string? status,
            object? updates)
        {
            this.ResultType = resultType;
            this.Status = status;
            this.Updates = updates;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolSuccessModelInput" /> class.
        /// </summary>
        public UpdateStateToolSuccessModelInput()
        {
        }

    }
}