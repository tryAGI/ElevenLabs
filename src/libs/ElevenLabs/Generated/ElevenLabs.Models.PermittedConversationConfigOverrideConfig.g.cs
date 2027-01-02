
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedConversationConfigOverrideConfig
    {
        /// <summary>
        /// Whether to allow overriding the text_only field.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_only")]
        public bool? TextOnly { get; set; }

        /// <summary>
        /// Whether to allow overriding the max_duration_seconds field.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_seconds")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? MaxDurationSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationConfigOverrideConfig" /> class.
        /// </summary>
        /// <param name="textOnly">
        /// Whether to allow overriding the text_only field.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="maxDurationSeconds">
        /// Whether to allow overriding the max_duration_seconds field.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedConversationConfigOverrideConfig(
            bool? textOnly,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? maxDurationSeconds)
        {
            this.TextOnly = textOnly;
            this.MaxDurationSeconds = maxDurationSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedConversationConfigOverrideConfig" /> class.
        /// </summary>
        public PermittedConversationConfigOverrideConfig()
        {
        }

    }
}