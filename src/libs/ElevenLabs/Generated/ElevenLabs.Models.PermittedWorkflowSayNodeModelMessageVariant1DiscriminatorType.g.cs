
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Literal,
        /// <summary>
        ///
        /// </summary>
        Prompt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType.Literal => "literal",
                PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType.Prompt => "prompt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "literal" => PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType.Literal,
                "prompt" => PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType.Prompt,
                _ => null,
            };
        }
    }
}