
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PostCallWebhookDeliveryStatus
    {
        /// <summary>
        ///
        /// </summary>
        Delivered,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Retrying,
        /// <summary>
        ///
        /// </summary>
        Skipped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PostCallWebhookDeliveryStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PostCallWebhookDeliveryStatus value)
        {
            return value switch
            {
                PostCallWebhookDeliveryStatus.Delivered => "delivered",
                PostCallWebhookDeliveryStatus.Failed => "failed",
                PostCallWebhookDeliveryStatus.Retrying => "retrying",
                PostCallWebhookDeliveryStatus.Skipped => "skipped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PostCallWebhookDeliveryStatus? ToEnum(string value)
        {
            return value switch
            {
                "delivered" => PostCallWebhookDeliveryStatus.Delivered,
                "failed" => PostCallWebhookDeliveryStatus.Failed,
                "retrying" => PostCallWebhookDeliveryStatus.Retrying,
                "skipped" => PostCallWebhookDeliveryStatus.Skipped,
                _ => null,
            };
        }
    }
}