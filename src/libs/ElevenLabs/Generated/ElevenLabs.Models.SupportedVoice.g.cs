
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SupportedVoice
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VoiceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_family")]
        public global::ElevenLabs.TTSModelFamily? ModelFamily { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("optimize_streaming_latency")]
        public int? OptimizeStreamingLatency { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stability")]
        public double? Stability { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("similarity_boost")]
        public double? SimilarityBoost { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clone_strength")]
        public double? CloneStrength { get; set; }

        /// <summary>
        /// Default Value: 0F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gain_db")]
        public double? GainDb { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportedVoice" /> class.
        /// </summary>
        /// <param name="label"></param>
        /// <param name="voiceId"></param>
        /// <param name="description"></param>
        /// <param name="language"></param>
        /// <param name="modelFamily"></param>
        /// <param name="optimizeStreamingLatency"></param>
        /// <param name="stability"></param>
        /// <param name="speed"></param>
        /// <param name="similarityBoost"></param>
        /// <param name="cloneStrength"></param>
        /// <param name="gainDb">
        /// Default Value: 0F
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SupportedVoice(
            string label,
            string voiceId,
            string? description,
            string? language,
            global::ElevenLabs.TTSModelFamily? modelFamily,
            int? optimizeStreamingLatency,
            double? stability,
            double? speed,
            double? similarityBoost,
            double? cloneStrength,
            double? gainDb)
        {
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.VoiceId = voiceId ?? throw new global::System.ArgumentNullException(nameof(voiceId));
            this.Description = description;
            this.Language = language;
            this.ModelFamily = modelFamily;
            this.OptimizeStreamingLatency = optimizeStreamingLatency;
            this.Stability = stability;
            this.Speed = speed;
            this.SimilarityBoost = similarityBoost;
            this.CloneStrength = cloneStrength;
            this.GainDb = gainDb;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportedVoice" /> class.
        /// </summary>
        public SupportedVoice()
        {
        }

    }
}