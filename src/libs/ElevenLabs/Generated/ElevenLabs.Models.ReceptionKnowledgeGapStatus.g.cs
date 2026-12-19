
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum ReceptionKnowledgeGapStatus
    {
        /// <summary>
        ///
        /// </summary>
        Answered,
        /// <summary>
        ///
        /// </summary>
        Dismissed,
        /// <summary>
        ///
        /// </summary>
        Open,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionKnowledgeGapStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionKnowledgeGapStatus value)
        {
            return value switch
            {
                ReceptionKnowledgeGapStatus.Answered => "answered",
                ReceptionKnowledgeGapStatus.Dismissed => "dismissed",
                ReceptionKnowledgeGapStatus.Open => "open",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionKnowledgeGapStatus? ToEnum(string value)
        {
            return value switch
            {
                "answered" => ReceptionKnowledgeGapStatus.Answered,
                "dismissed" => ReceptionKnowledgeGapStatus.Dismissed,
                "open" => ReceptionKnowledgeGapStatus.Open,
                _ => null,
            };
        }
    }
}