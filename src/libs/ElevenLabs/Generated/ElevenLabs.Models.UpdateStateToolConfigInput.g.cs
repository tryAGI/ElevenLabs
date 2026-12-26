
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Allows the agent to update the conversation state (e.g. dynamic variables)<br/>
    /// using user-defined expressions.
    /// </summary>
    public sealed partial class UpdateStateToolConfigInput
    {
        /// <summary>
        /// Default Value: update_state
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_tool_type")]
        public string? SystemToolType { get; set; }

        /// <summary>
        /// List of state updates to apply.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updates")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.StateUpdateInput> Updates { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolConfigInput" /> class.
        /// </summary>
        /// <param name="updates">
        /// List of state updates to apply.
        /// </param>
        /// <param name="systemToolType">
        /// Default Value: update_state
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateStateToolConfigInput(
            global::System.Collections.Generic.IList<global::ElevenLabs.StateUpdateInput> updates,
            string? systemToolType)
        {
            this.SystemToolType = systemToolType;
            this.Updates = updates ?? throw new global::System.ArgumentNullException(nameof(updates));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateStateToolConfigInput" /> class.
        /// </summary>
        public UpdateStateToolConfigInput()
        {
        }

    }
}