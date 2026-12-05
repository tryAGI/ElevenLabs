
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMemberUsageLimitResponseModel
    {
        /// <summary>
        /// Monthly credit usage limit of the member or service account. Null when no limit is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage_limit")]
        public int? UsageLimit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMemberUsageLimitResponseModel" /> class.
        /// </summary>
        /// <param name="usageLimit">
        /// Monthly credit usage limit of the member or service account. Null when no limit is set.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMemberUsageLimitResponseModel(
            int? usageLimit)
        {
            this.UsageLimit = usageLimit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMemberUsageLimitResponseModel" /> class.
        /// </summary>
        public GetMemberUsageLimitResponseModel()
        {
        }

    }
}