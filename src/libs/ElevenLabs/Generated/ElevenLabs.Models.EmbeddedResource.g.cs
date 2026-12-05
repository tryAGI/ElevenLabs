
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The contents of a resource, embedded into a prompt or tool call result.<br/>
    /// It is up to the client how best to render embedded resources for the benefit<br/>
    /// of the LLM and/or the user.
    /// </summary>
    public sealed partial class EmbeddedResource
    {
        /// <summary>
        /// Default Value: resource
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.TextResourceContents, global::ElevenLabs.BlobResourceContents>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<global::ElevenLabs.TextResourceContents, global::ElevenLabs.BlobResourceContents> Resource { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotations")]
        public global::ElevenLabs.Annotations? Annotations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_meta")]
        public object? Meta { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddedResource" /> class.
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="type">
        /// Default Value: resource
        /// </param>
        /// <param name="annotations"></param>
        /// <param name="meta"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmbeddedResource(
            global::ElevenLabs.AnyOf<global::ElevenLabs.TextResourceContents, global::ElevenLabs.BlobResourceContents> resource,
            string? type,
            global::ElevenLabs.Annotations? annotations,
            object? meta)
        {
            this.Type = type;
            this.Resource = resource;
            this.Annotations = annotations;
            this.Meta = meta;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddedResource" /> class.
        /// </summary>
        public EmbeddedResource()
        {
        }

    }
}