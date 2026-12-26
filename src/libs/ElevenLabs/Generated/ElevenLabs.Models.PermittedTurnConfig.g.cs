
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"interruption_ignore_term_languages":[],"interruption_ignore_terms":[],"merge_with_default_ignore_terms":false,"mode":"turn","retranscribe_on_turn_timeout":false,"silence_end_call_timeout":-1.0,"soft_timeout_config":{"message":"Hhmmmm...yeah.","timeout_seconds":-1.0},"speculative_turn":false,"spelling_patience":"auto","transcribe_on_disabled_interruptions":false,"turn_eagerness":"normal","turn_model":"turn_v3","turn_timeout":7.0}
    /// </summary>
    public sealed partial class PermittedTurnConfig
    {
        /// <summary>
        /// Maximum wait time for the user's reply before re-engaging the user<br/>
        /// Default Value: 7F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn_timeout")]
        public double? TurnTimeout { get; set; }

        /// <summary>
        /// How long the agent will wait for the user to start the conversation if the first message is empty. If not set, uses the regular turn_timeout.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_wait_time")]
        public double? InitialWaitTime { get; set; }

        /// <summary>
        /// Maximum wait time since the user last spoke before terminating the call<br/>
        /// Default Value: -1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("silence_end_call_timeout")]
        public double? SilenceEndCallTimeout { get; set; }

        /// <summary>
        /// The mode of turn detection<br/>
        /// Default Value: turn
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TurnModeJsonConverter))]
        public global::ElevenLabs.TurnMode? Mode { get; set; }

        /// <summary>
        /// Controls how eager the agent is to respond. Low = less eager (waits longer), Standard = default eagerness, High = more eager (responds sooner)<br/>
        /// Default Value: normal
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn_eagerness")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TurnEagernessJsonConverter))]
        public global::ElevenLabs.TurnEagerness? TurnEagerness { get; set; }

        /// <summary>
        /// Controls if the agent should be more patient when user is spelling numbers and named entities. Auto = model based, Off = never wait extra<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spelling_patience")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.SpellingPatienceJsonConverter))]
        public global::ElevenLabs.SpellingPatience? SpellingPatience { get; set; }

        /// <summary>
        /// When enabled, starts generating LLM responses during silence before full turn confidence is reached, reducing perceived latency. May increase LLM costs.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speculative_turn")]
        public bool? SpeculativeTurn { get; set; }

        /// <summary>
        /// When enabled, if VAD detects no speech, attempts to re-transcribe accumulated audio at turn timeout. Disables silence discount billing while enabled for the active agent or workflow node.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retranscribe_on_turn_timeout")]
        public bool? RetranscribeOnTurnTimeout { get; set; }

        /// <summary>
        /// Version of the turn detection model to use.<br/>
        /// Default Value: turn_v3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn_model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.TurnModelJsonConverter))]
        public global::ElevenLabs.TurnModel? TurnModel { get; set; }

        /// <summary>
        /// Words or phrases a listener can say while the agent keeps speaking. A short utterance matches when it consists entirely of listed terms, including repetitions or combinations. Matching is case-insensitive. For example, listing "okay" and "got it" matches "Okay, got it."
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruption_ignore_terms")]
        public global::System.Collections.Generic.IList<string>? InterruptionIgnoreTerms { get; set; }

        /// <summary>
        /// Language codes for which preset ignore-term categories have been activated. Stored explicitly so display is not inferred from term overlap.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruption_ignore_term_languages")]
        public global::System.Collections.Generic.IList<string>? InterruptionIgnoreTermLanguages { get; set; }

        /// <summary>
        /// When enabled, the curated default terms for interruption_ignore_term_languages are used in addition to interruption_ignore_terms.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("merge_with_default_ignore_terms")]
        public bool? MergeWithDefaultIgnoreTerms { get; set; }

        /// <summary>
        /// When interruptions are disabled, still transcribe what the user says so it can carry into the next turn. When off, user speech during a non-interruptible turn is ignored and won't trigger a turn.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcribe_on_disabled_interruptions")]
        public bool? TranscribeOnDisabledInterruptions { get; set; }

        /// <summary>
        /// Configuration for soft timeout functionality. Provides immediate feedback during longer LLM responses.<br/>
        /// Example: {"message":"Hhmmmm...yeah.","timeout_seconds":2.0,"use_llm_generated_message":false}
        /// </summary>
        /// <example>{"message":"Hhmmmm...yeah.","timeout_seconds":2.0,"use_llm_generated_message":false}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("soft_timeout_config")]
        public global::ElevenLabs.PermittedSoftTimeoutConfig? SoftTimeoutConfig { get; set; }

        /// <summary>
        /// When enabled, the agent politely suggests the user move somewhere quieter when it hears other voices in the background. This improves transcription and turn-taking accuracy.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noisy_environment_detection")]
        public bool? NoisyEnvironmentDetection { get; set; }

        /// <summary>
        /// What the agent says when it detects a noisy environment.<br/>
        /// Default Value: Sorry, I am hearing other people around you. Could you move to a quiet place?
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noisy_environment_message")]
        public string? NoisyEnvironmentMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTurnConfig" /> class.
        /// </summary>
        /// <param name="turnTimeout">
        /// Maximum wait time for the user's reply before re-engaging the user<br/>
        /// Default Value: 7F
        /// </param>
        /// <param name="initialWaitTime">
        /// How long the agent will wait for the user to start the conversation if the first message is empty. If not set, uses the regular turn_timeout.
        /// </param>
        /// <param name="silenceEndCallTimeout">
        /// Maximum wait time since the user last spoke before terminating the call<br/>
        /// Default Value: -1
        /// </param>
        /// <param name="mode">
        /// The mode of turn detection<br/>
        /// Default Value: turn
        /// </param>
        /// <param name="turnEagerness">
        /// Controls how eager the agent is to respond. Low = less eager (waits longer), Standard = default eagerness, High = more eager (responds sooner)<br/>
        /// Default Value: normal
        /// </param>
        /// <param name="spellingPatience">
        /// Controls if the agent should be more patient when user is spelling numbers and named entities. Auto = model based, Off = never wait extra<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="speculativeTurn">
        /// When enabled, starts generating LLM responses during silence before full turn confidence is reached, reducing perceived latency. May increase LLM costs.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="retranscribeOnTurnTimeout">
        /// When enabled, if VAD detects no speech, attempts to re-transcribe accumulated audio at turn timeout. Disables silence discount billing while enabled for the active agent or workflow node.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="turnModel">
        /// Version of the turn detection model to use.<br/>
        /// Default Value: turn_v3
        /// </param>
        /// <param name="interruptionIgnoreTerms">
        /// Words or phrases a listener can say while the agent keeps speaking. A short utterance matches when it consists entirely of listed terms, including repetitions or combinations. Matching is case-insensitive. For example, listing "okay" and "got it" matches "Okay, got it."
        /// </param>
        /// <param name="interruptionIgnoreTermLanguages">
        /// Language codes for which preset ignore-term categories have been activated. Stored explicitly so display is not inferred from term overlap.
        /// </param>
        /// <param name="mergeWithDefaultIgnoreTerms">
        /// When enabled, the curated default terms for interruption_ignore_term_languages are used in addition to interruption_ignore_terms.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="transcribeOnDisabledInterruptions">
        /// When interruptions are disabled, still transcribe what the user says so it can carry into the next turn. When off, user speech during a non-interruptible turn is ignored and won't trigger a turn.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="softTimeoutConfig">
        /// Configuration for soft timeout functionality. Provides immediate feedback during longer LLM responses.<br/>
        /// Example: {"message":"Hhmmmm...yeah.","timeout_seconds":2.0,"use_llm_generated_message":false}
        /// </param>
        /// <param name="noisyEnvironmentDetection">
        /// When enabled, the agent politely suggests the user move somewhere quieter when it hears other voices in the background. This improves transcription and turn-taking accuracy.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="noisyEnvironmentMessage">
        /// What the agent says when it detects a noisy environment.<br/>
        /// Default Value: Sorry, I am hearing other people around you. Could you move to a quiet place?
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedTurnConfig(
            double? turnTimeout,
            double? initialWaitTime,
            double? silenceEndCallTimeout,
            global::ElevenLabs.TurnMode? mode,
            global::ElevenLabs.TurnEagerness? turnEagerness,
            global::ElevenLabs.SpellingPatience? spellingPatience,
            bool? speculativeTurn,
            bool? retranscribeOnTurnTimeout,
            global::ElevenLabs.TurnModel? turnModel,
            global::System.Collections.Generic.IList<string>? interruptionIgnoreTerms,
            global::System.Collections.Generic.IList<string>? interruptionIgnoreTermLanguages,
            bool? mergeWithDefaultIgnoreTerms,
            bool? transcribeOnDisabledInterruptions,
            global::ElevenLabs.PermittedSoftTimeoutConfig? softTimeoutConfig,
            bool? noisyEnvironmentDetection,
            string? noisyEnvironmentMessage)
        {
            this.TurnTimeout = turnTimeout;
            this.InitialWaitTime = initialWaitTime;
            this.SilenceEndCallTimeout = silenceEndCallTimeout;
            this.Mode = mode;
            this.TurnEagerness = turnEagerness;
            this.SpellingPatience = spellingPatience;
            this.SpeculativeTurn = speculativeTurn;
            this.RetranscribeOnTurnTimeout = retranscribeOnTurnTimeout;
            this.TurnModel = turnModel;
            this.InterruptionIgnoreTerms = interruptionIgnoreTerms;
            this.InterruptionIgnoreTermLanguages = interruptionIgnoreTermLanguages;
            this.MergeWithDefaultIgnoreTerms = mergeWithDefaultIgnoreTerms;
            this.TranscribeOnDisabledInterruptions = transcribeOnDisabledInterruptions;
            this.SoftTimeoutConfig = softTimeoutConfig;
            this.NoisyEnvironmentDetection = noisyEnvironmentDetection;
            this.NoisyEnvironmentMessage = noisyEnvironmentMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedTurnConfig" /> class.
        /// </summary>
        public PermittedTurnConfig()
        {
        }

    }
}