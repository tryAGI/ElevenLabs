
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Default Value: never
    /// </summary>
    public enum WidgetStartCollapsed
    {
        /// <summary>
        ///
        /// </summary>
        Always,
        /// <summary>
        ///
        /// </summary>
        Mobile,
        /// <summary>
        ///
        /// </summary>
        Never,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WidgetStartCollapsedExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WidgetStartCollapsed value)
        {
            return value switch
            {
                WidgetStartCollapsed.Always => "always",
                WidgetStartCollapsed.Mobile => "mobile",
                WidgetStartCollapsed.Never => "never",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WidgetStartCollapsed? ToEnum(string value)
        {
            return value switch
            {
                "always" => WidgetStartCollapsed.Always,
                "mobile" => WidgetStartCollapsed.Mobile,
                "never" => WidgetStartCollapsed.Never,
                _ => null,
            };
        }
    }
}