
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"custom_llm_extra_body":true,"enable_conversation_initiation_client_data_from_webhook":true,"enable_procedure_ids_from_client":true,"enable_starting_workflow_node_id_from_client":true}
    /// </summary>
    public sealed partial class PermittedConversationInitiationClientDataConfig
    {
        /// <summary>
        /// Overrides for the conversation configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_config_override")]
        public global::ElevenLabs.PermittedConversationConfigClientOverrideConfig? ConversationConfigOverride { get; set; }

        /// <summary>
        /// Whether to include custom LLM extra body<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_llm_extra_body")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? CustomLlmExtraBody { get; set; }

        /// <summary>
        /// Whether to enable conversation initiation client data from webhooks<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_conversation_initiation_client_data_from_webhook")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? EnableConversationInitiationClientDataFromWebhook { get; set; }

        /// <summary>
        /// Whether clients may pass starting_workflow_node_id in initiation client data; if false, sending it fails conversation start.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_starting_workflow_node_id_from_client")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? EnableStartingWorkflowNodeIdFromClient { get; set; }

        /// <summary>
        /// Whether clients may pass procedure_ids and start_procedure_ids in initiation client data. procedure_ids selects which of the agent's procedures are available. start_procedure_ids starts free-form procedures when the conversation starts. If false, sending either field fails conversation start.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_procedure_ids_from_client")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? EnableProcedureIdsFromClient { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationInitiationClientDataConfig" /> class.
        /// </summary>
        /// <param name="conversationConfigOverride">
        /// Overrides for the conversation configuration
        /// </param>
        /// <param name="customLlmExtraBody">
        /// Whether to include custom LLM extra body<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableConversationInitiationClientDataFromWebhook">
        /// Whether to enable conversation initiation client data from webhooks<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableStartingWorkflowNodeIdFromClient">
        /// Whether clients may pass starting_workflow_node_id in initiation client data; if false, sending it fails conversation start.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableProcedureIdsFromClient">
        /// Whether clients may pass procedure_ids and start_procedure_ids in initiation client data. procedure_ids selects which of the agent's procedures are available. start_procedure_ids starts free-form procedures when the conversation starts. If false, sending either field fails conversation start.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationInitiationClientDataConfig(
            global::ElevenLabs.PermittedConversationConfigClientOverrideConfig? conversationConfigOverride,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? customLlmExtraBody,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enableConversationInitiationClientDataFromWebhook,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enableStartingWorkflowNodeIdFromClient,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enableProcedureIdsFromClient)
        {
            this.ConversationConfigOverride = conversationConfigOverride;
            this.CustomLlmExtraBody = customLlmExtraBody;
            this.EnableConversationInitiationClientDataFromWebhook = enableConversationInitiationClientDataFromWebhook;
            this.EnableStartingWorkflowNodeIdFromClient = enableStartingWorkflowNodeIdFromClient;
            this.EnableProcedureIdsFromClient = enableProcedureIdsFromClient;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationInitiationClientDataConfig" /> class.
        /// </summary>
        public PermittedConversationInitiationClientDataConfig()
        {
        }

    }
}