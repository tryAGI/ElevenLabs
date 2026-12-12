
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
    /// </summary>
    public sealed partial class TTSConversationalConfigOutput
    {
        /// <summary>
        /// The model to use for TTS<br/>
        /// Default Value: eleven_v4_turbo
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TTSConversationalModelJsonConverter))]
        public global::ElevenLabs.TTSConversationalModel? ModelId { get; set; }

        /// <summary>
        /// The voice ID to use for TTS<br/>
        /// Default Value: cjVigY5qzO86Huf0OWal
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// Additional supported voices for the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_voices")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.SupportedVoice>? SupportedVoices { get; set; }

        /// <summary>
        /// When enabled, applies expressive audio tags prompt. Automatically disabled for non-v3 models.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expressive_mode")]
        public bool? ExpressiveMode { get; set; }

        /// <summary>
        /// Suggested audio tags to boost expressive speech (for eleven_v3 and eleven_v3_conversational models). The agent can still use other tags not listed here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suggested_audio_tags")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.SuggestedAudioTag>? SuggestedAudioTags { get; set; }

        /// <summary>
        /// The audio format to use for TTS<br/>
        /// Default Value: pcm_16000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_output_audio_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TTSOutputFormatJsonConverter))]
        public global::ElevenLabs.TTSOutputFormat? AgentOutputAudioFormat { get; set; }

        /// <summary>
        /// Deprecated: this field is a no-op and is ignored.<br/>
        /// Default Value: 3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("optimize_streaming_latency")]
        public int? OptimizeStreamingLatency { get; set; }

        /// <summary>
        /// The stability of generated speech<br/>
        /// Default Value: 0.5F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stability")]
        public double? Stability { get; set; }

        /// <summary>
        /// The speed of generated speech<br/>
        /// Default Value: 1F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// The similarity boost for generated speech<br/>
        /// Default Value: 0.8F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("similarity_boost")]
        public double? SimilarityBoost { get; set; }

        /// <summary>
        /// The clone strength for generated speech<br/>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clone_strength")]
        public double? CloneStrength { get; set; }

        /// <summary>
        /// The gain in dB for generated speech<br/>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gain_db")]
        public double? GainDb { get; set; }

        /// <summary>
        /// Method for converting numbers to words before converting text to speech. If set to SYSTEM_PROMPT, the system prompt will be updated to include normalization instructions. If set to ELEVENLABS, the text will be normalized after generation, incurring slight additional latency.<br/>
        /// Default Value: system_prompt
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_normalisation_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TextNormalisationTypeJsonConverter))]
        public global::ElevenLabs.TextNormalisationType? TextNormalisationType { get; set; }

        /// <summary>
        /// The pronunciation dictionary locators
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciation_dictionary_locators")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>? PronunciationDictionaryLocators { get; set; }

        /// <summary>
        /// Opt-in to SSML phoneme tag handling for V3 models. When enabled, phoneme tags (inline and from pronunciation dictionaries) are parsed into inline IPA before being sent to the model.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_phoneme_tags")]
        public bool? EnablePhonemeTags { get; set; }

        /// <summary>
        /// Optional TTS effects spec: filter preset, distance (proximity EQ), and environment (convolution reverb).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_effects")]
        public global::ElevenLabs.EffectsSpecOutput? AudioEffects { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TTSConversationalConfigOutput" /> class.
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
        public TTSConversationalConfigOutput(
            global::ElevenLabs.TTSConversationalModel? modelId,
            string? voiceId,
            global::System.Collections.Generic.IList<global::ElevenLabs.SupportedVoice>? supportedVoices,
            bool? expressiveMode,
            global::System.Collections.Generic.IList<global::ElevenLabs.SuggestedAudioTag>? suggestedAudioTags,
            global::ElevenLabs.TTSOutputFormat? agentOutputAudioFormat,
            double? stability,
            double? speed,
            double? similarityBoost,
            double? cloneStrength,
            double? gainDb,
            global::ElevenLabs.TextNormalisationType? textNormalisationType,
            global::System.Collections.Generic.IList<global::ElevenLabs.PydanticPronunciationDictionaryVersionLocator>? pronunciationDictionaryLocators,
            bool? enablePhonemeTags,
            global::ElevenLabs.EffectsSpecOutput? audioEffects)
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
        /// Initializes a new instance of the <see cref="TTSConversationalConfigOutput" /> class.
        /// </summary>
        public TTSConversationalConfigOutput()
        {
        }

    }
}