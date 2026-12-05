
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReceptionResellerWorkspaceTeamResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionTeamMemberResponse> Members { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invites")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionTeamInviteResponse> Invites { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_team_members")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxTeamMembers { get; set; }

        /// <summary>
        /// Members plus pending invites, as the invite check counts them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seats_used")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SeatsUsed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionResellerWorkspaceTeamResponse" /> class.
        /// </summary>
        /// <param name="members"></param>
        /// <param name="invites"></param>
        /// <param name="maxTeamMembers"></param>
        /// <param name="seatsUsed">
        /// Members plus pending invites, as the invite check counts them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReceptionResellerWorkspaceTeamResponse(
            global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionTeamMemberResponse> members,
            global::System.Collections.Generic.IList<global::ElevenLabs.ReceptionTeamInviteResponse> invites,
            int maxTeamMembers,
            int seatsUsed)
        {
            this.Members = members ?? throw new global::System.ArgumentNullException(nameof(members));
            this.Invites = invites ?? throw new global::System.ArgumentNullException(nameof(invites));
            this.MaxTeamMembers = maxTeamMembers;
            this.SeatsUsed = seatsUsed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceptionResellerWorkspaceTeamResponse" /> class.
        /// </summary>
        public ReceptionResellerWorkspaceTeamResponse()
        {
        }

    }
}