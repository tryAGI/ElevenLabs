
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum UsageChannel
    {
        /// <summary>
        ///
        /// </summary>
        ChatMessage,
        /// <summary>
        ///
        /// </summary>
        HumanFirst,
        /// <summary>
        ///
        /// </summary>
        Phone,
        /// <summary>
        ///
        /// </summary>
        WebVoice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageChannel value)
        {
            return value switch
            {
                UsageChannel.ChatMessage => "chat_message",
                UsageChannel.HumanFirst => "human_first",
                UsageChannel.Phone => "phone",
                UsageChannel.WebVoice => "web_voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageChannel? ToEnum(string value)
        {
            return value switch
            {
                "chat_message" => UsageChannel.ChatMessage,
                "human_first" => UsageChannel.HumanFirst,
                "phone" => UsageChannel.Phone,
                "web_voice" => UsageChannel.WebVoice,
                _ => null,
            };
        }
    }
}