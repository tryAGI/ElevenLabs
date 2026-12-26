
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class VoiceSettings
    {
        /// <summary>
        /// How strongly the dubbed speakers clone the source voices, 0 to 10.<br/>
        /// Default Value: 7
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cloning_strength")]
        public int? CloningStrength { get; set; }

        /// <summary>
        /// Dub every speaker with a library voice instead of a clone of their own. Omit to use the project's `disable_voice_cloning`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_voice_cloning")]
        public bool? DisableVoiceCloning { get; set; }

        /// <summary>
        /// Per-speaker voice settings, keyed by the source transcript's `speaker_id`. Speakers left out are cloned unless voice cloning is disabled. Requires the project to be `ready`, since speaker IDs come from its transcript.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speakers")]
        public global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.SpeakerVoiceConfig>? Speakers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceSettings" /> class.
        /// </summary>
        /// <param name="cloningStrength">
        /// How strongly the dubbed speakers clone the source voices, 0 to 10.<br/>
        /// Default Value: 7
        /// </param>
        /// <param name="disableVoiceCloning">
        /// Dub every speaker with a library voice instead of a clone of their own. Omit to use the project's `disable_voice_cloning`.
        /// </param>
        /// <param name="speakers">
        /// Per-speaker voice settings, keyed by the source transcript's `speaker_id`. Speakers left out are cloned unless voice cloning is disabled. Requires the project to be `ready`, since speaker IDs come from its transcript.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VoiceSettings(
            int? cloningStrength,
            bool? disableVoiceCloning,
            global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.SpeakerVoiceConfig>? speakers)
        {
            this.CloningStrength = cloningStrength;
            this.DisableVoiceCloning = disableVoiceCloning;
            this.Speakers = speakers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceSettings" /> class.
        /// </summary>
        public VoiceSettings()
        {
        }

    }
}