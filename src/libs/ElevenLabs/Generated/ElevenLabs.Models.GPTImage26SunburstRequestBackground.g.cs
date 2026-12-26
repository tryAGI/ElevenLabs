
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The background of the output image. With `auto`, the model picks the background that suits the image.<br/>
    /// Default Value: auto
    /// </summary>
    public enum GPTImage26SunburstRequestBackground
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Opaque,
        /// <summary>
        ///
        /// </summary>
        Transparent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GPTImage26SunburstRequestBackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage26SunburstRequestBackground value)
        {
            return value switch
            {
                GPTImage26SunburstRequestBackground.Auto => "auto",
                GPTImage26SunburstRequestBackground.Opaque => "opaque",
                GPTImage26SunburstRequestBackground.Transparent => "transparent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage26SunburstRequestBackground? ToEnum(string value)
        {
            return value switch
            {
                "auto" => GPTImage26SunburstRequestBackground.Auto,
                "opaque" => GPTImage26SunburstRequestBackground.Opaque,
                "transparent" => GPTImage26SunburstRequestBackground.Transparent,
                _ => null,
            };
        }
    }
}