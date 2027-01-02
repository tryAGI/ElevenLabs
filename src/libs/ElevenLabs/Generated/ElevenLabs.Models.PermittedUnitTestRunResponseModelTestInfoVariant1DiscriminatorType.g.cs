
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Llm,
        /// <summary>
        ///
        /// </summary>
        Simulation,
        /// <summary>
        ///
        /// </summary>
        Tool,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType value)
        {
            return value switch
            {
                PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType.Llm => "llm",
                PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType.Simulation => "simulation",
                PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "llm" => PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType.Llm,
                "simulation" => PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType.Simulation,
                "tool" => PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType.Tool,
                _ => null,
            };
        }
    }
}