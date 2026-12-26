
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeakerVoicesUpdate VoiceSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch" /> class.
        /// </summary>
        /// <param name="voiceSettings"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch(
            global::ElevenLabs.SpeakerVoicesUpdate voiceSettings)
        {
            this.VoiceSettings = voiceSettings ?? throw new global::System.ArgumentNullException(nameof(voiceSettings));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch" /> class.
        /// </summary>
        public BodyUpdateDubbingLanguageTargetV1DubbingProjectProjectIdLanguageLanguageIdPatch()
        {
        }

    }
}