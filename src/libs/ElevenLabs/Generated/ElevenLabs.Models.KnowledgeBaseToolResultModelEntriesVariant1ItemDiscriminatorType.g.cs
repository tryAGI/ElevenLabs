
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Chunk,
        /// <summary>
        ///
        /// </summary>
        Document,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType.Chunk => "chunk",
                KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType.Document => "document",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "chunk" => KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType.Chunk,
                "document" => KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType.Document,
                _ => null,
            };
        }
    }
}