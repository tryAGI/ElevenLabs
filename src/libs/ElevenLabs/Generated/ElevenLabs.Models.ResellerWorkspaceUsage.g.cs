
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerWorkspaceUsage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelUsage> Channels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerLLMTokenUsage> LlmTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("business_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BusinessName { get; set; }

        /// <summary>
        /// Your own key-value pairs for the workspace.<br/>
        /// Default Value: {}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Numbers assigned to the business's receptionists now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_numbers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PhoneNumbers { get; set; }

        /// <summary>
        /// The business's totals split by receptionist.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("receptionists")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ResellerReceptionistUsage> Receptionists { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWorkspaceUsage" /> class.
        /// </summary>
        /// <param name="channels"></param>
        /// <param name="llmTokens"></param>
        /// <param name="workspaceId"></param>
        /// <param name="businessName"></param>
        /// <param name="phoneNumbers">
        /// Numbers assigned to the business's receptionists now.
        /// </param>
        /// <param name="receptionists">
        /// The business's totals split by receptionist.
        /// </param>
        /// <param name="metadata">
        /// Your own key-value pairs for the workspace.<br/>
        /// Default Value: {}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerWorkspaceUsage(
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerChannelUsage> channels,
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerLLMTokenUsage> llmTokens,
            string workspaceId,
            string businessName,
            global::System.Collections.Generic.IList<string> phoneNumbers,
            global::System.Collections.Generic.IList<global::ElevenLabs.ResellerReceptionistUsage> receptionists,
            global::System.Collections.Generic.Dictionary<string, string>? metadata)
        {
            this.Channels = channels ?? throw new global::System.ArgumentNullException(nameof(channels));
            this.LlmTokens = llmTokens ?? throw new global::System.ArgumentNullException(nameof(llmTokens));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.BusinessName = businessName ?? throw new global::System.ArgumentNullException(nameof(businessName));
            this.Metadata = metadata;
            this.PhoneNumbers = phoneNumbers ?? throw new global::System.ArgumentNullException(nameof(phoneNumbers));
            this.Receptionists = receptionists ?? throw new global::System.ArgumentNullException(nameof(receptionists));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerWorkspaceUsage" /> class.
        /// </summary>
        public ResellerWorkspaceUsage()
        {
        }

    }
}