
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PriorityIntent
    {
        /// <summary>
        ///
        /// </summary>
        Emergency,
        /// <summary>
        ///
        /// </summary>
        Normal,
        /// <summary>
        ///
        /// </summary>
        Urgent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PriorityIntentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PriorityIntent value)
        {
            return value switch
            {
                PriorityIntent.Emergency => "emergency",
                PriorityIntent.Normal => "normal",
                PriorityIntent.Urgent => "urgent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PriorityIntent? ToEnum(string value)
        {
            return value switch
            {
                "emergency" => PriorityIntent.Emergency,
                "normal" => PriorityIntent.Normal,
                "urgent" => PriorityIntent.Urgent,
                _ => null,
            };
        }
    }
}