
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Chunk-level detail of the transcription with timing information.<br/>
    /// Example: {"language_code":"en","language_probability":0.98,"text":"Hello world!","words":[{"end":0.5,"logprob":-0.124,"speaker_id":"speaker_1","start":0.0,"text":"Hello","type":"word"},{"end":0.5,"logprob":0.0,"speaker_id":"speaker_1","start":0.5,"text":" ","type":"spacing"},{"end":1.2,"logprob":-0.089,"speaker_id":"speaker_1","start":0.5,"text":"world!","type":"word"}]}
    /// </summary>
    public sealed partial class SpeechToTextChunkResponseModel
    {
        /// <summary>
        /// The detected language code (e.g. 'eng' for English).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LanguageCode { get; set; }

        /// <summary>
        /// The confidence score of the language detection (0 to 1).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_probability")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LanguageProbability { get; set; }

        /// <summary>
        /// The raw text of the transcription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// List of words with their timing information.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("words")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.SpeechToTextWordResponseModel> Words { get; set; }

        /// <summary>
        /// The channel index this transcript belongs to (for multichannel audio).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channel_index")]
        public int? ChannelIndex { get; set; }

        /// <summary>
        /// Requested additional formats of the transcript.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_formats")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.AdditionalFormatResponseModel?>? AdditionalFormats { get; set; }

        /// <summary>
        /// The transcription ID of the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcription_id")]
        public string? TranscriptionId { get; set; }

        /// <summary>
        /// List of detected entities with their text, type, and character positions in the transcript.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entities")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.DetectedEntity>? Entities { get; set; }

        /// <summary>
        /// The duration of the audio that was transcribed in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_duration_secs")]
        public double? AudioDurationSecs { get; set; }

        /// <summary>
        /// Result of the optional transcript edit: the edited text, or an error if it could not be produced. Absent when no edit was requested. On success, both `text` and `edited_text` hold the edited transcript; compare them with the top-level `text` to see what changed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edited_transcript")]
        public global::ElevenLabs.EditedTranscriptVariant1? EditedTranscript { get; set; }

        /// <summary>
        /// Names inferred for diarized speakers, keyed by speaker_id. Only set when infer_speaker_names is true. If several speakers get the same name, later ones get a ' (2)', ' (3)', ... suffix.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker_names")]
        public global::System.Collections.Generic.Dictionary<string, string>? SpeakerNames { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechToTextChunkResponseModel" /> class.
        /// </summary>
        /// <param name="languageCode">
        /// The detected language code (e.g. 'eng' for English).
        /// </param>
        /// <param name="languageProbability">
        /// The confidence score of the language detection (0 to 1).
        /// </param>
        /// <param name="text">
        /// The raw text of the transcription.
        /// </param>
        /// <param name="words">
        /// List of words with their timing information.
        /// </param>
        /// <param name="channelIndex">
        /// The channel index this transcript belongs to (for multichannel audio).
        /// </param>
        /// <param name="additionalFormats">
        /// Requested additional formats of the transcript.
        /// </param>
        /// <param name="transcriptionId">
        /// The transcription ID of the response.
        /// </param>
        /// <param name="entities">
        /// List of detected entities with their text, type, and character positions in the transcript.
        /// </param>
        /// <param name="audioDurationSecs">
        /// The duration of the audio that was transcribed in seconds.
        /// </param>
        /// <param name="editedTranscript">
        /// Result of the optional transcript edit: the edited text, or an error if it could not be produced. Absent when no edit was requested. On success, both `text` and `edited_text` hold the edited transcript; compare them with the top-level `text` to see what changed.
        /// </param>
        /// <param name="speakerNames">
        /// Names inferred for diarized speakers, keyed by speaker_id. Only set when infer_speaker_names is true. If several speakers get the same name, later ones get a ' (2)', ' (3)', ... suffix.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechToTextChunkResponseModel(
            string languageCode,
            double languageProbability,
            string text,
            global::System.Collections.Generic.IList<global::ElevenLabs.SpeechToTextWordResponseModel> words,
            int? channelIndex,
            global::System.Collections.Generic.IList<global::ElevenLabs.AdditionalFormatResponseModel?>? additionalFormats,
            string? transcriptionId,
            global::System.Collections.Generic.IList<global::ElevenLabs.DetectedEntity>? entities,
            double? audioDurationSecs,
            global::ElevenLabs.EditedTranscriptVariant1? editedTranscript,
            global::System.Collections.Generic.Dictionary<string, string>? speakerNames)
        {
            this.LanguageCode = languageCode ?? throw new global::System.ArgumentNullException(nameof(languageCode));
            this.LanguageProbability = languageProbability;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Words = words ?? throw new global::System.ArgumentNullException(nameof(words));
            this.ChannelIndex = channelIndex;
            this.AdditionalFormats = additionalFormats;
            this.TranscriptionId = transcriptionId;
            this.Entities = entities;
            this.AudioDurationSecs = audioDurationSecs;
            this.EditedTranscript = editedTranscript;
            this.SpeakerNames = speakerNames;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechToTextChunkResponseModel" /> class.
        /// </summary>
        public SpeechToTextChunkResponseModel()
        {
        }

    }
}