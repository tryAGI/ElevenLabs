
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// One segment of a source transcript.
    /// </summary>
    public sealed partial class DubbingTranscriptSegment
    {
        /// <summary>
        /// Stable identifier of the segment, used to address it in edit requests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The transcribed text of the segment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Identifier of the segment's speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SpeakerId { get; set; }

        /// <summary>
        /// Start time of the segment, in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_s")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartS { get; set; }

        /// <summary>
        /// End time of the segment, in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_s")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EndS { get; set; }

        /// <summary>
        /// The caller-supplied external ID for this segment, if one was provided.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_id")]
        public string? ExternalId { get; set; }

        /// <summary>
        /// Whether the segment is excluded from dubbing, keeping the source audio over its span. Set by an editor, or by the pipeline when it can't dub the segment.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

        /// <summary>
        /// Why the pipeline is holding the segment disabled, or null if it is not. `licensed_lyrics`: the segment matched licensed music and cannot be enabled. New reasons may be added, so treat an unrecognized value as a hold.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled_reason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DubbingTranscriptSegment" /> class.
        /// </summary>
        /// <param name="id">
        /// Stable identifier of the segment, used to address it in edit requests.
        /// </param>
        /// <param name="text">
        /// The transcribed text of the segment.
        /// </param>
        /// <param name="speakerId">
        /// Identifier of the segment's speaker.
        /// </param>
        /// <param name="startS">
        /// Start time of the segment, in seconds.
        /// </param>
        /// <param name="endS">
        /// End time of the segment, in seconds.
        /// </param>
        /// <param name="externalId">
        /// The caller-supplied external ID for this segment, if one was provided.
        /// </param>
        /// <param name="disabled">
        /// Whether the segment is excluded from dubbing, keeping the source audio over its span. Set by an editor, or by the pipeline when it can't dub the segment.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="disabledReason">
        /// Why the pipeline is holding the segment disabled, or null if it is not. `licensed_lyrics`: the segment matched licensed music and cannot be enabled. New reasons may be added, so treat an unrecognized value as a hold.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DubbingTranscriptSegment(
            string id,
            string text,
            string speakerId,
            double startS,
            double endS,
            string? externalId,
            bool? disabled,
            string? disabledReason)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.SpeakerId = speakerId ?? throw new global::System.ArgumentNullException(nameof(speakerId));
            this.StartS = startS;
            this.EndS = endS;
            this.ExternalId = externalId;
            this.Disabled = disabled;
            this.DisabledReason = disabledReason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DubbingTranscriptSegment" /> class.
        /// </summary>
        public DubbingTranscriptSegment()
        {
        }

    }
}