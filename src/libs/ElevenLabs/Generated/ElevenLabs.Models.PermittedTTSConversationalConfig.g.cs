
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
    /// </summary>
    public sealed partial class PermittedTTSConversationalConfig
    {
        /// <summary>
        /// The model to use for TTS<br/>
        /// Default Value: eleven_v4_turbo
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TTSConversationalModel?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TTSConversationalModel?, global::ElevenLabs.Withheld>? ModelId { get; set; }

        /// <summary>
        /// The voice ID to use for TTS<br/>
        /// Default Value: cjVigY5qzO86Huf0OWal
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
        /// When enabled, applies expressive audio tags prompt. Automatically disabled for non-v3 models.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expressive_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? ExpressiveMode { get; set; }

        /// <summary>
        /// Suggested audio tags to boost expressive speech (for eleven_v3 and eleven_v3_conversational models). The agent can still use other tags not listed here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suggested_audio_tags")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.SuggestedAudioTag>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.SuggestedAudioTag>, global::ElevenLabs.Withheld>? SuggestedAudioTags { get; set; }

        /// <summary>
        /// The audio format to use for TTS<br/>
        /// Default Value: pcm_16000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_output_audio_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TTSOutputFormat?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TTSOutputFormat?, global::ElevenLabs.Withheld>? AgentOutputAudioFormat { get; set; }

        /// <summary>
        /// Deprecated: this field is a no-op and is ignored.<br/>
        /// Default Value: 3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("optimize_streaming_latency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? OptimizeStreamingLatency { get; set; }

        /// <summary>
        /// The stability of generated speech<br/>
        /// Default Value: 0.5F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stability")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? Stability { get; set; }

        /// <summary>
        /// The speed of generated speech<br/>
        /// Default Value: 1F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? Speed { get; set; }

        /// <summary>
        /// The similarity boost for generated speech<br/>
        /// Default Value: 0.8F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("similarity_boost")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? SimilarityBoost { get; set; }

        /// <summary>
        /// The clone strength for generated speech<br/>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clone_strength")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? CloneStrength { get; set; }

        /// <summary>
        /// The gain in dB for generated speech<br/>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gain_db")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? GainDb { get; set; }

        /// <summary>
        /// Method for converting numbers to words before converting text to speech. If set to SYSTEM_PROMPT, the system prompt will be updated to include normalization instructions. If set to ELEVENLABS, the text will be normalized after generation, incurring slight additional latency.<br/>
        /// Default Value: system_prompt
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_normalisation_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TextNormalisationType?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.TextNormalisationType?, global::ElevenLabs.Withheld>? TextNormalisationType { get; set; }

        /// <summary>
        /// The pronunciation dictionary locators
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciation_dictionary_locators")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>, global::ElevenLabs.Withheld>? PronunciationDictionaryLocators { get; set; }

        /// <summary>
        /// Opt-in to SSML phoneme tag handling for V3 models. When enabled, phoneme tags (inline and from pronunciation dictionaries) are parsed into inline IPA before being sent to the model.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_phoneme_tags")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? EnablePhonemeTags { get; set; }

        /// <summary>
        /// Optional TTS effects spec: filter preset, distance (proximity EQ), and environment (convolution reverb).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_effects")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.EffectsSpecOutput, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.EffectsSpecOutput, global::ElevenLabs.Withheld>? AudioEffects { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTTSConversationalConfig" /> class.
        /// </summary>
        /// <param name="modelId">
        /// The model to use for TTS<br/>
        /// Default Value: eleven_v4_turbo
        /// </param>
        /// <param name="voiceId">
        /// The voice ID to use for TTS<br/>
        /// Default Value: cjVigY5qzO86Huf0OWal
        /// </param>
        /// <param name="supportedVoices">
        /// Additional supported voices for the agent
        /// </param>
        /// <param name="expressiveMode">
        /// When enabled, applies expressive audio tags prompt. Automatically disabled for non-v3 models.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="suggestedAudioTags">
        /// Suggested audio tags to boost expressive speech (for eleven_v3 and eleven_v3_conversational models). The agent can still use other tags not listed here.
        /// </param>
        /// <param name="agentOutputAudioFormat">
        /// The audio format to use for TTS<br/>
        /// Default Value: pcm_16000
        /// </param>
        /// <param name="stability">
        /// The stability of generated speech<br/>
        /// Default Value: 0.5F
        /// </param>
        /// <param name="speed">
        /// The speed of generated speech<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="similarityBoost">
        /// The similarity boost for generated speech<br/>
        /// Default Value: 0.8F
        /// </param>
        /// <param name="cloneStrength">
        /// The clone strength for generated speech<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="gainDb">
        /// The gain in dB for generated speech<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="textNormalisationType">
        /// Method for converting numbers to words before converting text to speech. If set to SYSTEM_PROMPT, the system prompt will be updated to include normalization instructions. If set to ELEVENLABS, the text will be normalized after generation, incurring slight additional latency.<br/>
        /// Default Value: system_prompt
        /// </param>
        /// <param name="pronunciationDictionaryLocators">
        /// The pronunciation dictionary locators
        /// </param>
        /// <param name="enablePhonemeTags">
        /// Opt-in to SSML phoneme tag handling for V3 models. When enabled, phoneme tags (inline and from pronunciation dictionaries) are parsed into inline IPA before being sent to the model.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="audioEffects">
        /// Optional TTS effects spec: filter preset, distance (proximity EQ), and environment (convolution reverb).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedTTSConversationalConfig(
            global::ElevenLabs.AnyOf<global::ElevenLabs.TTSConversationalModel?, global::ElevenLabs.Withheld>? modelId,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? voiceId,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.SupportedVoice>, global::ElevenLabs.Withheld>? supportedVoices,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? expressiveMode,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.SuggestedAudioTag>, global::ElevenLabs.Withheld>? suggestedAudioTags,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TTSOutputFormat?, global::ElevenLabs.Withheld>? agentOutputAudioFormat,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? stability,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? speed,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? similarityBoost,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? cloneStrength,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? gainDb,
            global::ElevenLabs.AnyOf<global::ElevenLabs.TextNormalisationType?, global::ElevenLabs.Withheld>? textNormalisationType,
            global::ElevenLabs.AnyOf<global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>, global::ElevenLabs.Withheld>? pronunciationDictionaryLocators,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enablePhonemeTags,
            global::ElevenLabs.AnyOf<global::ElevenLabs.EffectsSpecOutput, global::ElevenLabs.Withheld>? audioEffects)
        {
            this.ModelId = modelId;
            this.VoiceId = voiceId;
            this.SupportedVoices = supportedVoices;
            this.ExpressiveMode = expressiveMode;
            this.SuggestedAudioTags = suggestedAudioTags;
            this.AgentOutputAudioFormat = agentOutputAudioFormat;
            this.Stability = stability;
            this.Speed = speed;
            this.SimilarityBoost = similarityBoost;
            this.CloneStrength = cloneStrength;
            this.GainDb = gainDb;
            this.TextNormalisationType = textNormalisationType;
            this.PronunciationDictionaryLocators = pronunciationDictionaryLocators;
            this.EnablePhonemeTags = enablePhonemeTags;
            this.AudioEffects = audioEffects;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTTSConversationalConfig" /> class.
        /// </summary>
        public PermittedTTSConversationalConfig()
        {
        }

    }
}