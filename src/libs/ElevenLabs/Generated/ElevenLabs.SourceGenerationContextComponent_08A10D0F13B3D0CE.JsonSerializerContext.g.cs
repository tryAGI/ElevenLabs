
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_08A10D0F13B3D0CE
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_061BB15EDBE23D52.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_17F377DBF8143BE0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_1F77B268FE76C4A5.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_277530A95421AEE8.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_27EEE24832FB38F0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_2E5021360C2C911F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_42A6E81C07B1E5B1.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_43A0D55AD3A07B75.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_46CFD68765255C97.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_474BE9CDE67BD0F3.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_641D2F280C47DCEF.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_660C367C82A32F3F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_72C7D0C9692E9117.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_73C39D22DA4BA85D.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_7FD59F7FE0280286.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_88126C40ABBE6117.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_95633E96262A66BE.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A7AFED2DC4594A1B.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B305088826802EDC.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B760F44FA5965C24.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_E9CA5A0A2EEAD80F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_FE4E7A179773B3F9.MetadataScope,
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
                if (type == typeof(global::ElevenLabs.PermittedAgentPlatformSettingsResponseModel))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0195.Create_PermittedAgentPlatformSettingsResponseModel(options);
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