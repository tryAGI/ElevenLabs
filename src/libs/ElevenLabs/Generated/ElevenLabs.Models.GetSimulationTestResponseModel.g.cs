
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetSimulationTestResponseModel
    {
        /// <summary>
        /// The access information for the requesting user on this test.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_info")]
        public global::ElevenLabs.ResourceAccessInfo? AccessInfo { get; set; }

        /// <summary>
        /// Metadata of a conversation this test was created from (if applicable).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_conversation_metadata")]
        public global::ElevenLabs.TestFromConversationMetadataOutput? FromConversationMetadata { get; set; }

        /// <summary>
        /// Dynamic variables to replace in the agent config during testing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        public object? DynamicVariables { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat_history")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.ConversationHistoryTranscriptCommonModelOutput>? ChatHistory { get; set; }

        /// <summary>
        /// Simulate the test as if the conversation originated from this channel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_initiation_source")]
        public global::ElevenLabs.ConversationInitiationSource? ConversationInitiationSource { get; set; }

        /// <summary>
        /// The environment to resolve environment-specific variable values against when running this test (URL, headers, auth connections). If not provided, defaults to 'production'. For simulation tests, simulation_environment takes precedence when set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        public string? Environment { get; set; }

        /// <summary>
        /// Default Value: simulation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Deprecated legacy single success criterion. Use success_conditions instead. At least one of success_condition or success_conditions is required.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_condition")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? SuccessCondition { get; set; }

        /// <summary>
        /// List of prompts that evaluate whether the simulation was successful. If provided, all criteria are evaluated and merged into a final result. Capped at the maximum number of evaluation criteria.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_conditions")]
        public global::System.Collections.Generic.IList<string>? SuccessConditions { get; set; }

        /// <summary>
        /// Description of the simulation scenario and user persona for simulation tests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulation_scenario")]
        public string? SimulationScenario { get; set; }

        /// <summary>
        /// Maximum number of conversation turns for simulation tests.<br/>
        /// Default Value: 5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulation_max_turns")]
        public int? SimulationMaxTurns { get; set; }

        /// <summary>
        /// The environment to use when running this simulation test. If not provided, defaults to 'production'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulation_environment")]
        public string? SimulationEnvironment { get; set; }

        /// <summary>
        /// Configuration for which tools to mock and fallback behavior.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_mock_config")]
        public global::ElevenLabs.SimulationToolMockBehaviorConfig? ToolMockConfig { get; set; }

        /// <summary>
        /// Test-specific response mocks, keyed by tool ID. Applied ahead of the tool's shared mocks and only within this test. Only take effect for tools that are mocked (see tool_mock_config). For the escalate tool ('__system_escalate'), a mock's is_error picks the outcome (false: the conversation is handed over and ends, true: the escalation fails and the rule's on_failure applies), its mock_result is ignored, and an escalation no mock matches fails. Mocking escalate requires conversation_initiation_source.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_mock_overrides")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::ElevenLabs.ToolResponseMockConfigOutput>>? ToolMockOverrides { get; set; }

        /// <summary>
        /// LLM model to use for evaluating simulation results.<br/>
        /// Default Value: claude-sonnet-5-5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_model")]
        public global::ElevenLabs.Llm? EvaluationModel { get; set; }

        /// <summary>
        /// LLM model for the simulated user.<br/>
        /// Default Value: claude-sonnet-5-5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulated_user_model")]
        public global::ElevenLabs.Llm? SimulatedUserModel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSimulationTestResponseModel" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="accessInfo">
        /// The access information for the requesting user on this test.
        /// </param>
        /// <param name="fromConversationMetadata">
        /// Metadata of a conversation this test was created from (if applicable).
        /// </param>
        /// <param name="dynamicVariables">
        /// Dynamic variables to replace in the agent config during testing
        /// </param>
        /// <param name="chatHistory"></param>
        /// <param name="conversationInitiationSource">
        /// Simulate the test as if the conversation originated from this channel.
        /// </param>
        /// <param name="environment">
        /// The environment to resolve environment-specific variable values against when running this test (URL, headers, auth connections). If not provided, defaults to 'production'. For simulation tests, simulation_environment takes precedence when set.
        /// </param>
        /// <param name="type">
        /// Default Value: simulation
        /// </param>
        /// <param name="successConditions">
        /// List of prompts that evaluate whether the simulation was successful. If provided, all criteria are evaluated and merged into a final result. Capped at the maximum number of evaluation criteria.
        /// </param>
        /// <param name="simulationScenario">
        /// Description of the simulation scenario and user persona for simulation tests.
        /// </param>
        /// <param name="simulationMaxTurns">
        /// Maximum number of conversation turns for simulation tests.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="simulationEnvironment">
        /// The environment to use when running this simulation test. If not provided, defaults to 'production'.
        /// </param>
        /// <param name="toolMockConfig">
        /// Configuration for which tools to mock and fallback behavior.
        /// </param>
        /// <param name="toolMockOverrides">
        /// Test-specific response mocks, keyed by tool ID. Applied ahead of the tool's shared mocks and only within this test. Only take effect for tools that are mocked (see tool_mock_config). For the escalate tool ('__system_escalate'), a mock's is_error picks the outcome (false: the conversation is handed over and ends, true: the escalation fails and the rule's on_failure applies), its mock_result is ignored, and an escalation no mock matches fails. Mocking escalate requires conversation_initiation_source.
        /// </param>
        /// <param name="evaluationModel">
        /// LLM model to use for evaluating simulation results.<br/>
        /// Default Value: claude-sonnet-5-5
        /// </param>
        /// <param name="simulatedUserModel">
        /// LLM model for the simulated user.<br/>
        /// Default Value: claude-sonnet-5-5
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetSimulationTestResponseModel(
            string id,
            string name,
            global::ElevenLabs.ResourceAccessInfo? accessInfo,
            global::ElevenLabs.TestFromConversationMetadataOutput? fromConversationMetadata,
            object? dynamicVariables,
            global::System.Collections.Generic.IList<global::ElevenLabs.ConversationHistoryTranscriptCommonModelOutput>? chatHistory,
            global::ElevenLabs.ConversationInitiationSource? conversationInitiationSource,
            string? environment,
            string? type,
            global::System.Collections.Generic.IList<string>? successConditions,
            string? simulationScenario,
            int? simulationMaxTurns,
            string? simulationEnvironment,
            global::ElevenLabs.SimulationToolMockBehaviorConfig? toolMockConfig,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::ElevenLabs.ToolResponseMockConfigOutput>>? toolMockOverrides,
            global::ElevenLabs.Llm? evaluationModel,
            global::ElevenLabs.Llm? simulatedUserModel)
        {
            this.AccessInfo = accessInfo;
            this.FromConversationMetadata = fromConversationMetadata;
            this.DynamicVariables = dynamicVariables;
            this.ChatHistory = chatHistory;
            this.ConversationInitiationSource = conversationInitiationSource;
            this.Environment = environment;
            this.Type = type;
            this.SuccessConditions = successConditions;
            this.SimulationScenario = simulationScenario;
            this.SimulationMaxTurns = simulationMaxTurns;
            this.SimulationEnvironment = simulationEnvironment;
            this.ToolMockConfig = toolMockConfig;
            this.ToolMockOverrides = toolMockOverrides;
            this.EvaluationModel = evaluationModel;
            this.SimulatedUserModel = simulatedUserModel;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSimulationTestResponseModel" /> class.
        /// </summary>
        public GetSimulationTestResponseModel()
        {
        }

    }
}