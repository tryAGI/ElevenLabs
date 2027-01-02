
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum IssueSearchMatchField
    {
        /// <summary>
        ///
        /// </summary>
        Comment,
        /// <summary>
        ///
        /// </summary>
        Description,
        /// <summary>
        ///
        /// </summary>
        Title,
        /// <summary>
        ///
        /// </summary>
        TurnComment,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class IssueSearchMatchFieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IssueSearchMatchField value)
        {
            return value switch
            {
                IssueSearchMatchField.Comment => "comment",
                IssueSearchMatchField.Description => "description",
                IssueSearchMatchField.Title => "title",
                IssueSearchMatchField.TurnComment => "turn_comment",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IssueSearchMatchField? ToEnum(string value)
        {
            return value switch
            {
                "comment" => IssueSearchMatchField.Comment,
                "description" => IssueSearchMatchField.Description,
                "title" => IssueSearchMatchField.Title,
                "turn_comment" => IssueSearchMatchField.TurnComment,
                _ => null,
            };
        }
    }
}