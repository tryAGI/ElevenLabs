
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Dynamic,
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType.Dynamic => "dynamic",
                PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType.Dynamic,
                "static" => PermittedWorkflowPhoneNumberNodeModelPostDialDigitsVariant1DiscriminatorType.Static,
                _ => null,
            };
        }
    }
}