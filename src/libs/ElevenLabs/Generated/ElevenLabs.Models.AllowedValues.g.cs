
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AllowedValues
    {
        /// <summary>
        /// Name of a dynamic variable that must resolve to a single permitted value, e.g. "ws_alpha", or a JSON array of permitted values, e.g. ["ws_alpha", "ws_beta"]. System variables work only if they resolve to a value or a list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variable")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DynamicVariable { get; set; }

        /// <summary>
        /// If true, the guard applies only when the dynamic variable is set; when it is missing, the LLM-provided value is accepted. If false, a missing variable rejects the call.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_if_missing")]
        public bool? SkipIfMissing { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedValues" /> class.
        /// </summary>
        /// <param name="dynamicVariable">
        /// Name of a dynamic variable that must resolve to a single permitted value, e.g. "ws_alpha", or a JSON array of permitted values, e.g. ["ws_alpha", "ws_beta"]. System variables work only if they resolve to a value or a list.
        /// </param>
        /// <param name="skipIfMissing">
        /// If true, the guard applies only when the dynamic variable is set; when it is missing, the LLM-provided value is accepted. If false, a missing variable rejects the call.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AllowedValues(
            string dynamicVariable,
            bool? skipIfMissing)
        {
            this.DynamicVariable = dynamicVariable ?? throw new global::System.ArgumentNullException(nameof(dynamicVariable));
            this.SkipIfMissing = skipIfMissing;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedValues" /> class.
        /// </summary>
        public AllowedValues()
        {
        }

    }
}