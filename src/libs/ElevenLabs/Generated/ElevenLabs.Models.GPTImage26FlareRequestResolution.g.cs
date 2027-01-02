
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The resolution of the output image.<br/>
    /// Default Value: 1K
    /// </summary>
    public enum GPTImage26FlareRequestResolution
    {
        /// <summary>
        ///
        /// </summary>
        x1k,
        /// <summary>
        ///
        /// </summary>
        x2k,
        /// <summary>
        ///
        /// </summary>
        x4k,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GPTImage26FlareRequestResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage26FlareRequestResolution value)
        {
            return value switch
            {
                GPTImage26FlareRequestResolution.x1k => "1K",
                GPTImage26FlareRequestResolution.x2k => "2K",
                GPTImage26FlareRequestResolution.x4k => "4K",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage26FlareRequestResolution? ToEnum(string value)
        {
            return value switch
            {
                "1K" => GPTImage26FlareRequestResolution.x1k,
                "2K" => GPTImage26FlareRequestResolution.x2k,
                "4K" => GPTImage26FlareRequestResolution.x4k,
                _ => null,
            };
        }
    }
}