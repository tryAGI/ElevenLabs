
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_6C55476CC27D63E0
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_163CB6FF1EAD55B0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_27EEE24832FB38F0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_3B1143ACAB3E0488.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_3C94AA1CA7F8593F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_476678038A5F466F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_4AA45187698C51CF.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_55C64C3D89A011A3.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_77CEBE412B40A05C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_C4292AD0723D89BD.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D2EC759C4703A1B1.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D8F46CE7E7427477.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.PermittedTTSConversationalConfigWorkflowOverride))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0202.Create_PermittedTTSConversationalConfigWorkflowOverride(options);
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