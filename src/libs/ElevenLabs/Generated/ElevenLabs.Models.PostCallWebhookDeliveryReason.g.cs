
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PostCallWebhookDeliveryReason
    {
        /// <summary>
        ///
        /// </summary>
        ConfigurationError,
        /// <summary>
        ///
        /// </summary>
        ConnectionError,
        /// <summary>
        ///
        /// </summary>
        HttpError,
        /// <summary>
        ///
        /// </summary>
        InternalError,
        /// <summary>
        ///
        /// </summary>
        NoAudio,
        /// <summary>
        ///
        /// </summary>
        NotConfigured,
        /// <summary>
        ///
        /// </summary>
        PersistentSession,
        /// <summary>
        ///
        /// </summary>
        RedactionFailed,
        /// <summary>
        ///
        /// </summary>
        RetryQueueFull,
        /// <summary>
        ///
        /// </summary>
        Timeout,
        /// <summary>
        ///
        /// </summary>
        WebhookAutoDisabled,
        /// <summary>
        ///
        /// </summary>
        WebhookDisabled,
        /// <summary>
        ///
        /// </summary>
        WebhookNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PostCallWebhookDeliveryReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PostCallWebhookDeliveryReason value)
        {
            return value switch
            {
                PostCallWebhookDeliveryReason.ConfigurationError => "configuration_error",
                PostCallWebhookDeliveryReason.ConnectionError => "connection_error",
                PostCallWebhookDeliveryReason.HttpError => "http_error",
                PostCallWebhookDeliveryReason.InternalError => "internal_error",
                PostCallWebhookDeliveryReason.NoAudio => "no_audio",
                PostCallWebhookDeliveryReason.NotConfigured => "not_configured",
                PostCallWebhookDeliveryReason.PersistentSession => "persistent_session",
                PostCallWebhookDeliveryReason.RedactionFailed => "redaction_failed",
                PostCallWebhookDeliveryReason.RetryQueueFull => "retry_queue_full",
                PostCallWebhookDeliveryReason.Timeout => "timeout",
                PostCallWebhookDeliveryReason.WebhookAutoDisabled => "webhook_auto_disabled",
                PostCallWebhookDeliveryReason.WebhookDisabled => "webhook_disabled",
                PostCallWebhookDeliveryReason.WebhookNotFound => "webhook_not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PostCallWebhookDeliveryReason? ToEnum(string value)
        {
            return value switch
            {
                "configuration_error" => PostCallWebhookDeliveryReason.ConfigurationError,
                "connection_error" => PostCallWebhookDeliveryReason.ConnectionError,
                "http_error" => PostCallWebhookDeliveryReason.HttpError,
                "internal_error" => PostCallWebhookDeliveryReason.InternalError,
                "no_audio" => PostCallWebhookDeliveryReason.NoAudio,
                "not_configured" => PostCallWebhookDeliveryReason.NotConfigured,
                "persistent_session" => PostCallWebhookDeliveryReason.PersistentSession,
                "redaction_failed" => PostCallWebhookDeliveryReason.RedactionFailed,
                "retry_queue_full" => PostCallWebhookDeliveryReason.RetryQueueFull,
                "timeout" => PostCallWebhookDeliveryReason.Timeout,
                "webhook_auto_disabled" => PostCallWebhookDeliveryReason.WebhookAutoDisabled,
                "webhook_disabled" => PostCallWebhookDeliveryReason.WebhookDisabled,
                "webhook_not_found" => PostCallWebhookDeliveryReason.WebhookNotFound,
                _ => null,
            };
        }
    }
}