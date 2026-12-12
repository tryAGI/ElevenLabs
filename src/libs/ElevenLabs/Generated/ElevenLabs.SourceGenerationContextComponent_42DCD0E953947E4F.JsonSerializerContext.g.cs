
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_42DCD0E953947E4F
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_05BF36C073875770.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_381AA57C1DB15342.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_453374989FF51DFC.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_473287F8298DBA71.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_4AE6DE11006F6D69.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_520EE940EB937754.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_60156F709F05E9F5.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_64915D031F76588C.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_6DA88C34BA124C41.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_7DD866F4BF1D8532.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_9766568ABE133D62.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A3776B1BC20BF0A7.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_A47A5C006B6DA947.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_B760F44FA5965C24.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_BE21BC8128F2FACB.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D6EDC6D4C8DBDEFB.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D91E4603DF4625BC.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_D9B6EB76E1C5D892.MetadataScope,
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
                if (type == typeof(global::ElevenLabs.WidgetConfigResponseModel))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0330.Create_WidgetConfigResponseModel(options);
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