
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The background of the output image. With `auto`, the model picks the background that suits the image.<br/>
    /// Default Value: auto
    /// </summary>
    public enum GPTImage26FlareRequestBackground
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
    public static class GPTImage26FlareRequestBackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage26FlareRequestBackground value)
        {
            return value switch
            {
                GPTImage26FlareRequestBackground.Auto => "auto",
                GPTImage26FlareRequestBackground.Opaque => "opaque",
                GPTImage26FlareRequestBackground.Transparent => "transparent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage26FlareRequestBackground? ToEnum(string value)
        {
            return value switch
            {
                "auto" => GPTImage26FlareRequestBackground.Auto,
                "opaque" => GPTImage26FlareRequestBackground.Opaque,
                "transparent" => GPTImage26FlareRequestBackground.Transparent,
                _ => null,
            };
        }
    }
}