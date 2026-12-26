
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Expression,
        /// <summary>
        ///
        /// </summary>
        Llm,
        /// <summary>
        ///
        /// </summary>
        Result,
        /// <summary>
        ///
        /// </summary>
        Unconditional,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Expression => "expression",
                PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Llm => "llm",
                PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Result => "result",
                PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Unconditional => "unconditional",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "expression" => PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Expression,
                "llm" => PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Llm,
                "result" => PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Result,
                "unconditional" => PermittedWorkflowEdgeModelForwardConditionVariant1DiscriminatorType.Unconditional,
                _ => null,
            };
        }
    }
}