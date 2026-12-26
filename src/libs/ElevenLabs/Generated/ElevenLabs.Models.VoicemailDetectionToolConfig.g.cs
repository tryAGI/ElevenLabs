
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// End the call when the agent detects a voicemail greeting instead of a human.<br/>
    /// The agent can leave a spoken message before hanging up, run a saved tool<br/>
    /// after the call ends, do both, or do neither.
    /// </summary>
    public sealed partial class VoicemailDetectionToolConfig
    {
        /// <summary>
        /// Default Value: voicemail_detection
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_tool_type")]
        public string? SystemToolType { get; set; }

        /// <summary>
        /// Optional message to leave on voicemail when detected. If not provided, the call will end immediately when voicemail is detected. Supports dynamic variables (e.g., {{system__time}}, {{system__call_duration_secs}}, {{custom_variable}}).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_message")]
        public string? VoicemailMessage { get; set; }

        /// <summary>
        /// ID of an existing workspace webhook, integration webhook, or code tool. Set this on the agent, not a workflow node. When voicemail is detected, the agent collects the tool's inputs and runs it after the call ends, even if no voicemail_message is set. For example, select a tool that sends the recipient a WhatsApp message. Set to null for no follow-up. The tool does not run in simulations or in workspaces that require PCI compliance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("follow_up_tool_id")]
        public string? FollowUpToolId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VoicemailDetectionToolConfig" /> class.
        /// </summary>
        /// <param name="systemToolType">
        /// Default Value: voicemail_detection
        /// </param>
        /// <param name="voicemailMessage">
        /// Optional message to leave on voicemail when detected. If not provided, the call will end immediately when voicemail is detected. Supports dynamic variables (e.g., {{system__time}}, {{system__call_duration_secs}}, {{custom_variable}}).
        /// </param>
        /// <param name="followUpToolId">
        /// ID of an existing workspace webhook, integration webhook, or code tool. Set this on the agent, not a workflow node. When voicemail is detected, the agent collects the tool's inputs and runs it after the call ends, even if no voicemail_message is set. For example, select a tool that sends the recipient a WhatsApp message. Set to null for no follow-up. The tool does not run in simulations or in workspaces that require PCI compliance.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VoicemailDetectionToolConfig(
            string? systemToolType,
            string? voicemailMessage,
            string? followUpToolId)
        {
            this.SystemToolType = systemToolType;
            this.VoicemailMessage = voicemailMessage;
            this.FollowUpToolId = followUpToolId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoicemailDetectionToolConfig" /> class.
        /// </summary>
        public VoicemailDetectionToolConfig()
        {
        }

    }
}