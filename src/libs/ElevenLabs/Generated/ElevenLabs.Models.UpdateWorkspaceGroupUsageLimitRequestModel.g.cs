
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateWorkspaceGroupUsageLimitRequestModel
    {
        /// <summary>
        /// Monthly credit usage limit shared by the billing group. Use `unlimited` to remove the limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage_limit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<int?, string> UsageLimit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWorkspaceGroupUsageLimitRequestModel" /> class.
        /// </summary>
        /// <param name="usageLimit">
        /// Monthly credit usage limit shared by the billing group. Use `unlimited` to remove the limit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateWorkspaceGroupUsageLimitRequestModel(
            global::ElevenLabs.AnyOf<int?, string> usageLimit)
        {
            this.UsageLimit = usageLimit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWorkspaceGroupUsageLimitRequestModel" /> class.
        /// </summary>
        public UpdateWorkspaceGroupUsageLimitRequestModel()
        {
        }

    }
}