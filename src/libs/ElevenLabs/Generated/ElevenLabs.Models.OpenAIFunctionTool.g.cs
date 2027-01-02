
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIFunctionTool
    {
        /// <summary>
        /// Default Value: function
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public object? Parameters { get; set; }

        /// <summary>
        /// ElevenLabs extension: seconds to wait for this function's output before the call times out. Between 1 and 120, or -1 to wait indefinitely. Defaults to 20.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_timeout_secs")]
        public int? ResponseTimeoutSecs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIFunctionTool" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type">
        /// Default Value: function
        /// </param>
        /// <param name="description"></param>
        /// <param name="parameters"></param>
        /// <param name="responseTimeoutSecs">
        /// ElevenLabs extension: seconds to wait for this function's output before the call times out. Between 1 and 120, or -1 to wait indefinitely. Defaults to 20.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenAIFunctionTool(
            string name,
            string? type,
            string? description,
            object? parameters,
            int? responseTimeoutSecs)
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Parameters = parameters;
            this.ResponseTimeoutSecs = responseTimeoutSecs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIFunctionTool" /> class.
        /// </summary>
        public OpenAIFunctionTool()
        {
        }

    }
}