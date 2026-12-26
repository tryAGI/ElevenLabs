
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WhatsAppConversationInfo
    {
        /// <summary>
        /// Default Value: unknown
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WhatsAppConversationInfoDirectionJsonConverter))]
        public global::ElevenLabs.WhatsAppConversationInfoDirection? Direction { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("whatsapp_phone_number_id")]
        public string? WhatsappPhoneNumberId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("whatsapp_user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WhatsappUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("awaiting_first_user_message")]
        public bool? AwaitingFirstUserMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recipient")]
        public global::ElevenLabs.WhatsAppRecipient? Recipient { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_permission_request")]
        public global::ElevenLabs.WhatsAppCallPermissionRequest? CallPermissionRequest { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_result")]
        public global::ElevenLabs.CallResult? CallResult { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("opening_message")]
        public global::ElevenLabs.WhatsAppOpeningMessage? OpeningMessage { get; set; }

        /// <summary>
        /// The customer's phone number in E.164. Null when WhatsApp identifies them only by a business-scoped user ID (username), or when the conversation is redacted.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customer_phone_number")]
        public string? CustomerPhoneNumber { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WhatsAppConversationInfo" /> class.
        /// </summary>
        /// <param name="whatsappUserId"></param>
        /// <param name="direction">
        /// Default Value: unknown
        /// </param>
        /// <param name="whatsappPhoneNumberId"></param>
        /// <param name="awaitingFirstUserMessage"></param>
        /// <param name="recipient"></param>
        /// <param name="callPermissionRequest"></param>
        /// <param name="callResult"></param>
        /// <param name="openingMessage"></param>
        /// <param name="customerPhoneNumber">
        /// The customer's phone number in E.164. Null when WhatsApp identifies them only by a business-scoped user ID (username), or when the conversation is redacted.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WhatsAppConversationInfo(
            string whatsappUserId,
            global::ElevenLabs.WhatsAppConversationInfoDirection? direction,
            string? whatsappPhoneNumberId,
            bool? awaitingFirstUserMessage,
            global::ElevenLabs.WhatsAppRecipient? recipient,
            global::ElevenLabs.WhatsAppCallPermissionRequest? callPermissionRequest,
            global::ElevenLabs.CallResult? callResult,
            global::ElevenLabs.WhatsAppOpeningMessage? openingMessage,
            string? customerPhoneNumber)
        {
            this.Direction = direction;
            this.WhatsappPhoneNumberId = whatsappPhoneNumberId;
            this.WhatsappUserId = whatsappUserId ?? throw new global::System.ArgumentNullException(nameof(whatsappUserId));
            this.AwaitingFirstUserMessage = awaitingFirstUserMessage;
            this.Recipient = recipient;
            this.CallPermissionRequest = callPermissionRequest;
            this.CallResult = callResult;
            this.OpeningMessage = openingMessage;
            this.CustomerPhoneNumber = customerPhoneNumber;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WhatsAppConversationInfo" /> class.
        /// </summary>
        public WhatsAppConversationInfo()
        {
        }

    }
}