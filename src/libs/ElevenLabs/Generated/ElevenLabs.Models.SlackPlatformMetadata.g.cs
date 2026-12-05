
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SlackPlatformMetadata
    {
        /// <summary>
        /// Default Value: slack_integration
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_initiation_source")]
        public string? ConversationInitiationSource { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChannelId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thread_ts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ThreadTs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slack_user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SlackUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trigger_message_ts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TriggerMessageTs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel_type")]
        public string? ChannelType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SlackPlatformMetadata" /> class.
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="threadTs"></param>
        /// <param name="slackUserId"></param>
        /// <param name="teamId"></param>
        /// <param name="triggerMessageTs"></param>
        /// <param name="conversationInitiationSource">
        /// Default Value: slack_integration
        /// </param>
        /// <param name="channelType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SlackPlatformMetadata(
            string channelId,
            string threadTs,
            string slackUserId,
            string teamId,
            string triggerMessageTs,
            string? conversationInitiationSource,
            string? channelType)
        {
            this.ConversationInitiationSource = conversationInitiationSource;
            this.ChannelId = channelId ?? throw new global::System.ArgumentNullException(nameof(channelId));
            this.ThreadTs = threadTs ?? throw new global::System.ArgumentNullException(nameof(threadTs));
            this.SlackUserId = slackUserId ?? throw new global::System.ArgumentNullException(nameof(slackUserId));
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TriggerMessageTs = triggerMessageTs ?? throw new global::System.ArgumentNullException(nameof(triggerMessageTs));
            this.ChannelType = channelType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SlackPlatformMetadata" /> class.
        /// </summary>
        public SlackPlatformMetadata()
        {
        }

    }
}