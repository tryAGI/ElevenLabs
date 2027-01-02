
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyPatchAgentScopedRoute
    {
        /// <summary>
        /// Conversation configuration for an agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_config")]
        public object? ConversationConfig { get; set; }

        /// <summary>
        /// Platform settings for the agent are all settings that aren't related to the conversation orchestration and content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_settings")]
        public object? PlatformSettings { get; set; }

        /// <summary>
        /// Workflow for the agent. This is used to define the flow of the conversation and how the agent interacts with tools.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workflow")]
        public object? Workflow { get; set; }

        /// <summary>
        /// A name to make the agent easier to find
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Tags to help classify and filter the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// Description for this version when publishing changes (only applicable for versioned agents)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_description")]
        public string? VersionDescription { get; set; }

        /// <summary>
        /// Procedure versions to publish, keyed by procedure_id. When provided, this map replaces the procedures from the current draft or branch tip. When omitted or null, unpublished procedure edits are used if present; otherwise, the branch tip's procedures are retained. Pass an empty object to remove all procedures. A withheld marker keeps the branch tip's procedures and ignores unpublished procedure edits.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("procedures")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.ProcedureVersionRef>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.ProcedureVersionRef>, global::ElevenLabs.Withheld>? Procedures { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyPatchAgentScopedRoute" /> class.
        /// </summary>
        /// <param name="conversationConfig">
        /// Conversation configuration for an agent
        /// </param>
        /// <param name="platformSettings">
        /// Platform settings for the agent are all settings that aren't related to the conversation orchestration and content.
        /// </param>
        /// <param name="workflow">
        /// Workflow for the agent. This is used to define the flow of the conversation and how the agent interacts with tools.
        /// </param>
        /// <param name="name">
        /// A name to make the agent easier to find
        /// </param>
        /// <param name="tags">
        /// Tags to help classify and filter the agent
        /// </param>
        /// <param name="versionDescription">
        /// Description for this version when publishing changes (only applicable for versioned agents)
        /// </param>
        /// <param name="procedures">
        /// Procedure versions to publish, keyed by procedure_id. When provided, this map replaces the procedures from the current draft or branch tip. When omitted or null, unpublished procedure edits are used if present; otherwise, the branch tip's procedures are retained. Pass an empty object to remove all procedures. A withheld marker keeps the branch tip's procedures and ignores unpublished procedure edits.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyPatchAgentScopedRoute(
            object? conversationConfig,
            object? platformSettings,
            object? workflow,
            string? name,
            global::System.Collections.Generic.IList<string>? tags,
            string? versionDescription,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.ProcedureVersionRef>, global::ElevenLabs.Withheld>? procedures)
        {
            this.ConversationConfig = conversationConfig;
            this.PlatformSettings = platformSettings;
            this.Workflow = workflow;
            this.Name = name;
            this.Tags = tags;
            this.VersionDescription = versionDescription;
            this.Procedures = procedures;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyPatchAgentScopedRoute" /> class.
        /// </summary>
        public BodyPatchAgentScopedRoute()
        {
        }

    }
}