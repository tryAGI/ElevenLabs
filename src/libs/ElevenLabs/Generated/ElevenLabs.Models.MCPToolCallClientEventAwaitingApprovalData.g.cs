
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MCPToolCallClientEventAwaitingApprovalData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServiceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolCallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_description")]
        public string? ToolDescription { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Parameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        public string? Timestamp { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"awaiting_approval"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        public string State { get; set; } = "awaiting_approval";

        /// <summary>
        /// Timeout in seconds for user approval<br/>
        /// Default Value: 300
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approval_timeout_secs")]
        public int? ApprovalTimeoutSecs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPToolCallClientEventAwaitingApprovalData" /> class.
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="toolCallId"></param>
        /// <param name="toolName"></param>
        /// <param name="parameters"></param>
        /// <param name="toolDescription"></param>
        /// <param name="timestamp"></param>
        /// <param name="approvalTimeoutSecs">
        /// Timeout in seconds for user approval<br/>
        /// Default Value: 300
        /// </param>
        /// <param name="state"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MCPToolCallClientEventAwaitingApprovalData(
            string serviceId,
            string toolCallId,
            string toolName,
            object parameters,
            string? toolDescription,
            string? timestamp,
            int? approvalTimeoutSecs,
            string state = "awaiting_approval")
        {
            this.ServiceId = serviceId ?? throw new global::System.ArgumentNullException(nameof(serviceId));
            this.ToolCallId = toolCallId ?? throw new global::System.ArgumentNullException(nameof(toolCallId));
            this.ToolName = toolName ?? throw new global::System.ArgumentNullException(nameof(toolName));
            this.ToolDescription = toolDescription;
            this.Parameters = parameters ?? throw new global::System.ArgumentNullException(nameof(parameters));
            this.Timestamp = timestamp;
            this.State = state;
            this.ApprovalTimeoutSecs = approvalTimeoutSecs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MCPToolCallClientEventAwaitingApprovalData" /> class.
        /// </summary>
        public MCPToolCallClientEventAwaitingApprovalData()
        {
        }

    }
}