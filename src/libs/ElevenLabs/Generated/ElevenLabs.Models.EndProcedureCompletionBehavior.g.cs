
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Default Value: continue
    /// </summary>
    public enum EndProcedureCompletionBehavior
    {
        /// <summary>
        ///
        /// </summary>
        Continue,
        /// <summary>
        ///
        /// </summary>
        EndTurn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EndProcedureCompletionBehaviorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EndProcedureCompletionBehavior value)
        {
            return value switch
            {
                EndProcedureCompletionBehavior.Continue => "continue",
                EndProcedureCompletionBehavior.EndTurn => "end_turn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EndProcedureCompletionBehavior? ToEnum(string value)
        {
            return value switch
            {
                "continue" => EndProcedureCompletionBehavior.Continue,
                "end_turn" => EndProcedureCompletionBehavior.EndTurn,
                _ => null,
            };
        }
    }
}