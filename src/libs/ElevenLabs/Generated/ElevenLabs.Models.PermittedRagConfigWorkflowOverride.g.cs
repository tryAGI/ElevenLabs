
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PermittedRagConfigWorkflowOverride
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embedding_model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.EmbeddingModelEnum?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.EmbeddingModelEnum?, global::ElevenLabs.Withheld>? EmbeddingModel { get; set; }

        /// <summary>
        /// Maximum vector distance of retrieved chunks.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_vector_distance")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<double?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? MaxVectorDistance { get; set; }

        /// <summary>
        /// Maximum total length of document chunks retrieved from RAG.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_documents_length")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? MaxDocumentsLength { get; set; }

        /// <summary>
        /// Maximum number of RAG document chunks to initially retrieve from the vector store. These are then further filtered by vector distance and total length.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_retrieved_rag_chunks_count")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? MaxRetrievedRagChunksCount { get; set; }

        /// <summary>
        /// Number of candidates evaluated in ANN vector search. Higher number means better results, but higher latency. Minimum recommended value is 100. If disabled, the default value is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("num_candidates")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? NumCandidates { get; set; }

        /// <summary>
        /// Custom prompt for rewriting user queries before RAG retrieval. The conversation history will be automatically appended at the end. If not set, the default prompt will be used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query_rewrite_prompt_override")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<string, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? QueryRewritePromptOverride { get; set; }

        /// <summary>
        /// When set, the agent uses the knowledge_base tool instead of the legacy knowledge_base_rag tool. None means the agent is not opted in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_base_tool_info")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.KnowledgeBaseToolInfo, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.KnowledgeBaseToolInfo, global::ElevenLabs.Withheld>? KnowledgeBaseToolInfo { get; set; }

        /// <summary>
        /// When true, knowledge base content keeps its markdown links, and retrieved chunks from URL-sourced documents are annotated with the canonical page URL so the agent can cite it. When false, markdown links are replaced by their text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_source_urls")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<bool?, global::ElevenLabs.Withheld>))]
        public global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? IncludeSourceUrls { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedRagConfigWorkflowOverride" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="embeddingModel"></param>
        /// <param name="maxVectorDistance">
        /// Maximum vector distance of retrieved chunks.
        /// </param>
        /// <param name="maxDocumentsLength">
        /// Maximum total length of document chunks retrieved from RAG.
        /// </param>
        /// <param name="maxRetrievedRagChunksCount">
        /// Maximum number of RAG document chunks to initially retrieve from the vector store. These are then further filtered by vector distance and total length.
        /// </param>
        /// <param name="numCandidates">
        /// Number of candidates evaluated in ANN vector search. Higher number means better results, but higher latency. Minimum recommended value is 100. If disabled, the default value is used.
        /// </param>
        /// <param name="queryRewritePromptOverride">
        /// Custom prompt for rewriting user queries before RAG retrieval. The conversation history will be automatically appended at the end. If not set, the default prompt will be used.
        /// </param>
        /// <param name="knowledgeBaseToolInfo">
        /// When set, the agent uses the knowledge_base tool instead of the legacy knowledge_base_rag tool. None means the agent is not opted in.
        /// </param>
        /// <param name="includeSourceUrls">
        /// When true, knowledge base content keeps its markdown links, and retrieved chunks from URL-sourced documents are annotated with the canonical page URL so the agent can cite it. When false, markdown links are replaced by their text.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermittedRagConfigWorkflowOverride(
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? enabled,
            global::ElevenLabs.AnyOf<global::ElevenLabs.EmbeddingModelEnum?, global::ElevenLabs.Withheld>? embeddingModel,
            global::ElevenLabs.AnyOf<double?, global::ElevenLabs.Withheld>? maxVectorDistance,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? maxDocumentsLength,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? maxRetrievedRagChunksCount,
            global::ElevenLabs.AnyOf<int?, global::ElevenLabs.Withheld>? numCandidates,
            global::ElevenLabs.AnyOf<string, global::ElevenLabs.Withheld>? queryRewritePromptOverride,
            global::ElevenLabs.AnyOf<global::ElevenLabs.KnowledgeBaseToolInfo, global::ElevenLabs.Withheld>? knowledgeBaseToolInfo,
            global::ElevenLabs.AnyOf<bool?, global::ElevenLabs.Withheld>? includeSourceUrls)
        {
            this.Enabled = enabled;
            this.EmbeddingModel = embeddingModel;
            this.MaxVectorDistance = maxVectorDistance;
            this.MaxDocumentsLength = maxDocumentsLength;
            this.MaxRetrievedRagChunksCount = maxRetrievedRagChunksCount;
            this.NumCandidates = numCandidates;
            this.QueryRewritePromptOverride = queryRewritePromptOverride;
            this.KnowledgeBaseToolInfo = knowledgeBaseToolInfo;
            this.IncludeSourceUrls = includeSourceUrls;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermittedRagConfigWorkflowOverride" /> class.
        /// </summary>
        public PermittedRagConfigWorkflowOverride()
        {
        }

    }
}