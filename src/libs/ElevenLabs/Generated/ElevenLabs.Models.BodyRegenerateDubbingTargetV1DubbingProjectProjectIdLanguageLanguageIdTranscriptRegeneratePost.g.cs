
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyRegenerateDubbingTargetV1DubbingProjectProjectIdLanguageLanguageIdTranscriptRegeneratePost
    {
        /// <summary>
        /// Segments to re-dub even though they have not been edited, for a fresh take. Billed like edited segments. Edited segments are re-dubbed either way.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("segment_ids")]
        public global::System.Collections.Generic.IList<string>? SegmentIds { get; set; }

        /// <summary>
        /// Lipsync the re-dub's output once it lands. Billed per minute of video in full: the free-regeneration allowance covers only the dub. Refused while this language's last lipsync is still being made.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lipsync")]
        public bool? Lipsync { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyRegenerateDubbingTargetV1DubbingProjectProjectIdLanguageLanguageIdTranscriptRegeneratePost" /> class.
        /// </summary>
        /// <param name="segmentIds">
        /// Segments to re-dub even though they have not been edited, for a fresh take. Billed like edited segments. Edited segments are re-dubbed either way.
        /// </param>
        /// <param name="lipsync">
        /// Lipsync the re-dub's output once it lands. Billed per minute of video in full: the free-regeneration allowance covers only the dub. Refused while this language's last lipsync is still being made.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyRegenerateDubbingTargetV1DubbingProjectProjectIdLanguageLanguageIdTranscriptRegeneratePost(
            global::System.Collections.Generic.IList<string>? segmentIds,
            bool? lipsync)
        {
            this.SegmentIds = segmentIds;
            this.Lipsync = lipsync;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyRegenerateDubbingTargetV1DubbingProjectProjectIdLanguageLanguageIdTranscriptRegeneratePost" /> class.
        /// </summary>
        public BodyRegenerateDubbingTargetV1DubbingProjectProjectIdLanguageLanguageIdTranscriptRegeneratePost()
        {
        }

    }
}