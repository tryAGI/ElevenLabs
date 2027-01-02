
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Model to use for the remix. Possible values: eleven_ttv_v3, eleven_ttv_v4.<br/>
    /// Default Value: eleven_ttv_v3
    /// </summary>
    public enum VoiceRemixRequestModelModelId
    {
        /// <summary>
        /// eleven_ttv_v3, eleven_ttv_v4.
        /// </summary>
        ElevenTtvV3,
        /// <summary>
        /// eleven_ttv_v3, eleven_ttv_v4.
        /// </summary>
        ElevenTtvV4,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VoiceRemixRequestModelModelIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VoiceRemixRequestModelModelId value)
        {
            return value switch
            {
                VoiceRemixRequestModelModelId.ElevenTtvV3 => "eleven_ttv_v3",
                VoiceRemixRequestModelModelId.ElevenTtvV4 => "eleven_ttv_v4",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VoiceRemixRequestModelModelId? ToEnum(string value)
        {
            return value switch
            {
                "eleven_ttv_v3" => VoiceRemixRequestModelModelId.ElevenTtvV3,
                "eleven_ttv_v4" => VoiceRemixRequestModelModelId.ElevenTtvV4,
                _ => null,
            };
        }
    }
}