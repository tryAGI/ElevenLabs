
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateStateToolSuccessModelOutput
    {
        /// <summary>
        /// Default Value: update_state_success
        /// </summary>
        /// <default>"update_state_success"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("result_type")]
        public string ResultType { get; set; } = "update_state_success";

        /// <summary>
        /// Default Value: success
        /// </summary>
        /// <default>"success"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "success";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updates")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Updates { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolSuccessModelOutput" /> class.
        /// </summary>
        /// <param name="updates"></param>
        /// <param name="resultType">
        /// Default Value: update_state_success
        /// </param>
        /// <param name="status">
        /// Default Value: success
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateStateToolSuccessModelOutput(
            object updates,
            string resultType = "update_state_success",
            string status = "success")
        {
            this.ResultType = resultType;
            this.Status = status;
            this.Updates = updates ?? throw new global::System.ArgumentNullException(nameof(updates));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolSuccessModelOutput" /> class.
        /// </summary>
        public UpdateStateToolSuccessModelOutput()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UpdateStateToolSuccessModelOutput"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UpdateStateToolSuccessModelOutput FromUpdates(object updates)
        {
            return new UpdateStateToolSuccessModelOutput
            {
                Updates = updates,
            };
        }

    }
}