
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"asr":{"keywords":[],"provider":"elevenlabs","quality":"high","user_input_audio_format":"pcm_16000"},"auth":{"enable_auth":false},"call_limits":{"agent_concurrency_limit":-1,"bursting_enabled":true,"daily_limit":100000},"cascade_timeout_seconds":4.0,"conversation":{"client_events":["audio","interruption","agent_response","user_transcript"],"max_duration_seconds":600},"language":"en","metadata":{"created_at_unix_secs":1714000000,"created_from":"api","last_updated_from":"api","updated_at_unix_secs":1714000000},"name":"My Speech Engine","overrides":{"first_message":false},"privacy":{"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false},"speech_engine":{"request_headers":{},"ws_url":"wss://example.com/transcript"},"speech_engine_id":"seng_3701k3ttaq12ewp8b7qv5rfyszkz","tags":["production","v1"],"tts":{"agent_output_audio_format":"pcm_16000","model_id":"eleven_flash_v2","optimize_streaming_latency":3,"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"},"turn":{"mode":"turn","silence_end_call_timeout":-1,"turn_eagerness":"normal","turn_timeout":7.0},"vad":{"background_voice_detection":false}}
    /// </summary>
    public sealed partial class SpeechEngineResponse
    {
        /// <summary>
        /// The speech engine resource ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speech_engine_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SpeechEngineId { get; set; }

        /// <summary>
        /// Human-readable name for the speech engine
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// WebSocket connection settings for the upstream transcript server
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speech_engine")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeechEngineConfig SpeechEngine { get; set; }

        /// <summary>
        /// Automatic speech recognition configuration<br/>
        /// Example: {"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"}
        /// </summary>
        /// <example>{"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ASRConversationalConfig Asr { get; set; }

        /// <summary>
        /// Text-to-speech output configuration<br/>
        /// Example: {"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
        /// </summary>
        /// <example>{"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.TTSConversationalConfigOutput Tts { get; set; }

        /// <summary>
        /// Turn detection configuration<br/>
        /// Example: {"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_timeout":7.0}
        /// </summary>
        /// <example>{"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_timeout":7.0}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.BaseTurnConfig Turn { get; set; }

        /// <summary>
        /// Configuration for voice activity detection<br/>
        /// Example: {"background_voice_detection":false}
        /// </summary>
        /// <example>{"background_voice_detection":false}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("vad")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.VADConfig Vad { get; set; }

        /// <summary>
        /// Conversation-level settings including client events and duration limits<br/>
        /// Example: {"client_events":["audio","interruption"],"max_duration_seconds":600}
        /// </summary>
        /// <example>{"client_events":["audio","interruption"],"max_duration_seconds":600}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ConversationConfigOutput Conversation { get; set; }

        /// <summary>
        /// Privacy settings controlling recording, retention, and PII handling<br/>
        /// Example: {"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}
        /// </summary>
        /// <example>{"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("privacy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PrivacyConfigOutput Privacy { get; set; }

        /// <summary>
        /// Concurrency and daily conversation limits for this speech engine<br/>
        /// Example: {"agent_concurrency_limit":-1,"bursting_enabled":true,"daily_limit":100000}
        /// </summary>
        /// <example>{"agent_concurrency_limit":-1,"bursting_enabled":true,"daily_limit":100000}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_limits")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AgentCallLimits CallLimits { get; set; }

        /// <summary>
        /// Who may start a conversation with this speech engine
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeechEngineAuthConfig Auth { get; set; }

        /// <summary>
        /// Public ML-DSA-44 verification keys (RFC 9964 AKP JWKs) for authenticating inbound Speech Engine WebSocket connections from ElevenLabs via the `X-ElevenLabs-Speech-Engine-Signature` ML-DSA-44 JWT header.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upstream_auth")]
        public global::ElevenLabs.SpeechEngineUpstreamAuthConfig? UpstreamAuth { get; set; }

        /// <summary>
        /// ISO language code used by the speech engine (e.g. 'en')
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Language { get; set; }

        /// <summary>
        /// Time in seconds to wait for the upstream speech engine endpoint to respond before the attempt is abandoned and retried. Must be between 2 and 15 seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cascade_timeout_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CascadeTimeoutSeconds { get; set; }

        /// <summary>
        /// Arbitrary tags for categorization and filtering
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Tags { get; set; }

        /// <summary>
        /// Override settings the client may set during conversation initiation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SpeechEngineConversationInitiationClientDataConfig Overrides { get; set; }

        /// <summary>
        /// Creation and update timestamps with source information
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AgentMetadataDBModel Metadata { get; set; }

        /// <summary>
        /// The access information of the speech engine for the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_info")]
        public global::ElevenLabs.ResourceAccessInfo? AccessInfo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechEngineResponse" /> class.
        /// </summary>
        /// <param name="speechEngineId">
        /// The speech engine resource ID
        /// </param>
        /// <param name="name">
        /// Human-readable name for the speech engine
        /// </param>
        /// <param name="speechEngine">
        /// WebSocket connection settings for the upstream transcript server
        /// </param>
        /// <param name="asr">
        /// Automatic speech recognition configuration<br/>
        /// Example: {"keywords":["hello","world"],"provider":"scribe_v3_live","quality":"high","user_input_audio_format":"pcm_16000"}
        /// </param>
        /// <param name="tts">
        /// Text-to-speech output configuration<br/>
        /// Example: {"agent_output_audio_format":"pcm_16000","model_id":"eleven_turbo_v2","optimize_streaming_latency":3,"pronunciation_dictionary_locators":[],"similarity_boost":0.8,"speed":1.0,"stability":0.5,"voice_id":"cjVigY5qzO86Huf0OWal"}
        /// </param>
        /// <param name="turn">
        /// Turn detection configuration<br/>
        /// Example: {"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_timeout":7.0}
        /// </param>
        /// <param name="vad">
        /// Configuration for voice activity detection<br/>
        /// Example: {"background_voice_detection":false}
        /// </param>
        /// <param name="conversation">
        /// Conversation-level settings including client events and duration limits<br/>
        /// Example: {"client_events":["audio","interruption"],"max_duration_seconds":600}
        /// </param>
        /// <param name="privacy">
        /// Privacy settings controlling recording, retention, and PII handling<br/>
        /// Example: {"apply_to_existing_conversations":false,"delete_audio":false,"delete_transcript_and_pii":false,"record_voice":true,"retention_days":-1,"zero_retention_mode":false}
        /// </param>
        /// <param name="callLimits">
        /// Concurrency and daily conversation limits for this speech engine<br/>
        /// Example: {"agent_concurrency_limit":-1,"bursting_enabled":true,"daily_limit":100000}
        /// </param>
        /// <param name="auth">
        /// Who may start a conversation with this speech engine
        /// </param>
        /// <param name="language">
        /// ISO language code used by the speech engine (e.g. 'en')
        /// </param>
        /// <param name="cascadeTimeoutSeconds">
        /// Time in seconds to wait for the upstream speech engine endpoint to respond before the attempt is abandoned and retried. Must be between 2 and 15 seconds.
        /// </param>
        /// <param name="tags">
        /// Arbitrary tags for categorization and filtering
        /// </param>
        /// <param name="overrides">
        /// Override settings the client may set during conversation initiation
        /// </param>
        /// <param name="metadata">
        /// Creation and update timestamps with source information
        /// </param>
        /// <param name="upstreamAuth">
        /// Public ML-DSA-44 verification keys (RFC 9964 AKP JWKs) for authenticating inbound Speech Engine WebSocket connections from ElevenLabs via the `X-ElevenLabs-Speech-Engine-Signature` ML-DSA-44 JWT header.
        /// </param>
        /// <param name="accessInfo">
        /// The access information of the speech engine for the user
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechEngineResponse(
            string speechEngineId,
            string name,
            global::ElevenLabs.SpeechEngineConfig speechEngine,
            global::ElevenLabs.ASRConversationalConfig asr,
            global::ElevenLabs.TTSConversationalConfigOutput tts,
            global::ElevenLabs.BaseTurnConfig turn,
            global::ElevenLabs.VADConfig vad,
            global::ElevenLabs.ConversationConfigOutput conversation,
            global::ElevenLabs.PrivacyConfigOutput privacy,
            global::ElevenLabs.AgentCallLimits callLimits,
            global::ElevenLabs.SpeechEngineAuthConfig auth,
            string language,
            double cascadeTimeoutSeconds,
            global::System.Collections.Generic.IList<string> tags,
            global::ElevenLabs.SpeechEngineConversationInitiationClientDataConfig overrides,
            global::ElevenLabs.AgentMetadataDBModel metadata,
            global::ElevenLabs.SpeechEngineUpstreamAuthConfig? upstreamAuth,
            global::ElevenLabs.ResourceAccessInfo? accessInfo)
        {
            this.SpeechEngineId = speechEngineId ?? throw new global::System.ArgumentNullException(nameof(speechEngineId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.SpeechEngine = speechEngine ?? throw new global::System.ArgumentNullException(nameof(speechEngine));
            this.Asr = asr ?? throw new global::System.ArgumentNullException(nameof(asr));
            this.Tts = tts ?? throw new global::System.ArgumentNullException(nameof(tts));
            this.Turn = turn ?? throw new global::System.ArgumentNullException(nameof(turn));
            this.Vad = vad ?? throw new global::System.ArgumentNullException(nameof(vad));
            this.Conversation = conversation ?? throw new global::System.ArgumentNullException(nameof(conversation));
            this.Privacy = privacy ?? throw new global::System.ArgumentNullException(nameof(privacy));
            this.CallLimits = callLimits ?? throw new global::System.ArgumentNullException(nameof(callLimits));
            this.Auth = auth ?? throw new global::System.ArgumentNullException(nameof(auth));
            this.UpstreamAuth = upstreamAuth;
            this.Language = language ?? throw new global::System.ArgumentNullException(nameof(language));
            this.CascadeTimeoutSeconds = cascadeTimeoutSeconds;
            this.Tags = tags ?? throw new global::System.ArgumentNullException(nameof(tags));
            this.Overrides = overrides ?? throw new global::System.ArgumentNullException(nameof(overrides));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.AccessInfo = accessInfo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechEngineResponse" /> class.
        /// </summary>
        public SpeechEngineResponse()
        {
        }

    }
}