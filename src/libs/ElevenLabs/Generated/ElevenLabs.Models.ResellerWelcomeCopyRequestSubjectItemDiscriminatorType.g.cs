
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ResellerWelcomeCopyRequestSubjectItemDiscriminatorType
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
    public static class ResellerWelcomeCopyRequestSubjectItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResellerWelcomeCopyRequestSubjectItemDiscriminatorType value)
        {
            return value switch
            {
                ResellerWelcomeCopyRequestSubjectItemDiscriminatorType.Placeholder => "placeholder",
                ResellerWelcomeCopyRequestSubjectItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResellerWelcomeCopyRequestSubjectItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "placeholder" => ResellerWelcomeCopyRequestSubjectItemDiscriminatorType.Placeholder,
                "text" => ResellerWelcomeCopyRequestSubjectItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}