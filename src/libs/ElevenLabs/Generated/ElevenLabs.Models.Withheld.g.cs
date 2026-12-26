
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Stands in for a value the caller is not permitted to view.
    /// </summary>
    public sealed partial class Withheld
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>true</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("withheld")]
        public bool Withheld1 { get; set; } = true;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Withheld" /> class.
        /// </summary>
        /// <param name="withheld1"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Withheld(
            bool withheld1 = true)
        {
            this.Withheld1 = withheld1;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Withheld" /> class.
        /// </summary>
        public Withheld()
        {
        }

    }
}