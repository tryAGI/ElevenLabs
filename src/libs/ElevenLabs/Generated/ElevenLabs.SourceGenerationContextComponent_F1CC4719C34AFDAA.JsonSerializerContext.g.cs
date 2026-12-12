
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_F1CC4719C34AFDAA
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_895BF9EDA5D4B6B3.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_9654316E550C9E82.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A448F9D611EAEF00.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D119D61AD3DD11BC.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData>>(static () => new global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData>());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.AnyOf<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData>))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0282.Create_SourceGenerationContextMetadataType_F1CC4719C34AFDAA(options);
                }
                if (type == typeof(global::ElevenLabs.AnyOf<global::ElevenLabs.MCPToolCallClientEventLoadingData, global::ElevenLabs.MCPToolCallClientEventAwaitingApprovalData, global::ElevenLabs.MCPToolCallClientEventSuccessData, global::ElevenLabs.MCPToolCallClientEventFailureData>?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0248.Create_SourceGenerationContextMetadataType_6E8970688C62972A(options);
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