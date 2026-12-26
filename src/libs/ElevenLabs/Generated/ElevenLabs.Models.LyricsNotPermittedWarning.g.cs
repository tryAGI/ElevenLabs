
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LyricsNotPermittedWarning
    {
        /// <summary>
        /// Identifies this warning; branch on it to read the other fields.
        /// </summary>
        /// <default>"lyrics_not_permitted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "lyrics_not_permitted";

        /// <summary>
        /// Segments whose lyrics matched licensed music. They were left untranslated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("segment_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SegmentIds { get; set; }

        /// <summary>
        /// Human-readable description of the warning, for display. The wording may change at any time, so we recommend branching on `type` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LyricsNotPermittedWarning" /> class.
        /// </summary>
        /// <param name="segmentIds">
        /// Segments whose lyrics matched licensed music. They were left untranslated.
        /// </param>
        /// <param name="message">
        /// Human-readable description of the warning, for display. The wording may change at any time, so we recommend branching on `type` instead.
        /// </param>
        /// <param name="type">
        /// Identifies this warning; branch on it to read the other fields.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LyricsNotPermittedWarning(
            global::System.Collections.Generic.IList<string> segmentIds,
            string message,
            string type = "lyrics_not_permitted")
        {
            this.Type = type;
            this.SegmentIds = segmentIds ?? throw new global::System.ArgumentNullException(nameof(segmentIds));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LyricsNotPermittedWarning" /> class.
        /// </summary>
        public LyricsNotPermittedWarning()
        {
        }

    }
}