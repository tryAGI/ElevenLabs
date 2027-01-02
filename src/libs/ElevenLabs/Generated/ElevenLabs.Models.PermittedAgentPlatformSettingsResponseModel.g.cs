
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedAgentPlatformSettingsResponseModel
    {
        /// <summary>
        /// Settings for evaluation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.EvaluationSettingsOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.EvaluationSettingsOutput, global::ElevenLabs.Withheld>? Evaluation { get; set; }

        /// <summary>
        /// Configuration for the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("widget")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.WidgetConfigOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.WidgetConfigOutput, global::ElevenLabs.Withheld>? Widget { get; set; }

        /// <summary>
        /// Data collection fields, keyed by ID. Each field is stored as an analysis item attached to the agent (see analysis_items).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_collection")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.AnalysisProperty>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.AnalysisProperty>, global::ElevenLabs.Withheld>? DataCollection { get; set; }

        /// <summary>
        /// Scope per data collection item ID. Missing keys default to conversation scope.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_collection_scopes")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.AnalysisScope>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.AnalysisScope>, global::ElevenLabs.Withheld>? DataCollectionScopes { get; set; }

        /// <summary>
        /// Analysis items (evaluation criteria and data collection fields) attached to the agent by reference. They are the source of truth for the agent's analysis. Writing evaluation.criteria or data_collection inline is still supported: a new entry creates an item, and changing an entry publishes a new version of its attached item, which every agent using that item picks up. To attach or detach an existing item, use the analysis item attachments endpoint. None means the agent has no attached items yet, and its inline fields are used as they are.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis_items")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AgentAnalysisItemsOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AgentAnalysisItemsOutput, global::ElevenLabs.Withheld>? AnalysisItems { get; set; }

        /// <summary>
        /// Additional overrides for the agent during conversation initiation<br/>
        /// Example: {"custom_llm_extra_body":true,"enable_conversation_initiation_client_data_from_webhook":true,"enable_procedure_ids_from_client":true,"enable_starting_workflow_node_id_from_client":true}
        /// </summary>
        /// <example>{"custom_llm_extra_body":true,"enable_conversation_initiation_client_data_from_webhook":true,"enable_procedure_ids_from_client":true,"enable_starting_workflow_node_id_from_client":true}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides")]
        public global::ElevenLabs.PermittedConversationInitiationClientDataConfig? Overrides { get; set; }

        /// <summary>
        /// Workspace overrides for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_overrides")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AgentWorkspaceOverridesOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AgentWorkspaceOverridesOutput, global::ElevenLabs.Withheld>? WorkspaceOverrides { get; set; }

        /// <summary>
        /// Testing configuration for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("testing")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PermittedAgentTestingSettings, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedAgentTestingSettings, global::ElevenLabs.Withheld>? Testing { get; set; }

        /// <summary>
        /// Whether the agent is archived<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived")]
        public bool? Archived { get; set; }

        /// <summary>
        /// Guardrails configuration for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrails")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.GuardrailsV1Output, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.GuardrailsV1Output, global::ElevenLabs.Withheld>? Guardrails { get; set; }

        /// <summary>
        /// Language for all conversation analysis outputs (summaries, titles, evaluation rationales, data collection rationales). If not set, the language will be inferred from the conversation. Must be one of the supported conversation languages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary_language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? SummaryLanguage { get; set; }

        /// <summary>
        /// When enabled, a conversation transcript is automatically translated to the viewer's application language when they open the transcript page. If not set or false, transcripts are shown in their original language unless the viewer manually selects a translation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_translate_transcript_to_app_language")]
        public bool? AutoTranslateTranscriptToAppLanguage { get; set; }

        /// <summary>
        /// Settings for authentication
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AuthSettings, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AuthSettings, global::ElevenLabs.Withheld>? Auth { get; set; }

        /// <summary>
        /// Call limits for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_limits")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AgentCallLimits, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AgentCallLimits, global::ElevenLabs.Withheld>? CallLimits { get; set; }

        /// <summary>
        /// Concurrency wait-queue config for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queueing_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AgentQueueingConfig, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AgentQueueingConfig, global::ElevenLabs.Withheld>? QueueingConfig { get; set; }

        /// <summary>
        /// Stands in for a value the caller is not permitted to view.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ban")]
        public global::ElevenLabs.Withheld? Ban { get; set; }

        /// <summary>
        /// Privacy settings for the agent<br/>
        /// Example: {"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}
        /// </summary>
        /// <example>{"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("privacy")]
        public global::ElevenLabs.PermittedPrivacyConfig? Privacy { get; set; }

        /// <summary>
        /// The trust context in which the agent operates.<br/>
        /// Default Value: unknown
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trust_context")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AgentTrustContextJsonConverter))]
        public global::ElevenLabs.AgentTrustContext? TrustContext { get; set; }

        /// <summary>
        /// Default LLM model for post-call analysis (evaluation and data collection)<br/>
        /// Default Value: gemini-2.5-flash
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis_llm")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AnalysisLLM?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AnalysisLLM?, global::ElevenLabs.Withheld>? AnalysisLlm { get; set; }

        /// <summary>
        /// Whether analysis LLM usage under this agent-wide default is billed. Criteria/data-collection items with llm=None inherit this.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis_llm_billed")]
        public global::ElevenLabs.Withheld? AnalysisLlmBilled { get; set; }

        /// <summary>
        /// Per-agent topic discovery configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topic_discovery")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TopicDiscoverySettings, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TopicDiscoverySettings, global::ElevenLabs.Withheld>? TopicDiscovery { get; set; }

        /// <summary>
        /// Per-agent post-call sentiment analysis configuration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sentiment_analysis")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.SentimentAnalysisSettings, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.SentimentAnalysisSettings, global::ElevenLabs.Withheld>? SentimentAnalysis { get; set; }

        /// <summary>
        /// Agent-level alerting configuration overriding workspace settings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alerting")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.AlertingSettingsResponse, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.AlertingSettingsResponse, global::ElevenLabs.Withheld>? Alerting { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.SafetyResponseModel, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.SafetyResponseModel, global::ElevenLabs.Withheld>? Safety { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentPlatformSettingsResponseModel" /> class.
        /// </summary>
        /// <param name="evaluation">
        /// Settings for evaluation
        /// </param>
        /// <param name="widget">
        /// Configuration for the widget
        /// </param>
        /// <param name="dataCollection">
        /// Data collection fields, keyed by ID. Each field is stored as an analysis item attached to the agent (see analysis_items).
        /// </param>
        /// <param name="dataCollectionScopes">
        /// Scope per data collection item ID. Missing keys default to conversation scope.
        /// </param>
        /// <param name="analysisItems">
        /// Analysis items (evaluation criteria and data collection fields) attached to the agent by reference. They are the source of truth for the agent's analysis. Writing evaluation.criteria or data_collection inline is still supported: a new entry creates an item, and changing an entry publishes a new version of its attached item, which every agent using that item picks up. To attach or detach an existing item, use the analysis item attachments endpoint. None means the agent has no attached items yet, and its inline fields are used as they are.
        /// </param>
        /// <param name="overrides">
        /// Additional overrides for the agent during conversation initiation<br/>
        /// Example: {"custom_llm_extra_body":true,"enable_conversation_initiation_client_data_from_webhook":true,"enable_procedure_ids_from_client":true,"enable_starting_workflow_node_id_from_client":true}
        /// </param>
        /// <param name="workspaceOverrides">
        /// Workspace overrides for the agent
        /// </param>
        /// <param name="testing">
        /// Testing configuration for the agent
        /// </param>
        /// <param name="archived">
        /// Whether the agent is archived<br/>
        /// Default Value: false
        /// </param>
        /// <param name="guardrails">
        /// Guardrails configuration for the agent
        /// </param>
        /// <param name="summaryLanguage">
        /// Language for all conversation analysis outputs (summaries, titles, evaluation rationales, data collection rationales). If not set, the language will be inferred from the conversation. Must be one of the supported conversation languages.
        /// </param>
        /// <param name="autoTranslateTranscriptToAppLanguage">
        /// When enabled, a conversation transcript is automatically translated to the viewer's application language when they open the transcript page. If not set or false, transcripts are shown in their original language unless the viewer manually selects a translation.
        /// </param>
        /// <param name="auth">
        /// Settings for authentication
        /// </param>
        /// <param name="callLimits">
        /// Call limits for the agent
        /// </param>
        /// <param name="queueingConfig">
        /// Concurrency wait-queue config for the agent
        /// </param>
        /// <param name="ban">
        /// Stands in for a value the caller is not permitted to view.
        /// </param>
        /// <param name="privacy">
        /// Privacy settings for the agent<br/>
        /// Example: {"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}
        /// </param>
        /// <param name="trustContext">
        /// The trust context in which the agent operates.<br/>
        /// Default Value: unknown
        /// </param>
        /// <param name="analysisLlm">
        /// Default LLM model for post-call analysis (evaluation and data collection)<br/>
        /// Default Value: gemini-2.5-flash
        /// </param>
        /// <param name="analysisLlmBilled">
        /// Whether analysis LLM usage under this agent-wide default is billed. Criteria/data-collection items with llm=None inherit this.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="topicDiscovery">
        /// Per-agent topic discovery configuration
        /// </param>
        /// <param name="sentimentAnalysis">
        /// Per-agent post-call sentiment analysis configuration
        /// </param>
        /// <param name="alerting">
        /// Agent-level alerting configuration overriding workspace settings.
        /// </param>
        /// <param name="safety"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedAgentPlatformSettingsResponseModel(
            global::ElevenLabs.AnyOf<global::ElevenLabs.EvaluationSettingsOutput, global::ElevenLabs.Withheld>? evaluation,
            global::ElevenLabs.AnyOf<global::ElevenLabs.WidgetConfigOutput, global::ElevenLabs.Withheld>? widget,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.AnalysisProperty>, global::ElevenLabs.Withheld>? dataCollection,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.AnalysisScope>, global::ElevenLabs.Withheld>? dataCollectionScopes,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AgentAnalysisItemsOutput, global::ElevenLabs.Withheld>? analysisItems,
            global::ElevenLabs.PermittedConversationInitiationClientDataConfig? overrides,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AgentWorkspaceOverridesOutput, global::ElevenLabs.Withheld>? workspaceOverrides,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PermittedAgentTestingSettings, global::ElevenLabs.Withheld>? testing,
            bool? archived,
            global::ElevenLabs.AnyOf<global::ElevenLabs.GuardrailsV1Output, global::ElevenLabs.Withheld>? guardrails,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? summaryLanguage,
            bool? autoTranslateTranscriptToAppLanguage,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AuthSettings, global::ElevenLabs.Withheld>? auth,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AgentCallLimits, global::ElevenLabs.Withheld>? callLimits,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AgentQueueingConfig, global::ElevenLabs.Withheld>? queueingConfig,
            global::ElevenLabs.Withheld? ban,
            global::ElevenLabs.PermittedPrivacyConfig? privacy,
            global::ElevenLabs.AgentTrustContext? trustContext,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AnalysisLLM?, global::ElevenLabs.Withheld>? analysisLlm,
            global::ElevenLabs.Withheld? analysisLlmBilled,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TopicDiscoverySettings, global::ElevenLabs.Withheld>? topicDiscovery,
            global::ElevenLabs.AnyOf<global::ElevenLabs.SentimentAnalysisSettings, global::ElevenLabs.Withheld>? sentimentAnalysis,
            global::ElevenLabs.AnyOf<global::ElevenLabs.AlertingSettingsResponse, global::ElevenLabs.Withheld>? alerting,
            global::ElevenLabs.AnyOf<global::ElevenLabs.SafetyResponseModel, global::ElevenLabs.Withheld>? safety)
        {
            this.Evaluation = evaluation;
            this.Widget = widget;
            this.DataCollection = dataCollection;
            this.DataCollectionScopes = dataCollectionScopes;
            this.AnalysisItems = analysisItems;
            this.Overrides = overrides;
            this.WorkspaceOverrides = workspaceOverrides;
            this.Testing = testing;
            this.Archived = archived;
            this.Guardrails = guardrails;
            this.SummaryLanguage = summaryLanguage;
            this.AutoTranslateTranscriptToAppLanguage = autoTranslateTranscriptToAppLanguage;
            this.Auth = auth;
            this.CallLimits = callLimits;
            this.QueueingConfig = queueingConfig;
            this.Ban = ban;
            this.Privacy = privacy;
            this.TrustContext = trustContext;
            this.AnalysisLlm = analysisLlm;
            this.AnalysisLlmBilled = analysisLlmBilled;
            this.TopicDiscovery = topicDiscovery;
            this.SentimentAnalysis = sentimentAnalysis;
            this.Alerting = alerting;
            this.Safety = safety;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedAgentPlatformSettingsResponseModel" /> class.
        /// </summary>
        public PermittedAgentPlatformSettingsResponseModel()
        {
        }

    }
}