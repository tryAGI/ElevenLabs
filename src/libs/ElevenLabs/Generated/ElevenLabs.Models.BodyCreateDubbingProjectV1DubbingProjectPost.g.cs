
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyCreateDubbingProjectV1DubbingProjectPost
    {
        /// <summary>
        /// The source media file to dub: an audio or video file of at most 3 GiB. Provide this or `source_url`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        public byte[]? File { get; set; }

        /// <summary>
        /// The source media file to dub: an audio or video file of at most 3 GiB. Provide this or `source_url`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        public string? Filename { get; set; }

        /// <summary>
        /// Public HTTP(S) URL the source media is fetched from server-side, subject to the same size and format limits as an upload. Provide this or `file`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_url")]
        public string? SourceUrl { get; set; }

        /// <summary>
        /// Optional free-form string (at most 500 characters) to identify the project on your end. Stored and echoed back verbatim; it does not affect the dub.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference")]
        public string? Reference { get; set; }

        /// <summary>
        /// BCP-47 language tag of the source media; must be a language the transcription model supports. Any region or script subtag is ignored, since transcription is per-language. Omit to auto-detect.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_language")]
        public string? SourceLanguage { get; set; }

        /// <summary>
        /// Dubbing model (`dubbing_v1`, `dubbing_v2` or `dubbing_v2.5`) every language target of this project is dubbed with. Defaults to `dubbing_v2.5`. Fixed at create time — the source is prepared for this model, so neither the project nor an individual target can change it later.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.BodyCreateDubbingProjectV1DubbingProjectPostModelId?, string>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.BodyCreateDubbingProjectV1DubbingProjectPostModelId?, string>? ModelId { get; set; }

        /// <summary>
        /// Key terms to bias transcription and translation toward (for example, product or brand names). At most 1,000 terms; each term at most 50 characters and 5 words; the characters `&lt;&gt;{}[]\` are not allowed. Terms are trimmed and deduplicated. Repeat the field once per term, or pass a single JSON array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keyterms")]
        public global::System.Collections.Generic.IList<string>? Keyterms { get; set; }

        /// <summary>
        /// IDs of workspace webhooks to notify as this project progresses — the alternative to polling, and what we recommend. Each receives a `dubbing_project_ready` or `dubbing_project_failed` event for the project, and a `dubbing_language_completed` or `dubbing_language_failed` event for every language under it; `dubbing_language_completed` carries the output download URLs. At most 3 IDs, each already configured in your workspace — see [Webhooks](https://elevenlabs.io/docs/eleven-api/resources/webhooks) for how to create one and verify its signature. Repeat the field once per ID, or pass a single JSON array or comma-separated string. Delivery is best-effort and can repeat, so we recommend handling events idempotently.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_ids")]
        public global::System.Collections.Generic.IList<string>? WebhookIds { get; set; }

        /// <summary>
        /// Optional shortcut: also create a language target in this BCP-47 language, queued to start once the project is ready — equivalent to creating the project and then creating one language target. Must be one of the [languages the dubbing model supports](https://elevenlabs.io/docs/help-center/product/dubbing/which-languages-are-supported-in-dubbing), and a region-qualified tag must be one of the supported dialects. This is the first language target, so it consumes the project's minimum charge rather than adding to it. Its ID is returned in `language_ids`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_language")]
        public string? TargetLanguage { get; set; }

        /// <summary>
        /// Queue priority of this project, from 0 (lowest, the default) to 9 (highest). When your workspace has more dubbing work waiting than its concurrency limit allows, waiting work from higher-priority projects on the same model starts first; work of equal priority starts in the order it was submitted. It only reorders your own waiting work (shared by all workspaces under one consolidated billing account), and does not affect work already running, cost, or your place relative to other accounts.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public int? Priority { get; set; }

        /// <summary>
        /// Lipsync every language's first dub once it lands, including languages added later, billed per minute of video. Needs a video source; each language reports its lipsync, with the synced video's download URL, in `lipsync`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lipsync")]
        public bool? Lipsync { get; set; }

        /// <summary>
        /// Languages of this project default to dubbing every speaker with a library voice instead of a clone of their own. Only a default; each language can override it in `voice_settings`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_voice_cloning")]
        public bool? DisableVoiceCloning { get; set; }

        /// <summary>
        /// Enterprise only. Optional JSON transcript to use instead of transcribing the source: a `{"segments": [...]}` document, at most 20,000 segments and 4 MiB. See [Bring your own transcript](https://elevenlabs.io/docs/eleven-api/guides/how-to/dubbing/bring-your-own-transcript) for the segment fields and their constraints. `source_language` is required whenever a transcript is provided. If any segment carries a `translation`, `target_language` is required and every segment must carry one; those translations seed the target created via `target_language`, which then skips machine translation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        public byte[]? Transcript { get; set; }

        /// <summary>
        /// Enterprise only. Optional JSON transcript to use instead of transcribing the source: a `{"segments": [...]}` document, at most 20,000 segments and 4 MiB. See [Bring your own transcript](https://elevenlabs.io/docs/eleven-api/guides/how-to/dubbing/bring-your-own-transcript) for the segment fields and their constraints. `source_language` is required whenever a transcript is provided. If any segment carries a `translation`, `target_language` is required and every segment must carry one; those translations seed the target created via `target_language`, which then skips machine translation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriptname")]
        public string? Transcriptname { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyCreateDubbingProjectV1DubbingProjectPost" /> class.
        /// </summary>
        /// <param name="file">
        /// The source media file to dub: an audio or video file of at most 3 GiB. Provide this or `source_url`, not both.
        /// </param>
        /// <param name="filename">
        /// The source media file to dub: an audio or video file of at most 3 GiB. Provide this or `source_url`, not both.
        /// </param>
        /// <param name="sourceUrl">
        /// Public HTTP(S) URL the source media is fetched from server-side, subject to the same size and format limits as an upload. Provide this or `file`, not both.
        /// </param>
        /// <param name="reference">
        /// Optional free-form string (at most 500 characters) to identify the project on your end. Stored and echoed back verbatim; it does not affect the dub.
        /// </param>
        /// <param name="sourceLanguage">
        /// BCP-47 language tag of the source media; must be a language the transcription model supports. Any region or script subtag is ignored, since transcription is per-language. Omit to auto-detect.
        /// </param>
        /// <param name="modelId">
        /// Dubbing model (`dubbing_v1`, `dubbing_v2` or `dubbing_v2.5`) every language target of this project is dubbed with. Defaults to `dubbing_v2.5`. Fixed at create time — the source is prepared for this model, so neither the project nor an individual target can change it later.
        /// </param>
        /// <param name="keyterms">
        /// Key terms to bias transcription and translation toward (for example, product or brand names). At most 1,000 terms; each term at most 50 characters and 5 words; the characters `&lt;&gt;{}[]\` are not allowed. Terms are trimmed and deduplicated. Repeat the field once per term, or pass a single JSON array.
        /// </param>
        /// <param name="webhookIds">
        /// IDs of workspace webhooks to notify as this project progresses — the alternative to polling, and what we recommend. Each receives a `dubbing_project_ready` or `dubbing_project_failed` event for the project, and a `dubbing_language_completed` or `dubbing_language_failed` event for every language under it; `dubbing_language_completed` carries the output download URLs. At most 3 IDs, each already configured in your workspace — see [Webhooks](https://elevenlabs.io/docs/eleven-api/resources/webhooks) for how to create one and verify its signature. Repeat the field once per ID, or pass a single JSON array or comma-separated string. Delivery is best-effort and can repeat, so we recommend handling events idempotently.
        /// </param>
        /// <param name="targetLanguage">
        /// Optional shortcut: also create a language target in this BCP-47 language, queued to start once the project is ready — equivalent to creating the project and then creating one language target. Must be one of the [languages the dubbing model supports](https://elevenlabs.io/docs/help-center/product/dubbing/which-languages-are-supported-in-dubbing), and a region-qualified tag must be one of the supported dialects. This is the first language target, so it consumes the project's minimum charge rather than adding to it. Its ID is returned in `language_ids`.
        /// </param>
        /// <param name="priority">
        /// Queue priority of this project, from 0 (lowest, the default) to 9 (highest). When your workspace has more dubbing work waiting than its concurrency limit allows, waiting work from higher-priority projects on the same model starts first; work of equal priority starts in the order it was submitted. It only reorders your own waiting work (shared by all workspaces under one consolidated billing account), and does not affect work already running, cost, or your place relative to other accounts.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="lipsync">
        /// Lipsync every language's first dub once it lands, including languages added later, billed per minute of video. Needs a video source; each language reports its lipsync, with the synced video's download URL, in `lipsync`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="disableVoiceCloning">
        /// Languages of this project default to dubbing every speaker with a library voice instead of a clone of their own. Only a default; each language can override it in `voice_settings`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="transcript">
        /// Enterprise only. Optional JSON transcript to use instead of transcribing the source: a `{"segments": [...]}` document, at most 20,000 segments and 4 MiB. See [Bring your own transcript](https://elevenlabs.io/docs/eleven-api/guides/how-to/dubbing/bring-your-own-transcript) for the segment fields and their constraints. `source_language` is required whenever a transcript is provided. If any segment carries a `translation`, `target_language` is required and every segment must carry one; those translations seed the target created via `target_language`, which then skips machine translation.
        /// </param>
        /// <param name="transcriptname">
        /// Enterprise only. Optional JSON transcript to use instead of transcribing the source: a `{"segments": [...]}` document, at most 20,000 segments and 4 MiB. See [Bring your own transcript](https://elevenlabs.io/docs/eleven-api/guides/how-to/dubbing/bring-your-own-transcript) for the segment fields and their constraints. `source_language` is required whenever a transcript is provided. If any segment carries a `translation`, `target_language` is required and every segment must carry one; those translations seed the target created via `target_language`, which then skips machine translation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyCreateDubbingProjectV1DubbingProjectPost(
            byte[]? file,
            string? filename,
            string? sourceUrl,
            string? reference,
            string? sourceLanguage,
            global::ElevenLabs.AnyOf<global::ElevenLabs.BodyCreateDubbingProjectV1DubbingProjectPostModelId?, string>? modelId,
            global::System.Collections.Generic.IList<string>? keyterms,
            global::System.Collections.Generic.IList<string>? webhookIds,
            string? targetLanguage,
            int? priority,
            bool? lipsync,
            bool? disableVoiceCloning,
            byte[]? transcript,
            string? transcriptname)
        {
            this.File = file;
            this.Filename = filename;
            this.SourceUrl = sourceUrl;
            this.Reference = reference;
            this.SourceLanguage = sourceLanguage;
            this.ModelId = modelId;
            this.Keyterms = keyterms;
            this.WebhookIds = webhookIds;
            this.TargetLanguage = targetLanguage;
            this.Priority = priority;
            this.Lipsync = lipsync;
            this.DisableVoiceCloning = disableVoiceCloning;
            this.Transcript = transcript;
            this.Transcriptname = transcriptname;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyCreateDubbingProjectV1DubbingProjectPost" /> class.
        /// </summary>
        public BodyCreateDubbingProjectV1DubbingProjectPost()
        {
        }

    }
}