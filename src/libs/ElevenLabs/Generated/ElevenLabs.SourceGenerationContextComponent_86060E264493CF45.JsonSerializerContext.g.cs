
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_86060E264493CF45
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_103F340F74F6AEA2.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_1B4DB0424E9C35CF.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_27EEE24832FB38F0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_3B1143ACAB3E0488.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_46D34E8659EA4551.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_73FD102351A5634C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_77CEBE412B40A05C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_7CA8A467CD71800E.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_8AA7BD237B72004A.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A7FBB288F1042722.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_CC197E9BFE9589EB.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D8F46CE7E7427477.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_E7F0E3FB8E9F3AE9.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_ED9F41F85FF3A435.MetadataScope,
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
                if (type == typeof(global::ElevenLabs.PermittedPromptAgentAPIModel))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0199.Create_PermittedPromptAgentAPIModel(options);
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