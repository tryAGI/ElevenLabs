
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// System tools a conversational agent can be given.<br/>
    /// Deliberately not named ConversationalBuiltInTools: BuiltInToolsInput and<br/>
    /// BuiltInToolsOutput are part of the public API spec and the generated SDKs.
    /// </summary>
    public sealed partial class BuiltInToolsOutput
    {
        /// <summary>
        /// The transfer to agent tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_to_agent")]
        public global::ElevenLabs.SystemToolConfigOutput? TransferToAgent { get; set; }

        /// <summary>
        /// The update state tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("update_state")]
        public global::ElevenLabs.SystemToolConfigOutput? UpdateState { get; set; }

        /// <summary>
        /// The end call tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_call")]
        public global::ElevenLabs.SystemToolConfigOutput? EndCall { get; set; }

        /// <summary>
        /// The language detection tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_detection")]
        public global::ElevenLabs.SystemToolConfigOutput? LanguageDetection { get; set; }

        /// <summary>
        /// The transfer to number tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_to_number")]
        public global::ElevenLabs.SystemToolConfigOutput? TransferToNumber { get; set; }

        /// <summary>
        /// The skip turn tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_turn")]
        public global::ElevenLabs.SystemToolConfigOutput? SkipTurn { get; set; }

        /// <summary>
        /// The play DTMF tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("play_keypad_touch_tone")]
        public global::ElevenLabs.SystemToolConfigOutput? PlayKeypadTouchTone { get; set; }

        /// <summary>
        /// The voicemail detection tool ends the call when voicemail is detected. It can leave a spoken message before hanging up, run a saved tool after the call ends, or do both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_detection")]
        public global::ElevenLabs.SystemToolConfigOutput? VoicemailDetection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BuiltInToolsOutput" /> class.
        /// </summary>
        /// <param name="transferToAgent">
        /// The transfer to agent tool
        /// </param>
        /// <param name="updateState">
        /// The update state tool
        /// </param>
        /// <param name="endCall">
        /// The end call tool
        /// </param>
        /// <param name="languageDetection">
        /// The language detection tool
        /// </param>
        /// <param name="transferToNumber">
        /// The transfer to number tool
        /// </param>
        /// <param name="skipTurn">
        /// The skip turn tool
        /// </param>
        /// <param name="playKeypadTouchTone">
        /// The play DTMF tool
        /// </param>
        /// <param name="voicemailDetection">
        /// The voicemail detection tool ends the call when voicemail is detected. It can leave a spoken message before hanging up, run a saved tool after the call ends, or do both.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BuiltInToolsOutput(
            global::ElevenLabs.SystemToolConfigOutput? transferToAgent,
            global::ElevenLabs.SystemToolConfigOutput? updateState,
            global::ElevenLabs.SystemToolConfigOutput? endCall,
            global::ElevenLabs.SystemToolConfigOutput? languageDetection,
            global::ElevenLabs.SystemToolConfigOutput? transferToNumber,
            global::ElevenLabs.SystemToolConfigOutput? skipTurn,
            global::ElevenLabs.SystemToolConfigOutput? playKeypadTouchTone,
            global::ElevenLabs.SystemToolConfigOutput? voicemailDetection)
        {
            this.TransferToAgent = transferToAgent;
            this.UpdateState = updateState;
            this.EndCall = endCall;
            this.LanguageDetection = languageDetection;
            this.TransferToNumber = transferToNumber;
            this.SkipTurn = skipTurn;
            this.PlayKeypadTouchTone = playKeypadTouchTone;
            this.VoicemailDetection = voicemailDetection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuiltInToolsOutput" /> class.
        /// </summary>
        public BuiltInToolsOutput()
        {
        }

    }
}