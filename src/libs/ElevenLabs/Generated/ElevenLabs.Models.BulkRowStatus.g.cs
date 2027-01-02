
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum BulkRowStatus
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Succeeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BulkRowStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BulkRowStatus value)
        {
            return value switch
            {
                BulkRowStatus.Failed => "failed",
                BulkRowStatus.Pending => "pending",
                BulkRowStatus.Running => "running",
                BulkRowStatus.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BulkRowStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => BulkRowStatus.Failed,
                "pending" => BulkRowStatus.Pending,
                "running" => BulkRowStatus.Running,
                "succeeded" => BulkRowStatus.Succeeded,
                _ => null,
            };
        }
    }
}