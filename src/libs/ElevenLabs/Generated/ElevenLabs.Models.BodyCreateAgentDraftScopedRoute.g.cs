
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyCreateAgentDraftScopedRoute
    {
        /// <summary>
        /// Conversation config for the draft
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object ConversationConfig { get; set; }

        /// <summary>
        /// Platform settings for the draft
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object PlatformSettings { get; set; }

        /// <summary>
        /// Workflow for the draft
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workflow")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Workflow { get; set; }

        /// <summary>
        /// Name for the draft
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Tags to help classify and filter the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyCreateAgentDraftScopedRoute" /> class.
        /// </summary>
        /// <param name="conversationConfig">
        /// Conversation config for the draft
        /// </param>
        /// <param name="platformSettings">
        /// Platform settings for the draft
        /// </param>
        /// <param name="workflow">
        /// Workflow for the draft
        /// </param>
        /// <param name="name">
        /// Name for the draft
        /// </param>
        /// <param name="tags">
        /// Tags to help classify and filter the agent
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyCreateAgentDraftScopedRoute(
            object conversationConfig,
            object platformSettings,
            object workflow,
            string name,
            global::System.Collections.Generic.IList<string>? tags)
        {
            this.ConversationConfig = conversationConfig ?? throw new global::System.ArgumentNullException(nameof(conversationConfig));
            this.PlatformSettings = platformSettings ?? throw new global::System.ArgumentNullException(nameof(platformSettings));
            this.Workflow = workflow ?? throw new global::System.ArgumentNullException(nameof(workflow));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Tags = tags;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyCreateAgentDraftScopedRoute" /> class.
        /// </summary>
        public BodyCreateAgentDraftScopedRoute()
        {
        }

    }
}