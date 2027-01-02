
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PostCallWebhookDelivery
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PostCallWebhookDeliveryStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PostCallWebhookDeliveryStatus Status { get; set; }

        /// <summary>
        /// Why the webhook was skipped or its last attempt failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::ElevenLabs.PostCallWebhookDeliveryReason? Reason { get; set; }

        /// <summary>
        /// The status code the endpoint answered with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("http_status_code")]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// The webhook the event is sent to; unset when none is configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_id")]
        public string? WebhookId { get; set; }

        /// <summary>
        /// Number of the latest delivery attempt, including a retry skipped or failed before sending; 0 when the first attempt was skipped or failed before sending.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Attempts { get; set; }

        /// <summary>
        /// When this status was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at_unix_secs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int UpdatedAtUnixSecs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PostCallWebhookDelivery" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="attempts">
        /// Number of the latest delivery attempt, including a retry skipped or failed before sending; 0 when the first attempt was skipped or failed before sending.
        /// </param>
        /// <param name="updatedAtUnixSecs">
        /// When this status was recorded.
        /// </param>
        /// <param name="reason">
        /// Why the webhook was skipped or its last attempt failed.
        /// </param>
        /// <param name="httpStatusCode">
        /// The status code the endpoint answered with.
        /// </param>
        /// <param name="webhookId">
        /// The webhook the event is sent to; unset when none is configured.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PostCallWebhookDelivery(
            global::ElevenLabs.PostCallWebhookDeliveryStatus status,
            int attempts,
            int updatedAtUnixSecs,
            global::ElevenLabs.PostCallWebhookDeliveryReason? reason,
            int? httpStatusCode,
            string? webhookId)
        {
            this.Status = status;
            this.Reason = reason;
            this.HttpStatusCode = httpStatusCode;
            this.WebhookId = webhookId;
            this.Attempts = attempts;
            this.UpdatedAtUnixSecs = updatedAtUnixSecs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostCallWebhookDelivery" /> class.
        /// </summary>
        public PostCallWebhookDelivery()
        {
        }

    }
}