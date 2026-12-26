
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType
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
    public static class PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Expression => "expression",
                PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Llm => "llm",
                PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Result => "result",
                PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Unconditional => "unconditional",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "expression" => PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Expression,
                "llm" => PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Llm,
                "result" => PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Result,
                "unconditional" => PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType.Unconditional,
                _ => null,
            };
        }
    }
}