
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The background of the output image. With `auto`, the model picks the background that suits the image.<br/>
    /// Default Value: auto
    /// </summary>
    public enum GPTImage25FlareRequestBackground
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
    public static class GPTImage25FlareRequestBackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GPTImage25FlareRequestBackground value)
        {
            return value switch
            {
                GPTImage25FlareRequestBackground.Auto => "auto",
                GPTImage25FlareRequestBackground.Opaque => "opaque",
                GPTImage25FlareRequestBackground.Transparent => "transparent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GPTImage25FlareRequestBackground? ToEnum(string value)
        {
            return value switch
            {
                "auto" => GPTImage25FlareRequestBackground.Auto,
                "opaque" => GPTImage25FlareRequestBackground.Opaque,
                "transparent" => GPTImage25FlareRequestBackground.Transparent,
                _ => null,
            };
        }
    }
}