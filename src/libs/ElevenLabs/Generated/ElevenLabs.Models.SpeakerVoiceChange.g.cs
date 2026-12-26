
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// A speaker whose voice changed without the request choosing the new ``voice``.
    /// </summary>
    public sealed partial class SpeakerVoiceChange
    {
        /// <summary>
        /// The source transcript's `speaker_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SpeakerId { get; set; }

        /// <summary>
        /// The speaker's `voice` before the update.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_voice")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.SpeakerVoiceChangePreviousVoiceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeakerVoiceChangePreviousVoice PreviousVoice { get; set; }

        /// <summary>
        /// The speaker's `voice` after the update.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.SpeakerVoiceChangeVoiceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeakerVoiceChangeVoice Voice { get; set; }

        /// <summary>
        /// `voice_library_id_set` when the update set the speaker's `voice_library_id`, `voice_cloning_disabled` when it disabled voice cloning for the language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.SpeakerVoiceChangeReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeakerVoiceChangeReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeakerVoiceChange" /> class.
        /// </summary>
        /// <param name="speakerId">
        /// The source transcript's `speaker_id`.
        /// </param>
        /// <param name="previousVoice">
        /// The speaker's `voice` before the update.
        /// </param>
        /// <param name="voice">
        /// The speaker's `voice` after the update.
        /// </param>
        /// <param name="reason">
        /// `voice_library_id_set` when the update set the speaker's `voice_library_id`, `voice_cloning_disabled` when it disabled voice cloning for the language.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeakerVoiceChange(
            string speakerId,
            global::ElevenLabs.SpeakerVoiceChangePreviousVoice previousVoice,
            global::ElevenLabs.SpeakerVoiceChangeVoice voice,
            global::ElevenLabs.SpeakerVoiceChangeReason reason)
        {
            this.SpeakerId = speakerId ?? throw new global::System.ArgumentNullException(nameof(speakerId));
            this.PreviousVoice = previousVoice;
            this.Voice = voice;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeakerVoiceChange" /> class.
        /// </summary>
        public SpeakerVoiceChange()
        {
        }

    }
}