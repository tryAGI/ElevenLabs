
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_07839EE585F9B044
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_3796D4EBBAFFD87B.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_426146F5800C933E.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_435F46A0F3C07661.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_47ACCEC285C08C6F.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_85C99F08CBD62F7A.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_BE96AEA4154279B0.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_CE3280F0AC149028.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_ECAE2161BDBF5B18.MetadataScope,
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
                if (type == typeof(global::ElevenLabs.ResellerWelcomeCopyRequest))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0206.Create_ResellerWelcomeCopyRequest(options);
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