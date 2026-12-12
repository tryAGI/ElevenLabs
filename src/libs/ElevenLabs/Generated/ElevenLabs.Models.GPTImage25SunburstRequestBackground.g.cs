
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The background of the output image. With `auto`, the model picks the background that suits the image.<br/>
    /// Default Value: auto
    /// </summary>
    public enum GPTImage25SunburstRequestBackground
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
    public static class GPTImage25SunburstRequestBackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage25SunburstRequestBackground value)
        {
            return value switch
            {
                GPTImage25SunburstRequestBackground.Auto => "auto",
                GPTImage25SunburstRequestBackground.Opaque => "opaque",
                GPTImage25SunburstRequestBackground.Transparent => "transparent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage25SunburstRequestBackground? ToEnum(string value)
        {
            return value switch
            {
                "auto" => GPTImage25SunburstRequestBackground.Auto,
                "opaque" => GPTImage25SunburstRequestBackground.Opaque,
                "transparent" => GPTImage25SunburstRequestBackground.Transparent,
                _ => null,
            };
        }
    }
}