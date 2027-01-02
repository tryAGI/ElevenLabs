
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyHandleAnOutboundCallViaSipTrunkV1ConvaiSipTrunkOutboundCallPost
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_phone_number_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentPhoneNumberId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_initiation_client_data")]
        public global::ElevenLabs.ConversationInitiationClientDataRequestInput? ConversationInitiationClientData { get; set; }

        /// <summary>
        /// Default Value: {"ringing_timeout_secs":60,"twilio_call_recording_enabled":false}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("telephony_call_config")]
        public global::ElevenLabs.TelephonyCallConfigInput? TelephonyCallConfig { get; set; }

        /// <summary>
        /// Return as soon as the call is dispatched, without waiting for it to be answered. The response then carries the `conversation_id` and `sip_call_id`; busy, no-answer and errors are reported on the conversation and through the `call_initiation_failure` webhook.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("async")]
        public bool? Async { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyHandleAnOutboundCallViaSipTrunkV1ConvaiSipTrunkOutboundCallPost" /> class.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="agentPhoneNumberId"></param>
        /// <param name="toNumber"></param>
        /// <param name="conversationInitiationClientData"></param>
        /// <param name="telephonyCallConfig">
        /// Default Value: {"ringing_timeout_secs":60,"twilio_call_recording_enabled":false}
        /// </param>
        /// <param name="async">
        /// Return as soon as the call is dispatched, without waiting for it to be answered. The response then carries the `conversation_id` and `sip_call_id`; busy, no-answer and errors are reported on the conversation and through the `call_initiation_failure` webhook.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyHandleAnOutboundCallViaSipTrunkV1ConvaiSipTrunkOutboundCallPost(
            string agentId,
            string agentPhoneNumberId,
            string toNumber,
            global::ElevenLabs.ConversationInitiationClientDataRequestInput? conversationInitiationClientData,
            global::ElevenLabs.TelephonyCallConfigInput? telephonyCallConfig,
            bool? async)
        {
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.AgentPhoneNumberId = agentPhoneNumberId ?? throw new global::System.ArgumentNullException(nameof(agentPhoneNumberId));
            this.ToNumber = toNumber ?? throw new global::System.ArgumentNullException(nameof(toNumber));
            this.ConversationInitiationClientData = conversationInitiationClientData;
            this.TelephonyCallConfig = telephonyCallConfig;
            this.Async = async;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyHandleAnOutboundCallViaSipTrunkV1ConvaiSipTrunkOutboundCallPost" /> class.
        /// </summary>
        public BodyHandleAnOutboundCallViaSipTrunkV1ConvaiSipTrunkOutboundCallPost()
        {
        }

    }
}