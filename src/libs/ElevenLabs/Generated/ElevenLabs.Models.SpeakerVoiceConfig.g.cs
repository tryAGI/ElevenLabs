
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// One speaker's voice in one language. Stored with ``voice`` always resolved; a request may<br/>
    /// omit it (see ``speaker_voices.update_speaker_voices``).
    /// </summary>
    public sealed partial class SpeakerVoiceConfig
    {
        /// <summary>
        /// `clone` dubs the speaker with a clone of their own voice; `library` with a Voice Library voice: `voice_library_id` when set, otherwise the closest match. Defaults to `library` when `voice_library_id` is set or voice cloning is disabled for the language, and to `clone` otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        public global::ElevenLabs.SpeakerVoiceConfigVoice? Voice { get; set; }

        /// <summary>
        /// ID of the Voice Library voice to dub the speaker with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_library_id")]
        public string? VoiceLibraryId { get; set; }

        /// <summary>
        /// How strongly the dubbed voice follows the speaker, 0 to 10. Overrides the language's `cloning_strength` for this speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cloning_strength")]
        public int? CloningStrength { get; set; }

        /// <summary>
        /// Hint used to choose a library voice and to guide translation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gender")]
        public global::ElevenLabs.SpeakerVoiceConfigGender? Gender { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeakerVoiceConfig" /> class.
        /// </summary>
        /// <param name="voice">
        /// `clone` dubs the speaker with a clone of their own voice; `library` with a Voice Library voice: `voice_library_id` when set, otherwise the closest match. Defaults to `library` when `voice_library_id` is set or voice cloning is disabled for the language, and to `clone` otherwise.
        /// </param>
        /// <param name="voiceLibraryId">
        /// ID of the Voice Library voice to dub the speaker with.
        /// </param>
        /// <param name="cloningStrength">
        /// How strongly the dubbed voice follows the speaker, 0 to 10. Overrides the language's `cloning_strength` for this speaker.
        /// </param>
        /// <param name="gender">
        /// Hint used to choose a library voice and to guide translation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeakerVoiceConfig(
            global::ElevenLabs.SpeakerVoiceConfigVoice? voice,
            string? voiceLibraryId,
            int? cloningStrength,
            global::ElevenLabs.SpeakerVoiceConfigGender? gender)
        {
            this.Voice = voice;
            this.VoiceLibraryId = voiceLibraryId;
            this.CloningStrength = cloningStrength;
            this.Gender = gender;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeakerVoiceConfig" /> class.
        /// </summary>
        public SpeakerVoiceConfig()
        {
        }

    }
}