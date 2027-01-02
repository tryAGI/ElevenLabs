
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// `voice_library_id_set` when the update set the speaker's `voice_library_id`, `voice_cloning_disabled` when it disabled voice cloning for the language.
    /// </summary>
    public enum SpeakerVoiceChangeReason
    {
        /// <summary>
        ///
        /// </summary>
        VoiceCloningDisabled,
        /// <summary>
        ///
        /// </summary>
        VoiceLibraryIdSet,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpeakerVoiceChangeReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpeakerVoiceChangeReason value)
        {
            return value switch
            {
                SpeakerVoiceChangeReason.VoiceCloningDisabled => "voice_cloning_disabled",
                SpeakerVoiceChangeReason.VoiceLibraryIdSet => "voice_library_id_set",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpeakerVoiceChangeReason? ToEnum(string value)
        {
            return value switch
            {
                "voice_cloning_disabled" => SpeakerVoiceChangeReason.VoiceCloningDisabled,
                "voice_library_id_set" => SpeakerVoiceChangeReason.VoiceLibraryIdSet,
                _ => null,
            };
        }
    }
}