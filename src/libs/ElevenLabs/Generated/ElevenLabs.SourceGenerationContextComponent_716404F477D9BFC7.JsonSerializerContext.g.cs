
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_716404F477D9BFC7
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_10E0B2B3E9B7329C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_175D45F3964FE02D.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_27EEE24832FB38F0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_473287F8298DBA71.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_504FC351B6D82A22.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_588A51A83978A778.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_77CEBE412B40A05C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A40660D0B400FCB9.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_BBF464D7B7549194.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_CC197E9BFE9589EB.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_FC9FE8E089B61004.MetadataScope,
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
                if (type == typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0204.Create_PermittedWorkflowPhoneNumberNodeModel(options);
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