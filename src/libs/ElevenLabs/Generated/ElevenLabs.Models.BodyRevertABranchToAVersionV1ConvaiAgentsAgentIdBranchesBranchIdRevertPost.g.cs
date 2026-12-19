
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost
    {
        /// <summary>
        /// Version of the agent whose content the branch goes back to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VersionId { get; set; }

        /// <summary>
        /// Tip version of the branch the caller last saw. If the branch has a different tip when the revert runs, nothing changes and the request fails with 409 `branch_tip_changed`: load the branch again and retry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_tip_version_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ExpectedTipVersionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost" /> class.
        /// </summary>
        /// <param name="versionId">
        /// Version of the agent whose content the branch goes back to.
        /// </param>
        /// <param name="expectedTipVersionId">
        /// Tip version of the branch the caller last saw. If the branch has a different tip when the revert runs, nothing changes and the request fails with 409 `branch_tip_changed`: load the branch again and retry.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost(
            string versionId,
            string expectedTipVersionId)
        {
            this.VersionId = versionId ?? throw new global::System.ArgumentNullException(nameof(versionId));
            this.ExpectedTipVersionId = expectedTipVersionId ?? throw new global::System.ArgumentNullException(nameof(expectedTipVersionId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost" /> class.
        /// </summary>
        public BodyRevertABranchToAVersionV1ConvaiAgentsAgentIdBranchesBranchIdRevertPost()
        {
        }

    }
}