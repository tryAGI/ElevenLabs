
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Whether the agent says a short line before it runs a sub-agent. 'force' always asks it to, 'off' never does.<br/>
    /// Default Value: off
    /// </summary>
    public enum SubagentConfigOutputPreToolSpeech
    {
        /// <summary>
        ///
        /// </summary>
        Force,
        /// <summary>
        ///
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SubagentConfigOutputPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SubagentConfigOutputPreToolSpeech value)
        {
            return value switch
            {
                SubagentConfigOutputPreToolSpeech.Force => "force",
                SubagentConfigOutputPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SubagentConfigOutputPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "force" => SubagentConfigOutputPreToolSpeech.Force,
                "off" => SubagentConfigOutputPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}