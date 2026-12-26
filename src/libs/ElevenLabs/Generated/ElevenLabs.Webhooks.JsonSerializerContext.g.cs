
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    public sealed partial class WebhooksSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {

        internal static global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope => ScopeHolder.Value;
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => MetadataScope;
        private static class ScopeHolder
        {
            internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope Value = new(
                null,
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_A92A2C5A9038686B.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B5B8ADCE85F9177F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A05A78A372F28723.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_6BCF2AA27DC97578.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_473287F8298DBA71.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_2958D416D08AA5A4.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_BB79FB6DCF610846.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_F383A8BC68E59176.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D01A3C800E0E6560.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_9C3D408C448F677C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_860E9CA2CB09E163.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_9A3B08EF32664403.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_FC0ACBA26C044EC8.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_4EC437A881ECA00C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_6EB03099EE9966AB.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_6DA88C34BA124C41.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B760F44FA5965C24.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_50CC0B4D721E025B.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_6C585D79FE0383D3.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_362A7BC0DFFBFA23.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B38431287205BC77.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_83D87605BC311FFA.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_8AA4350522213164.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_02A77D84005D703B.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B7DDABA77850079D.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_273751791D57F8F0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_34FB7B48919AD9AF.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_2973CE023D2EAE58.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_0CA020F93E215E1C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_F81571C234E69F0E.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_48F726FD0E7B2DF4.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_05BF36C073875770.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_27A9369E08A45F6F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_39979AD2522E700C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_7AFAB48AE5D6EF7C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_5A8AEDF0EACBE024.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_CE1CF008CB06510F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_AD84D481C711AD35.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_355D098C51CE1C0E.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_0A252ABAAC7FD47A.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_E3FC4B6235B14E0F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_8FF08948C1A3E31F.MetadataScope,
                }, null);
        }
        private static class DefaultHolder
        {
            internal static readonly global::System.Text.Json.JsonSerializerOptions Options = MetadataScope.CreateOptions();
            internal static readonly WebhooksSourceGenerationContext Instance = new(Options);
        }
        /// <summary>The default context for this scope.</summary>
        public static WebhooksSourceGenerationContext Default => DefaultHolder.Instance;
        private WebhooksSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options) : base(options) { }
        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultHolder.Options;
        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type) =>
            MetadataScope.GetTypeInfo(type, Options);

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

    }
}