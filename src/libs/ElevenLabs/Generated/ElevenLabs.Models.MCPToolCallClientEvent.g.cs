
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MCPToolCallClientEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_tool_call")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData> McpToolCall { get; set; }

        /// <summary>
        /// Default Value: mcp_tool_call
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPToolCallClientEvent" /> class.
        /// </summary>
        /// <param name="mcpToolCall"></param>
        /// <param name="type">
        /// Default Value: mcp_tool_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MCPToolCallClientEvent(
            global::ElevenLabs.AnyOf<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData> mcpToolCall,
            string? type)
        {
            this.McpToolCall = mcpToolCall;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPToolCallClientEvent" /> class.
        /// </summary>
        public MCPToolCallClientEvent()
        {
        }

    }
}