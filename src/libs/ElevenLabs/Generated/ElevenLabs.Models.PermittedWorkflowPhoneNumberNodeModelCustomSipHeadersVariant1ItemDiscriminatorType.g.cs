
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType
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
    public static class PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic => "dynamic",
                PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "dynamic" => PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType.Dynamic,
                "static" => PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType.Static,
                _ => null,
            };
        }
    }
}