
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"model_id":"eleven_turbo_v2","pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
    /// </summary>
    public sealed partial class PermittedTTSConversationalConfigOverride
    {
        /// <summary>
        /// The model to use for TTS
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TTSConversationalModel?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TTSConversationalModel?, global::ElevenLabs.Withheld>? ModelId { get; set; }

        /// <summary>
        /// The voice ID to use for TTS
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? VoiceId { get; set; }

        /// <summary>
        /// Additional supported voices for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_voices")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.SupportedVoice>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.SupportedVoice>, global::ElevenLabs.Withheld>? SupportedVoices { get; set; }

        /// <summary>
        /// The stability of generated speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stability")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? Stability { get; set; }

        /// <summary>
        /// The speed of generated speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? Speed { get; set; }

        /// <summary>
        /// The similarity boost for generated speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("similarity_boost")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? SimilarityBoost { get; set; }

        /// <summary>
        /// The clone strength for generated speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clone_strength")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? CloneStrength { get; set; }

        /// <summary>
        /// The gain in dB for generated speech
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gain_db")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? GainDb { get; set; }

        /// <summary>
        /// The pronunciation dictionary locators
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciation_dictionary_locators")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>, global::ElevenLabs.Withheld>? PronunciationDictionaryLocators { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTTSConversationalConfigOverride" /> class.
        /// </summary>
        /// <param name="modelId">
        /// The model to use for TTS
        /// </param>
        /// <param name="voiceId">
        /// The voice ID to use for TTS
        /// </param>
        /// <param name="supportedVoices">
        /// Additional supported voices for the agent
        /// </param>
        /// <param name="stability">
        /// The stability of generated speech
        /// </param>
        /// <param name="speed">
        /// The speed of generated speech
        /// </param>
        /// <param name="similarityBoost">
        /// The similarity boost for generated speech
        /// </param>
        /// <param name="cloneStrength">
        /// The clone strength for generated speech
        /// </param>
        /// <param name="gainDb">
        /// The gain in dB for generated speech
        /// </param>
        /// <param name="pronunciationDictionaryLocators">
        /// The pronunciation dictionary locators
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedTTSConversationalConfigOverride(
            global::ElevenLabs.AnyOf<global::ElevenLabs.TTSConversationalModel?, global::ElevenLabs.Withheld>? modelId,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? voiceId,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.SupportedVoice>, global::ElevenLabs.Withheld>? supportedVoices,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? stability,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? speed,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? similarityBoost,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? cloneStrength,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? gainDb,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>, global::ElevenLabs.Withheld>? pronunciationDictionaryLocators)
        {
            this.ModelId = modelId;
            this.VoiceId = voiceId;
            this.SupportedVoices = supportedVoices;
            this.Stability = stability;
            this.Speed = speed;
            this.SimilarityBoost = similarityBoost;
            this.CloneStrength = cloneStrength;
            this.GainDb = gainDb;
            this.PronunciationDictionaryLocators = pronunciationDictionaryLocators;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTTSConversationalConfigOverride" /> class.
        /// </summary>
        public PermittedTTSConversationalConfigOverride()
        {
        }

    }
}