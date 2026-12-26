
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The lipsync of a language's output, made from the project's stored video.
    /// </summary>
    public sealed partial class DubbingLanguageLipsync
    {
        /// <summary>
        /// `pending` while the project's video is still being stored, `processing` while it is made, then `completed` or `failed`. `rejected` when the video can't be lipsynced, such as one longer than the maximum duration or without audio, or the workspace hasn't enough credits for it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.DubbingLanguageLipsyncStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.DubbingLanguageLipsyncStatus Status { get; set; }

        /// <summary>
        /// Whether it was made from an older output than the language's current one, after a re-dub that wasn't lipsynced.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stale")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Stale { get; set; }

        /// <summary>
        /// Signed download URL for the lipsynced video once `completed`, valid for at least one hour after it is issued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("synced_video")]
        public string? SyncedVideo { get; set; }

        /// <summary>
        /// Why it failed; null unless `status` is `failed` or `rejected`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::ElevenLabs.DubbingError? Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DubbingLanguageLipsync" /> class.
        /// </summary>
        /// <param name="status">
        /// `pending` while the project's video is still being stored, `processing` while it is made, then `completed` or `failed`. `rejected` when the video can't be lipsynced, such as one longer than the maximum duration or without audio, or the workspace hasn't enough credits for it.
        /// </param>
        /// <param name="stale">
        /// Whether it was made from an older output than the language's current one, after a re-dub that wasn't lipsynced.
        /// </param>
        /// <param name="syncedVideo">
        /// Signed download URL for the lipsynced video once `completed`, valid for at least one hour after it is issued.
        /// </param>
        /// <param name="error">
        /// Why it failed; null unless `status` is `failed` or `rejected`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DubbingLanguageLipsync(
            global::ElevenLabs.DubbingLanguageLipsyncStatus status,
            bool stale,
            string? syncedVideo,
            global::ElevenLabs.DubbingError? error)
        {
            this.Status = status;
            this.Stale = stale;
            this.SyncedVideo = syncedVideo;
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DubbingLanguageLipsync" /> class.
        /// </summary>
        public DubbingLanguageLipsync()
        {
        }

    }
}