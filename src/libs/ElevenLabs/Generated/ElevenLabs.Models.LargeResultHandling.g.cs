
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LargeResultHandling
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Results longer than this many characters reach the agent in text conversations as a preview it can read from; if not set, the default for the model is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_text_result_length")]
        public int? MaxTextResultLength { get; set; }

        /// <summary>
        /// Results longer than this many characters reach the agent in voice conversations as a preview it can read from; if not set, the default for the model is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_voice_result_length")]
        public int? MaxVoiceResultLength { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LargeResultHandling" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="maxTextResultLength">
        /// Results longer than this many characters reach the agent in text conversations as a preview it can read from; if not set, the default for the model is used.
        /// </param>
        /// <param name="maxVoiceResultLength">
        /// Results longer than this many characters reach the agent in voice conversations as a preview it can read from; if not set, the default for the model is used.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LargeResultHandling(
            bool enabled,
            int? maxTextResultLength,
            int? maxVoiceResultLength)
        {
            this.Enabled = enabled;
            this.MaxTextResultLength = maxTextResultLength;
            this.MaxVoiceResultLength = maxVoiceResultLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LargeResultHandling" /> class.
        /// </summary>
        public LargeResultHandling()
        {
        }

    }
}