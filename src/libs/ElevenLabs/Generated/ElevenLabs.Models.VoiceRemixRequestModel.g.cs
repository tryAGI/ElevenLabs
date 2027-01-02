
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class VoiceRemixRequestModel
    {
        /// <summary>
        /// The change to make to the voice, such as 'Make this sound older.'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VoiceDescription { get; set; }

        /// <summary>
        /// Text to generate, text length has to be between 100 and 1000.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Whether to automatically generate a text suitable for the voice description.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_generate_text")]
        public bool? AutoGenerateText { get; set; }

        /// <summary>
        /// Controls the volume level of the generated voice. -1 is quietest, 1 is loudest, 0 corresponds to roughly -24 LUFS. Not supported with eleven_ttv_v4; describe the loudness in the voice description instead, such as 'a soft, whispery voice'.<br/>
        /// Default Value: 0.5F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loudness")]
        public double? Loudness { get; set; }

        /// <summary>
        /// Random number that controls the voice generation. Same seed with same inputs produces same voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public int? Seed { get; set; }

        /// <summary>
        /// Controls how closely the AI follows the prompt. Lower numbers give the AI more freedom to be creative, while higher numbers force it to stick more to the prompt. High numbers can cause voice to sound artificial or robotic. We recommend to use longer, more detailed prompts at lower Guidance Scale. With eleven_ttv_v4, values are limited to 2.5 to 7.5, and remixes don't use it.<br/>
        /// Default Value: 2
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guidance_scale")]
        public double? GuidanceScale { get; set; }

        /// <summary>
        /// Determines whether the Text to Voice previews should be included in the response. If true, only the generated IDs will be returned which can then be streamed via the /v1/text-to-voice/:generated_voice_id/stream endpoint.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream_previews")]
        public bool? StreamPreviews { get; set; }

        /// <summary>
        /// The remixing session id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remixing_session_id")]
        public string? RemixingSessionId { get; set; }

        /// <summary>
        /// The id of the remixing session iteration where these generations should be attached to. If not provided, a new iteration will be created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remixing_session_iteration_id")]
        public string? RemixingSessionIterationId { get; set; }

        /// <summary>
        /// How strongly the prompt edits the voice, from 0 (subtle) to 1 (full edit). Higher values follow the prompt more closely but can sound less like the original voice. Defaults to 0.6 with eleven_ttv_v4.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_strength")]
        public double? PromptStrength { get; set; }

        /// <summary>
        /// Model to use for the remix. Possible values: eleven_ttv_v3, eleven_ttv_v4.<br/>
        /// Default Value: eleven_ttv_v3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.VoiceRemixRequestModelModelIdJsonConverter))]
        public global::ElevenLabs.VoiceRemixRequestModelModelId? ModelId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceRemixRequestModel" /> class.
        /// </summary>
        /// <param name="voiceDescription">
        /// The change to make to the voice, such as 'Make this sound older.'
        /// </param>
        /// <param name="text">
        /// Text to generate, text length has to be between 100 and 1000.
        /// </param>
        /// <param name="autoGenerateText">
        /// Whether to automatically generate a text suitable for the voice description.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="loudness">
        /// Controls the volume level of the generated voice. -1 is quietest, 1 is loudest, 0 corresponds to roughly -24 LUFS. Not supported with eleven_ttv_v4; describe the loudness in the voice description instead, such as 'a soft, whispery voice'.<br/>
        /// Default Value: 0.5F
        /// </param>
        /// <param name="seed">
        /// Random number that controls the voice generation. Same seed with same inputs produces same voice.
        /// </param>
        /// <param name="guidanceScale">
        /// Controls how closely the AI follows the prompt. Lower numbers give the AI more freedom to be creative, while higher numbers force it to stick more to the prompt. High numbers can cause voice to sound artificial or robotic. We recommend to use longer, more detailed prompts at lower Guidance Scale. With eleven_ttv_v4, values are limited to 2.5 to 7.5, and remixes don't use it.<br/>
        /// Default Value: 2
        /// </param>
        /// <param name="streamPreviews">
        /// Determines whether the Text to Voice previews should be included in the response. If true, only the generated IDs will be returned which can then be streamed via the /v1/text-to-voice/:generated_voice_id/stream endpoint.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="remixingSessionId">
        /// The remixing session id.
        /// </param>
        /// <param name="remixingSessionIterationId">
        /// The id of the remixing session iteration where these generations should be attached to. If not provided, a new iteration will be created.
        /// </param>
        /// <param name="promptStrength">
        /// How strongly the prompt edits the voice, from 0 (subtle) to 1 (full edit). Higher values follow the prompt more closely but can sound less like the original voice. Defaults to 0.6 with eleven_ttv_v4.
        /// </param>
        /// <param name="modelId">
        /// Model to use for the remix. Possible values: eleven_ttv_v3, eleven_ttv_v4.<br/>
        /// Default Value: eleven_ttv_v3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VoiceRemixRequestModel(
            string voiceDescription,
            string? text,
            bool? autoGenerateText,
            double? loudness,
            int? seed,
            double? guidanceScale,
            bool? streamPreviews,
            string? remixingSessionId,
            string? remixingSessionIterationId,
            double? promptStrength,
            global::ElevenLabs.VoiceRemixRequestModelModelId? modelId)
        {
            this.VoiceDescription = voiceDescription ?? throw new global::System.ArgumentNullException(nameof(voiceDescription));
            this.Text = text;
            this.AutoGenerateText = autoGenerateText;
            this.Loudness = loudness;
            this.Seed = seed;
            this.GuidanceScale = guidanceScale;
            this.StreamPreviews = streamPreviews;
            this.RemixingSessionId = remixingSessionId;
            this.RemixingSessionIterationId = remixingSessionIterationId;
            this.PromptStrength = promptStrength;
            this.ModelId = modelId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceRemixRequestModel" /> class.
        /// </summary>
        public VoiceRemixRequestModel()
        {
        }

    }
}