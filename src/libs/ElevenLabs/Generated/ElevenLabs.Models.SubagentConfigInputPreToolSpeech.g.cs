
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Whether the agent says a short line before it runs a sub-agent. 'force' always asks it to, 'off' never does.<br/>
    /// Default Value: off
    /// </summary>
    public enum SubagentConfigInputPreToolSpeech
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
    public static class SubagentConfigInputPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SubagentConfigInputPreToolSpeech value)
        {
            return value switch
            {
                SubagentConfigInputPreToolSpeech.Force => "force",
                SubagentConfigInputPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SubagentConfigInputPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "force" => SubagentConfigInputPreToolSpeech.Force,
                "off" => SubagentConfigInputPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}