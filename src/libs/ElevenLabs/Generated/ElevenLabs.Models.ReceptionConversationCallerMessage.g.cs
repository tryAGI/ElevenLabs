
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionConversationCallerMessage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MessageId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("body")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Body { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FromName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_phone")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FromPhone { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_verified")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PhoneVerified { get; set; }

        /// <summary>
        /// What kind of message this is, e.g. Job request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.PriorityIntentJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.PriorityIntent Priority { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at_unix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAtUnix { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationCallerMessage" /> class.
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="body"></param>
        /// <param name="fromName"></param>
        /// <param name="fromPhone"></param>
        /// <param name="phoneVerified"></param>
        /// <param name="label">
        /// What kind of message this is, e.g. Job request.
        /// </param>
        /// <param name="priority"></param>
        /// <param name="createdAtUnix"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionConversationCallerMessage(
            string messageId,
            string body,
            string fromName,
            string fromPhone,
            bool phoneVerified,
            string label,
            global::ElevenLabs.PriorityIntent priority,
            int createdAtUnix)
        {
            this.MessageId = messageId ?? throw new global::System.ArgumentNullException(nameof(messageId));
            this.Body = body ?? throw new global::System.ArgumentNullException(nameof(body));
            this.FromName = fromName ?? throw new global::System.ArgumentNullException(nameof(fromName));
            this.FromPhone = fromPhone ?? throw new global::System.ArgumentNullException(nameof(fromPhone));
            this.PhoneVerified = phoneVerified;
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.Priority = priority;
            this.CreatedAtUnix = createdAtUnix;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationCallerMessage" /> class.
        /// </summary>
        public ReceptionConversationCallerMessage()
        {
        }

    }
}