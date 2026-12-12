
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum LLMChargeType
    {
        /// <summary>
        ///
        /// </summary>
        LlmInputCacheReadTokens,
        /// <summary>
        ///
        /// </summary>
        LlmInputCacheWriteTokens,
        /// <summary>
        ///
        /// </summary>
        LlmInputTokens,
        /// <summary>
        ///
        /// </summary>
        LlmOutputTokens,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LLMChargeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LLMChargeType value)
        {
            return value switch
            {
                LLMChargeType.LlmInputCacheReadTokens => "llm_input_cache_read_tokens",
                LLMChargeType.LlmInputCacheWriteTokens => "llm_input_cache_write_tokens",
                LLMChargeType.LlmInputTokens => "llm_input_tokens",
                LLMChargeType.LlmOutputTokens => "llm_output_tokens",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LLMChargeType? ToEnum(string value)
        {
            return value switch
            {
                "llm_input_cache_read_tokens" => LLMChargeType.LlmInputCacheReadTokens,
                "llm_input_cache_write_tokens" => LLMChargeType.LlmInputCacheWriteTokens,
                "llm_input_tokens" => LLMChargeType.LlmInputTokens,
                "llm_output_tokens" => LLMChargeType.LlmOutputTokens,
                _ => null,
            };
        }
    }
}