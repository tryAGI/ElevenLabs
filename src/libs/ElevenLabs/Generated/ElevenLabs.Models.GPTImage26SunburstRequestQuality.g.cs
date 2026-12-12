
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The quality of the output image.<br/>
    /// Default Value: high
    /// </summary>
    public enum GPTImage26SunburstRequestQuality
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
    public static class GPTImage26SunburstRequestQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage26SunburstRequestQuality value)
        {
            return value switch
            {
                GPTImage26SunburstRequestQuality.High => "high",
                GPTImage26SunburstRequestQuality.Low => "low",
                GPTImage26SunburstRequestQuality.Max => "max",
                GPTImage26SunburstRequestQuality.Medium => "medium",
                GPTImage26SunburstRequestQuality.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage26SunburstRequestQuality? ToEnum(string value)
        {
            return value switch
            {
                "high" => GPTImage26SunburstRequestQuality.High,
                "low" => GPTImage26SunburstRequestQuality.Low,
                "max" => GPTImage26SunburstRequestQuality.Max,
                "medium" => GPTImage26SunburstRequestQuality.Medium,
                "xhigh" => GPTImage26SunburstRequestQuality.Xhigh,
                _ => null,
            };
        }
    }
}