
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionConversationKnowledgeGap
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_gap_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string KnowledgeGapId { get; set; }

        /// <summary>
        /// What the caller asked that the receptionist could not answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("question")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Question { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("answer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Answer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.ReceptionKnowledgeGapStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.ReceptionKnowledgeGapStatus Status { get; set; }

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
        /// Initializes a new instance of the <see cref="ReceptionConversationKnowledgeGap" /> class.
        /// </summary>
        /// <param name="knowledgeGapId"></param>
        /// <param name="question">
        /// What the caller asked that the receptionist could not answer.
        /// </param>
        /// <param name="answer"></param>
        /// <param name="status"></param>
        /// <param name="createdAtUnix"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionConversationKnowledgeGap(
            string knowledgeGapId,
            string question,
            string answer,
            global::ElevenLabs.ReceptionKnowledgeGapStatus status,
            int createdAtUnix)
        {
            this.KnowledgeGapId = knowledgeGapId ?? throw new global::System.ArgumentNullException(nameof(knowledgeGapId));
            this.Question = question ?? throw new global::System.ArgumentNullException(nameof(question));
            this.Answer = answer ?? throw new global::System.ArgumentNullException(nameof(answer));
            this.Status = status;
            this.CreatedAtUnix = createdAtUnix;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionConversationKnowledgeGap" /> class.
        /// </summary>
        public ReceptionConversationKnowledgeGap()
        {
        }

    }
}