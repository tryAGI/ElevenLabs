
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LipsyncResponse
    {
        /// <summary>
        /// Unique identifier of the lipsync job.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lipsync_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LipsyncId { get; set; }

        /// <summary>
        /// `preparing` while the media is fetched and prepared, `queued` while it waits for a lipsync worker, `processing` while it is lipsynced, `completed` once the lipsynced video is ready, `rejected` when the source can't be lipsynced (too long, no audio, unreadable) or the workspace hasn't enough credits for it, or `failed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.LipsyncResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.LipsyncResponseStatus Status { get; set; }

        /// <summary>
        /// Identifier of the lipsync model used for the job.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelId { get; set; }

        /// <summary>
        /// The `reference` passed at creation, echoed verbatim.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference")]
        public string? Reference { get; set; }

        /// <summary>
        /// Duration of the source video, in seconds; `null` until the video has been processed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_s")]
        public double? DurationS { get; set; }

        /// <summary>
        /// Signed output URLs; `null` unless `status` is `completed`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputs")]
        public global::ElevenLabs.LipsyncOutputs? Outputs { get; set; }

        /// <summary>
        /// Why the job failed; `null` unless `status` is `failed` or `rejected`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::ElevenLabs.DubbingError? Error { get; set; }

        /// <summary>
        /// When the job was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the job completed or failed; `null` while it is in progress.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completed_at")]
        public global::System.DateTime? CompletedAt { get; set; }

        /// <summary>
        /// When the job and its output are scheduled for deletion; from then on the job can no longer be fetched. `null` while it is in progress.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LipsyncResponse" /> class.
        /// </summary>
        /// <param name="lipsyncId">
        /// Unique identifier of the lipsync job.
        /// </param>
        /// <param name="status">
        /// `preparing` while the media is fetched and prepared, `queued` while it waits for a lipsync worker, `processing` while it is lipsynced, `completed` once the lipsynced video is ready, `rejected` when the source can't be lipsynced (too long, no audio, unreadable) or the workspace hasn't enough credits for it, or `failed`.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the lipsync model used for the job.
        /// </param>
        /// <param name="createdAt">
        /// When the job was created.
        /// </param>
        /// <param name="reference">
        /// The `reference` passed at creation, echoed verbatim.
        /// </param>
        /// <param name="durationS">
        /// Duration of the source video, in seconds; `null` until the video has been processed.
        /// </param>
        /// <param name="outputs">
        /// Signed output URLs; `null` unless `status` is `completed`.
        /// </param>
        /// <param name="error">
        /// Why the job failed; `null` unless `status` is `failed` or `rejected`.
        /// </param>
        /// <param name="completedAt">
        /// When the job completed or failed; `null` while it is in progress.
        /// </param>
        /// <param name="expiresAt">
        /// When the job and its output are scheduled for deletion; from then on the job can no longer be fetched. `null` while it is in progress.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LipsyncResponse(
            string lipsyncId,
            global::ElevenLabs.LipsyncResponseStatus status,
            string modelId,
            global::System.DateTime createdAt,
            string? reference,
            double? durationS,
            global::ElevenLabs.LipsyncOutputs? outputs,
            global::ElevenLabs.DubbingError? error,
            global::System.DateTime? completedAt,
            global::System.DateTime? expiresAt)
        {
            this.LipsyncId = lipsyncId ?? throw new global::System.ArgumentNullException(nameof(lipsyncId));
            this.Status = status;
            this.ModelId = modelId ?? throw new global::System.ArgumentNullException(nameof(modelId));
            this.Reference = reference;
            this.DurationS = durationS;
            this.Outputs = outputs;
            this.Error = error;
            this.CreatedAt = createdAt;
            this.CompletedAt = completedAt;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LipsyncResponse" /> class.
        /// </summary>
        public LipsyncResponse()
        {
        }

    }
}