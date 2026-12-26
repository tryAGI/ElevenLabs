
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Where a conversation's usage last stood against its allowance.
    /// </summary>
    public enum ReceptionUsageState
    {
        /// <summary>
        ///
        /// </summary>
        Overage,
        /// <summary>
        ///
        /// </summary>
        Stopped,
        /// <summary>
        ///
        /// </summary>
        WithinAllowance,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionUsageStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionUsageState value)
        {
            return value switch
            {
                ReceptionUsageState.Overage => "overage",
                ReceptionUsageState.Stopped => "stopped",
                ReceptionUsageState.WithinAllowance => "within_allowance",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionUsageState? ToEnum(string value)
        {
            return value switch
            {
                "overage" => ReceptionUsageState.Overage,
                "stopped" => ReceptionUsageState.Stopped,
                "within_allowance" => ReceptionUsageState.WithinAllowance,
                _ => null,
            };
        }
    }
}