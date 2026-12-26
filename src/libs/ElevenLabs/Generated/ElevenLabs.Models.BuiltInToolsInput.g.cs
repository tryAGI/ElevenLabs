
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// System tools a conversational agent can be given.<br/>
    /// Deliberately not named ConversationalBuiltInTools: BuiltInToolsInput and<br/>
    /// BuiltInToolsOutput are part of the public API spec and the generated SDKs.
    /// </summary>
    public sealed partial class BuiltInToolsInput
    {
        /// <summary>
        /// The transfer to agent tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_to_agent")]
        public global::ElevenLabs.SystemToolConfigInput? TransferToAgent { get; set; }

        /// <summary>
        /// The update state tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("update_state")]
        public global::ElevenLabs.SystemToolConfigInput? UpdateState { get; set; }

        /// <summary>
        /// The end call tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_call")]
        public global::ElevenLabs.SystemToolConfigInput? EndCall { get; set; }

        /// <summary>
        /// The language detection tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_detection")]
        public global::ElevenLabs.SystemToolConfigInput? LanguageDetection { get; set; }

        /// <summary>
        /// The transfer to number tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_to_number")]
        public global::ElevenLabs.SystemToolConfigInput? TransferToNumber { get; set; }

        /// <summary>
        /// The skip turn tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_turn")]
        public global::ElevenLabs.SystemToolConfigInput? SkipTurn { get; set; }

        /// <summary>
        /// The play DTMF tool
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("play_keypad_touch_tone")]
        public global::ElevenLabs.SystemToolConfigInput? PlayKeypadTouchTone { get; set; }

        /// <summary>
        /// The voicemail detection tool ends the call when voicemail is detected. It can leave a spoken message before hanging up, run a saved tool after the call ends, or do both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_detection")]
        public global::ElevenLabs.SystemToolConfigInput? VoicemailDetection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BuiltInToolsInput" /> class.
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
        public BuiltInToolsInput(
            global::ElevenLabs.SystemToolConfigInput? transferToAgent,
            global::ElevenLabs.SystemToolConfigInput? updateState,
            global::ElevenLabs.SystemToolConfigInput? endCall,
            global::ElevenLabs.SystemToolConfigInput? languageDetection,
            global::ElevenLabs.SystemToolConfigInput? transferToNumber,
            global::ElevenLabs.SystemToolConfigInput? skipTurn,
            global::ElevenLabs.SystemToolConfigInput? playKeypadTouchTone,
            global::ElevenLabs.SystemToolConfigInput? voicemailDetection)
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
        /// Initializes a new instance of the <see cref="BuiltInToolsInput" /> class.
        /// </summary>
        public BuiltInToolsInput()
        {
        }

    }
}