
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"client_events":["audio","interruption"],"max_duration_seconds":600}
    /// </summary>
    public sealed partial class ConversationConfigOutput
    {
        /// <summary>
        /// If enabled audio will not be processed and only text will be used, use to avoid audio pricing.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_only")]
        public bool? TextOnly { get; set; }

        /// <summary>
        /// The maximum duration of a conversation in seconds<br/>
        /// Default Value: 600
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_seconds")]
        public int? MaxDurationSeconds { get; set; }

        /// <summary>
        /// How many seconds before the maximum duration the agent tells the user the conversation is about to end. Must be less than max_duration_seconds. Null disables the warning.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_warning_seconds")]
        public int? MaxDurationWarningSeconds { get; set; }

        /// <summary>
        /// The events that will be sent to the client
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_events")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ClientEvent>? ClientEvents { get; set; }

        /// <summary>
        /// Configuration for file input (image/PDF uploads) during conversations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_input")]
        public global::ElevenLabs.FileInputConfig? FileInput { get; set; }

        /// <summary>
        /// Enable real-time monitoring of conversations via WebSocket<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monitoring_enabled")]
        public bool? MonitoringEnabled { get; set; }

        /// <summary>
        /// The events that will be sent to monitoring connections.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monitoring_events")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ClientEvent>? MonitoringEvents { get; set; }

        /// <summary>
        /// Configure DTMF (keypad) input collection during phone calls
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dtmf_input_settings")]
        public global::ElevenLabs.DTMFInputConfig? DtmfInputSettings { get; set; }

        /// <summary>
        /// Configuration for background sound during conversations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_sound")]
        public global::ElevenLabs.BackgroundSoundConfig? BackgroundSound { get; set; }

        /// <summary>
        /// When enabled and knowledge base content is present, the LLM is instructed to report which sources it used.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_attribution")]
        public bool? SourceAttribution { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationConfigOutput" /> class.
        /// </summary>
        /// <param name="textOnly">
        /// If enabled audio will not be processed and only text will be used, use to avoid audio pricing.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="maxDurationSeconds">
        /// The maximum duration of a conversation in seconds<br/>
        /// Default Value: 600
        /// </param>
        /// <param name="maxDurationWarningSeconds">
        /// How many seconds before the maximum duration the agent tells the user the conversation is about to end. Must be less than max_duration_seconds. Null disables the warning.
        /// </param>
        /// <param name="clientEvents">
        /// The events that will be sent to the client
        /// </param>
        /// <param name="fileInput">
        /// Configuration for file input (image/PDF uploads) during conversations.
        /// </param>
        /// <param name="monitoringEnabled">
        /// Enable real-time monitoring of conversations via WebSocket<br/>
        /// Default Value: false
        /// </param>
        /// <param name="monitoringEvents">
        /// The events that will be sent to monitoring connections.
        /// </param>
        /// <param name="dtmfInputSettings">
        /// Configure DTMF (keypad) input collection during phone calls
        /// </param>
        /// <param name="backgroundSound">
        /// Configuration for background sound during conversations.
        /// </param>
        /// <param name="sourceAttribution">
        /// When enabled and knowledge base content is present, the LLM is instructed to report which sources it used.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConversationConfigOutput(
            bool? textOnly,
            int? maxDurationSeconds,
            int? maxDurationWarningSeconds,
            global::System.Collections.Generic.IList<global::ElevenLabs.ClientEvent>? clientEvents,
            global::ElevenLabs.FileInputConfig? fileInput,
            bool? monitoringEnabled,
            global::System.Collections.Generic.IList<global::ElevenLabs.ClientEvent>? monitoringEvents,
            global::ElevenLabs.DTMFInputConfig? dtmfInputSettings,
            global::ElevenLabs.BackgroundSoundConfig? backgroundSound,
            bool? sourceAttribution)
        {
            this.TextOnly = textOnly;
            this.MaxDurationSeconds = maxDurationSeconds;
            this.MaxDurationWarningSeconds = maxDurationWarningSeconds;
            this.ClientEvents = clientEvents;
            this.FileInput = fileInput;
            this.MonitoringEnabled = monitoringEnabled;
            this.MonitoringEvents = monitoringEvents;
            this.DtmfInputSettings = dtmfInputSettings;
            this.BackgroundSound = backgroundSound;
            this.SourceAttribution = sourceAttribution;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationConfigOutput" /> class.
        /// </summary>
        public ConversationConfigOutput()
        {
        }

    }
}