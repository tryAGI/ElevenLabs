
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// A row in the booking details table (label + value, both block lists).
    /// </summary>
    public sealed partial class BookingDetailRow
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.LabelItem>? Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ValueItem>? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BookingDetailRow" /> class.
        /// </summary>
        /// <param name="label"></param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BookingDetailRow(
            global::System.Collections.Generic.IList<global::ElevenLabs.LabelItem>? label,
            global::System.Collections.Generic.IList<global::ElevenLabs.ValueItem>? value)
        {
            this.Label = label;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BookingDetailRow" /> class.
        /// </summary>
        public BookingDetailRow()
        {
        }

    }
}