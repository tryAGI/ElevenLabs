
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Test-specific response mocks, keyed by tool ID. Applied ahead of the tool's shared mocks and only within this test. Only take effect for tools that are mocked (see tool_mock_config). For the escalate tool ('__system_escalate'), a mock's is_error picks the outcome (false: the conversation is handed over and ends, true: the escalation fails and the rule's on_failure applies), its mock_result is ignored, and an escalation no mock matches fails. Mocking escalate requires conversation_initiation_source.
    /// </summary>
    public sealed partial class GetSimulationTestResponseModelToolMockOverrides
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}