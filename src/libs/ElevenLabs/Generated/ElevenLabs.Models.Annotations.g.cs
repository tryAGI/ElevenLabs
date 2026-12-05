
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Optional annotations the client can use to inform how objects are used or displayed.
    /// </summary>
    public sealed partial class Annotations
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.AnnotationsAudienceVariant1Item>? Audience { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public double? Priority { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastModified")]
        public string? LastModified { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Annotations" /> class.
        /// </summary>
        /// <param name="audience"></param>
        /// <param name="priority"></param>
        /// <param name="lastModified"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Annotations(
            global::System.Collections.Generic.IList<global::ElevenLabs.AnnotationsAudienceVariant1Item>? audience,
            double? priority,
            string? lastModified)
        {
            this.Audience = audience;
            this.Priority = priority;
            this.LastModified = lastModified;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Annotations" /> class.
        /// </summary>
        public Annotations()
        {
        }

    }
}