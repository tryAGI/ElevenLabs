
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KnowledgeBaseDocumentEntry
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"document"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "document";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("document_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DocumentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Content { get; set; }

        /// <summary>
        /// Whether the document was cut to the configured character limit.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("truncated")]
        public bool? Truncated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeBaseDocumentEntry" /> class.
        /// </summary>
        /// <param name="documentId"></param>
        /// <param name="content"></param>
        /// <param name="truncated">
        /// Whether the document was cut to the configured character limit.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KnowledgeBaseDocumentEntry(
            string documentId,
            string content,
            bool? truncated,
            string type = "document")
        {
            this.Type = type;
            this.DocumentId = documentId ?? throw new global::System.ArgumentNullException(nameof(documentId));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.Truncated = truncated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeBaseDocumentEntry" /> class.
        /// </summary>
        public KnowledgeBaseDocumentEntry()
        {
        }

    }
}