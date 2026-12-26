
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Signed, time-limited download URLs for a lipsync job's outputs.
    /// </summary>
    public sealed partial class LipsyncOutputs
    {
        /// <summary>
        /// Signed URL for the lipsynced video, in MP4. The link is valid for at least one hour after it is issued; re-read the job for a fresh one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("synced_video")]
        public string? SyncedVideo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LipsyncOutputs" /> class.
        /// </summary>
        /// <param name="syncedVideo">
        /// Signed URL for the lipsynced video, in MP4. The link is valid for at least one hour after it is issued; re-read the job for a fresh one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LipsyncOutputs(
            string? syncedVideo)
        {
            this.SyncedVideo = syncedVideo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LipsyncOutputs" /> class.
        /// </summary>
        public LipsyncOutputs()
        {
        }

    }
}