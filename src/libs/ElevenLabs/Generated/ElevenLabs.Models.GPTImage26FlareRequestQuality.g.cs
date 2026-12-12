
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The quality of the output image.<br/>
    /// Default Value: high
    /// </summary>
    public enum GPTImage26FlareRequestQuality
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Max,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        Xhigh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GPTImage26FlareRequestQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage26FlareRequestQuality value)
        {
            return value switch
            {
                GPTImage26FlareRequestQuality.High => "high",
                GPTImage26FlareRequestQuality.Low => "low",
                GPTImage26FlareRequestQuality.Max => "max",
                GPTImage26FlareRequestQuality.Medium => "medium",
                GPTImage26FlareRequestQuality.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage26FlareRequestQuality? ToEnum(string value)
        {
            return value switch
            {
                "high" => GPTImage26FlareRequestQuality.High,
                "low" => GPTImage26FlareRequestQuality.Low,
                "max" => GPTImage26FlareRequestQuality.Max,
                "medium" => GPTImage26FlareRequestQuality.Medium,
                "xhigh" => GPTImage26FlareRequestQuality.Xhigh,
                _ => null,
            };
        }
    }
}