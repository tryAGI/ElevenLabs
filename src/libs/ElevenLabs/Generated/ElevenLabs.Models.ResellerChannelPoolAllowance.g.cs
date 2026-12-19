
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResellerChannelPoolAllowance
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.UsageChannel> Channels { get; set; }

        /// <summary>
        /// Minutes, or messages for chat.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("included_units")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double IncludedUnits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerChannelPoolAllowance" /> class.
        /// </summary>
        /// <param name="channels"></param>
        /// <param name="includedUnits">
        /// Minutes, or messages for chat.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResellerChannelPoolAllowance(
            global::System.Collections.Generic.IList<global::ElevenLabs.UsageChannel> channels,
            double includedUnits)
        {
            this.Channels = channels ?? throw new global::System.ArgumentNullException(nameof(channels));
            this.IncludedUnits = includedUnits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResellerChannelPoolAllowance" /> class.
        /// </summary>
        public ResellerChannelPoolAllowance()
        {
        }

    }
}