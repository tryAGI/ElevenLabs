
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedAgentWorkflowResponseModelNodesDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        End,
        /// <summary>
        ///
        /// </summary>
        OverrideAgent,
        /// <summary>
        ///
        /// </summary>
        PhoneNumber,
        /// <summary>
        ///
        /// </summary>
        Say,
        /// <summary>
        ///
        /// </summary>
        StandaloneAgent,
        /// <summary>
        ///
        /// </summary>
        Start,
        /// <summary>
        ///
        /// </summary>
        StartProcedure,
        /// <summary>
        ///
        /// </summary>
        Tool,
        /// <summary>
        ///
        /// </summary>
        UpdateState,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedAgentWorkflowResponseModelNodesDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedAgentWorkflowResponseModelNodesDiscriminatorType value)
        {
            return value switch
            {
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.End => "end",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.OverrideAgent => "override_agent",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.PhoneNumber => "phone_number",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Say => "say",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.StandaloneAgent => "standalone_agent",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Start => "start",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.StartProcedure => "start_procedure",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Tool => "tool",
                PermittedAgentWorkflowResponseModelNodesDiscriminatorType.UpdateState => "update_state",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedAgentWorkflowResponseModelNodesDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "end" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.End,
                "override_agent" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.OverrideAgent,
                "phone_number" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.PhoneNumber,
                "say" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Say,
                "standalone_agent" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.StandaloneAgent,
                "start" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Start,
                "start_procedure" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.StartProcedure,
                "tool" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Tool,
                "update_state" => PermittedAgentWorkflowResponseModelNodesDiscriminatorType.UpdateState,
                _ => null,
            };
        }
    }
}