
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyCreateLipsyncJobV1LipsyncPost
    {
        /// <summary>
        /// The video to lipsync, of at most 3 GiB and 60 minutes. Provide this or `video_url`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_file")]
        public byte[]? VideoFile { get; set; }

        /// <summary>
        /// The video to lipsync, of at most 3 GiB and 60 minutes. Provide this or `video_url`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_filename")]
        public string? VideoFilename { get; set; }

        /// <summary>
        /// Public HTTP(S) URL the video is fetched from server-side, subject to the same limits as `video_file`. Provide this or `video_file`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_url")]
        public string? VideoUrl { get; set; }

        /// <summary>
        /// Optional audio to lipsync the video to, replacing its own audio track: an audio file, or a video file whose audio track is used, of at most 3 GiB. It must not be longer than the video. Provide at most one of this or `audio_url`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_file")]
        public byte[]? AudioFile { get; set; }

        /// <summary>
        /// Optional audio to lipsync the video to, replacing its own audio track: an audio file, or a video file whose audio track is used, of at most 3 GiB. It must not be longer than the video. Provide at most one of this or `audio_url`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_filename")]
        public string? AudioFilename { get; set; }

        /// <summary>
        /// Public HTTP(S) URL of optional audio to lipsync the video to, fetched server-side, subject to the same limits as `audio_file`. Provide at most one of this or `audio_file`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_url")]
        public string? AudioUrl { get; set; }

        /// <summary>
        /// Identifier of the lipsync model to use.<br/>
        /// Default Value: eleven_lipsync_v1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        public string? ModelId { get; set; }

        /// <summary>
        /// Optional free-form string (at most 500 characters) to identify the job on your end. Stored and echoed back verbatim; it does not affect the lipsync.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference")]
        public string? Reference { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyCreateLipsyncJobV1LipsyncPost" /> class.
        /// </summary>
        /// <param name="videoFile">
        /// The video to lipsync, of at most 3 GiB and 60 minutes. Provide this or `video_url`, not both.
        /// </param>
        /// <param name="videoFilename">
        /// The video to lipsync, of at most 3 GiB and 60 minutes. Provide this or `video_url`, not both.
        /// </param>
        /// <param name="videoUrl">
        /// Public HTTP(S) URL the video is fetched from server-side, subject to the same limits as `video_file`. Provide this or `video_file`, not both.
        /// </param>
        /// <param name="audioFile">
        /// Optional audio to lipsync the video to, replacing its own audio track: an audio file, or a video file whose audio track is used, of at most 3 GiB. It must not be longer than the video. Provide at most one of this or `audio_url`.
        /// </param>
        /// <param name="audioFilename">
        /// Optional audio to lipsync the video to, replacing its own audio track: an audio file, or a video file whose audio track is used, of at most 3 GiB. It must not be longer than the video. Provide at most one of this or `audio_url`.
        /// </param>
        /// <param name="audioUrl">
        /// Public HTTP(S) URL of optional audio to lipsync the video to, fetched server-side, subject to the same limits as `audio_file`. Provide at most one of this or `audio_file`.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the lipsync model to use.<br/>
        /// Default Value: eleven_lipsync_v1
        /// </param>
        /// <param name="reference">
        /// Optional free-form string (at most 500 characters) to identify the job on your end. Stored and echoed back verbatim; it does not affect the lipsync.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyCreateLipsyncJobV1LipsyncPost(
            byte[]? videoFile,
            string? videoFilename,
            string? videoUrl,
            byte[]? audioFile,
            string? audioFilename,
            string? audioUrl,
            string? modelId,
            string? reference)
        {
            this.VideoFile = videoFile;
            this.VideoFilename = videoFilename;
            this.VideoUrl = videoUrl;
            this.AudioFile = audioFile;
            this.AudioFilename = audioFilename;
            this.AudioUrl = audioUrl;
            this.ModelId = modelId;
            this.Reference = reference;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyCreateLipsyncJobV1LipsyncPost" /> class.
        /// </summary>
        public BodyCreateLipsyncJobV1LipsyncPost()
        {
        }

    }
}