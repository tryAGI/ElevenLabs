
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionConversationAnalysis
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public string? Summary { get; set; }

        /// <summary>
        /// What the caller wanted, e.g. Book Appointment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("intent")]
        public string? Intent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public global::ElevenLabs.PriorityIntent? Priority { get; set; }

        /// <summary>
        /// As the app's Spam view shows it: the owner's own decision when they made one, else the call analysis', which never counts an emergency or a call that produced a booking, order or quote.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_spam")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsSpam { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationAnalysis" /> class.
        /// </summary>
        /// <param name="isSpam">
        /// As the app's Spam view shows it: the owner's own decision when they made one, else the call analysis', which never counts an emergency or a call that produced a booking, order or quote.
        /// </param>
        /// <param name="title"></param>
        /// <param name="summary"></param>
        /// <param name="intent">
        /// What the caller wanted, e.g. Book Appointment.
        /// </param>
        /// <param name="priority"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionConversationAnalysis(
            bool isSpam,
            string? title,
            string? summary,
            string? intent,
            global::ElevenLabs.PriorityIntent? priority)
        {
            this.Title = title;
            this.Summary = summary;
            this.Intent = intent;
            this.Priority = priority;
            this.IsSpam = isSpam;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationAnalysis" /> class.
        /// </summary>
        public ReceptionConversationAnalysis()
        {
        }

    }
}