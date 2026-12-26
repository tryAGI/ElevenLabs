
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_0C52175E000C615C
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_36B7FAC7394C9560.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_8E501B3567C9960C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B305088826802EDC.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld>>(static () => new global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld>());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld>))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0246.Create_SourceGenerationContextMetadataType_0C52175E000C615C(options);
                }
                if (type == typeof(global::ElevenLabs.AnyOf<global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.PermittedWorkflowEdgeModel>, global::ElevenLabs.Withheld>?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0275.Create_SourceGenerationContextMetadataType_61D20C54961AF25F(options);
                }
                global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? additional = null;
                ResolveAdditionalTypeInfo(type, options, ref additional);
                return additional;
            }

            static partial void ResolveAdditionalTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options,
                ref global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? result);
        }

    }
}