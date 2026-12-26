
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedSystemToolConfigParamsDiscriminatorSystemToolType
    {
        /// <summary>
        ///
        /// </summary>
        EndCall,
        /// <summary>
        ///
        /// </summary>
        EndProcedure,
        /// <summary>
        ///
        /// </summary>
        KnowledgeBase,
        /// <summary>
        ///
        /// </summary>
        KnowledgeBaseRag,
        /// <summary>
        ///
        /// </summary>
        LanguageDetection,
        /// <summary>
        ///
        /// </summary>
        PlayKeypadTouchTone,
        /// <summary>
        ///
        /// </summary>
        SkipTurn,
        /// <summary>
        ///
        /// </summary>
        StartProcedure,
        /// <summary>
        ///
        /// </summary>
        TransferToAgent,
        /// <summary>
        ///
        /// </summary>
        TransferToNumber,
        /// <summary>
        ///
        /// </summary>
        UpdateState,
        /// <summary>
        ///
        /// </summary>
        VoicemailDetection,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedSystemToolConfigParamsDiscriminatorSystemToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedSystemToolConfigParamsDiscriminatorSystemToolType value)
        {
            return value switch
            {
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.EndCall => "end_call",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.EndProcedure => "end_procedure",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.KnowledgeBase => "knowledge_base",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.KnowledgeBaseRag => "knowledge_base_rag",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.LanguageDetection => "language_detection",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.PlayKeypadTouchTone => "play_keypad_touch_tone",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.SkipTurn => "skip_turn",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.StartProcedure => "start_procedure",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.TransferToAgent => "transfer_to_agent",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.TransferToNumber => "transfer_to_number",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.UpdateState => "update_state",
                PermittedSystemToolConfigParamsDiscriminatorSystemToolType.VoicemailDetection => "voicemail_detection",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedSystemToolConfigParamsDiscriminatorSystemToolType? ToEnum(string value)
        {
            return value switch
            {
                "end_call" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.EndCall,
                "end_procedure" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.EndProcedure,
                "knowledge_base" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.KnowledgeBase,
                "knowledge_base_rag" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.KnowledgeBaseRag,
                "language_detection" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.LanguageDetection,
                "play_keypad_touch_tone" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.PlayKeypadTouchTone,
                "skip_turn" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.SkipTurn,
                "start_procedure" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.StartProcedure,
                "transfer_to_agent" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.TransferToAgent,
                "transfer_to_number" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.TransferToNumber,
                "update_state" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.UpdateState,
                "voicemail_detection" => PermittedSystemToolConfigParamsDiscriminatorSystemToolType.VoicemailDetection,
                _ => null,
            };
        }
    }
}