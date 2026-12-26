
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateTicketCustomFieldRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Revision { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived")]
        public bool? Archived { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.TicketCustomFieldOptionEdit>? Options { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTicketCustomFieldRequest" /> class.
        /// </summary>
        /// <param name="revision"></param>
        /// <param name="archived"></param>
        /// <param name="label"></param>
        /// <param name="options"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateTicketCustomFieldRequest(
            int revision,
            bool? archived,
            string? label,
            global::System.Collections.Generic.IList<global::ElevenLabs.TicketCustomFieldOptionEdit>? options)
        {
            this.Revision = revision;
            this.Archived = archived;
            this.Label = label;
            this.Options = options;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTicketCustomFieldRequest" /> class.
        /// </summary>
        public UpdateTicketCustomFieldRequest()
        {
        }

    }
}