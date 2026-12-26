
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_B2CE3827A328DA62
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_31F9072A62B45B18.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_38A82D185D2E4A78.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_64E23A79B2E9B7EF.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A142BBC05725AF8F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_C085CEDE2123E5EF.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_C3B9863D5E022BE0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_C444BF8284A2A26D.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.ToolsVariant1Item4JsonConverter>(static () => new global::ElevenLabs.JsonConverters.ToolsVariant1Item4JsonConverter());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.ToolsVariant1Item4))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0349.Create_ToolsVariant1Item42(options);
                }
                if (type == typeof(global::ElevenLabs.ToolsVariant1Item4?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0177.Create_NullableToolsVariant1Item42(options);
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