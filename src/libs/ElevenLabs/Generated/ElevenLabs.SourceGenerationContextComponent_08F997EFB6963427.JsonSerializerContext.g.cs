
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_08F997EFB6963427
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_0AEC998CEF662B9A.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_4199395C1A8C9418.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_5C7920B5FC883247.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_716404F477D9BFC7.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_9B672E775FAE71E6.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A90CB16BF3D3B36D.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B40793851A3FD194.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_C39C69A2A98228D5.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_DA1D37B0AB470F3A.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_DC4D28632EB478E0.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.NodesVariant1JsonConverter>(static () => new global::ElevenLabs.JsonConverters.NodesVariant1JsonConverter());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.NodesVariant1))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0120.Create_NodesVariant12(options);
                }
                if (type == typeof(global::ElevenLabs.NodesVariant1?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0155.Create_NullableNodesVariant12(options);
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