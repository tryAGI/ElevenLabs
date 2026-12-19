
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopySubjectItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Placeholder,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResellerWelcomeCopySubjectItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopySubjectItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopySubjectItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopySubjectItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopySubjectItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopySubjectItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopySubjectItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}