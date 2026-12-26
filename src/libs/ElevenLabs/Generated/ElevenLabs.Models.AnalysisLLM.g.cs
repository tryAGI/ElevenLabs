
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// A model for post-call analysis. A model marked as deprecated is being retired: it can no longer be selected, and stays only where it is already in use.<br/>
    /// Default Value: gemini-2.5-flash
    /// </summary>
    public enum AnalysisLLM
    {
        /// <summary>
        ///
        /// </summary>
        ClaudeHaiku55,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        ClaudeSonnet45,
        /// <summary>
        ///
        /// </summary>
        ClaudeSonnet46,
        /// <summary>
        ///
        /// </summary>
        ClaudeSonnet55,
        /// <summary>
        ///
        /// </summary>
        DeepseekV41Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini25Flash,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gemini25FlashLite,
        /// <summary>
        ///
        /// </summary>
        Gemini3FlashPreview,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gemini3ProPreview,
        /// <summary>
        ///
        /// </summary>
        Gemini31FlashLite,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gemini31FlashLitePreview,
        /// <summary>
        ///
        /// </summary>
        Gemini31ProPreview,
        /// <summary>
        ///
        /// </summary>
        Gemini35Flash,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gemini36Flash,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gemini37Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini38Flash,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gpt5,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gpt5Mini,
        /// <summary>
        /// Deprecated: Being retired. It can no longer be selected, and stays only where already in use.
        /// </summary>
        Gpt5Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt51,
        /// <summary>
        ///
        /// </summary>
        Gpt52,
        /// <summary>
        ///
        /// </summary>
        Gpt54Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt54Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt56Luna,
        /// <summary>
        ///
        /// </summary>
        Gpt56Terra,
        /// <summary>
        ///
        /// </summary>
        Gpt6Luna,
        /// <summary>
        ///
        /// </summary>
        Gpt61Terra,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnalysisLLMExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnalysisLLM value)
        {
            return value switch
            {
                AnalysisLLM.ClaudeHaiku55 => "claude-haiku-5-5",
                AnalysisLLM.ClaudeSonnet45 => "claude-sonnet-4-5",
                AnalysisLLM.ClaudeSonnet46 => "claude-sonnet-4-6",
                AnalysisLLM.ClaudeSonnet55 => "claude-sonnet-5-5",
                AnalysisLLM.DeepseekV41Flash => "deepseek-v41-flash",
                AnalysisLLM.Gemini25Flash => "gemini-2.5-flash",
                AnalysisLLM.Gemini25FlashLite => "gemini-2.5-flash-lite",
                AnalysisLLM.Gemini3FlashPreview => "gemini-3-flash-preview",
                AnalysisLLM.Gemini3ProPreview => "gemini-3-pro-preview",
                AnalysisLLM.Gemini31FlashLite => "gemini-3.1-flash-lite",
                AnalysisLLM.Gemini31FlashLitePreview => "gemini-3.1-flash-lite-preview",
                AnalysisLLM.Gemini31ProPreview => "gemini-3.1-pro-preview",
                AnalysisLLM.Gemini35Flash => "gemini-3.5-flash",
                AnalysisLLM.Gemini36Flash => "gemini-3.6-flash",
                AnalysisLLM.Gemini37Flash => "gemini-3.7-flash",
                AnalysisLLM.Gemini38Flash => "gemini-3.8-flash",
                AnalysisLLM.Gpt5 => "gpt-5",
                AnalysisLLM.Gpt5Mini => "gpt-5-mini",
                AnalysisLLM.Gpt5Nano => "gpt-5-nano",
                AnalysisLLM.Gpt51 => "gpt-5.1",
                AnalysisLLM.Gpt52 => "gpt-5.2",
                AnalysisLLM.Gpt54Mini => "gpt-5.4-mini",
                AnalysisLLM.Gpt54Nano => "gpt-5.4-nano",
                AnalysisLLM.Gpt56Luna => "gpt-5.6-luna",
                AnalysisLLM.Gpt56Terra => "gpt-5.6-terra",
                AnalysisLLM.Gpt6Luna => "gpt-6-luna",
                AnalysisLLM.Gpt61Terra => "gpt-6.1-terra",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnalysisLLM? ToEnum(string value)
        {
            return value switch
            {
                "claude-haiku-5-5" => AnalysisLLM.ClaudeHaiku55,
                "claude-sonnet-4-5" => AnalysisLLM.ClaudeSonnet45,
                "claude-sonnet-4-6" => AnalysisLLM.ClaudeSonnet46,
                "claude-sonnet-5-5" => AnalysisLLM.ClaudeSonnet55,
                "deepseek-v41-flash" => AnalysisLLM.DeepseekV41Flash,
                "gemini-2.5-flash" => AnalysisLLM.Gemini25Flash,
                "gemini-2.5-flash-lite" => AnalysisLLM.Gemini25FlashLite,
                "gemini-3-flash-preview" => AnalysisLLM.Gemini3FlashPreview,
                "gemini-3-pro-preview" => AnalysisLLM.Gemini3ProPreview,
                "gemini-3.1-flash-lite" => AnalysisLLM.Gemini31FlashLite,
                "gemini-3.1-flash-lite-preview" => AnalysisLLM.Gemini31FlashLitePreview,
                "gemini-3.1-pro-preview" => AnalysisLLM.Gemini31ProPreview,
                "gemini-3.5-flash" => AnalysisLLM.Gemini35Flash,
                "gemini-3.6-flash" => AnalysisLLM.Gemini36Flash,
                "gemini-3.7-flash" => AnalysisLLM.Gemini37Flash,
                "gemini-3.8-flash" => AnalysisLLM.Gemini38Flash,
                "gpt-5" => AnalysisLLM.Gpt5,
                "gpt-5-mini" => AnalysisLLM.Gpt5Mini,
                "gpt-5-nano" => AnalysisLLM.Gpt5Nano,
                "gpt-5.1" => AnalysisLLM.Gpt51,
                "gpt-5.2" => AnalysisLLM.Gpt52,
                "gpt-5.4-mini" => AnalysisLLM.Gpt54Mini,
                "gpt-5.4-nano" => AnalysisLLM.Gpt54Nano,
                "gpt-5.6-luna" => AnalysisLLM.Gpt56Luna,
                "gpt-5.6-terra" => AnalysisLLM.Gpt56Terra,
                "gpt-6-luna" => AnalysisLLM.Gpt6Luna,
                "gpt-6.1-terra" => AnalysisLLM.Gpt61Terra,
                _ => null,
            };
        }
    }
}