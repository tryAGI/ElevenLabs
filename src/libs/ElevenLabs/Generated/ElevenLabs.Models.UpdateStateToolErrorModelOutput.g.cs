
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateStateToolErrorModelOutput
    {
        /// <summary>
        /// Default Value: update_state_error
        /// </summary>
        /// <default>"update_state_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("result_type")]
        public string ResultType { get; set; } = "update_state_error";

        /// <summary>
        /// Default Value: error
        /// </summary>
        /// <default>"error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "error";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolErrorModelOutput" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="resultType">
        /// Default Value: update_state_error
        /// </param>
        /// <param name="status">
        /// Default Value: error
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateStateToolErrorModelOutput(
            string error,
            string resultType = "update_state_error",
            string status = "error")
        {
            this.ResultType = resultType;
            this.Status = status;
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolErrorModelOutput" /> class.
        /// </summary>
        public UpdateStateToolErrorModelOutput()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UpdateStateToolErrorModelOutput"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UpdateStateToolErrorModelOutput FromError(string error)
        {
            return new UpdateStateToolErrorModelOutput
            {
                Error = error,
            };
        }

    }
}