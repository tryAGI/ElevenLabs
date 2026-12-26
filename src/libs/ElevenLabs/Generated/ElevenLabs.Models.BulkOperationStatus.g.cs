
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum BulkOperationStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        CompletedWithErrors,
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BulkOperationStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BulkOperationStatus value)
        {
            return value switch
            {
                BulkOperationStatus.Completed => "completed",
                BulkOperationStatus.CompletedWithErrors => "completed_with_errors",
                BulkOperationStatus.Failed => "failed",
                BulkOperationStatus.Pending => "pending",
                BulkOperationStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BulkOperationStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => BulkOperationStatus.Completed,
                "completed_with_errors" => BulkOperationStatus.CompletedWithErrors,
                "failed" => BulkOperationStatus.Failed,
                "pending" => BulkOperationStatus.Pending,
                "running" => BulkOperationStatus.Running,
                _ => null,
            };
        }
    }
}