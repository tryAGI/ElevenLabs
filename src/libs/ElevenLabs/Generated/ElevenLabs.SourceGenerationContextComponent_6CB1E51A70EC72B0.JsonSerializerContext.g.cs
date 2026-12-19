
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_6CB1E51A70EC72B0
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_05BF36C073875770.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_933A6D32B7A262CE.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.DataCollectionJsonSchemaPropertyType?, global::System.Collections.Generic.IList<string>>>(static () => new global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.DataCollectionJsonSchemaPropertyType?, global::System.Collections.Generic.IList<string>>());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.AnyOf<global::ElevenLabs.DataCollectionJsonSchemaPropertyType?, global::System.Collections.Generic.IList<string>>))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0251.Create_SourceGenerationContextMetadataType_6CB1E51A70EC72B0(options);
                }
                if (type == typeof(global::ElevenLabs.AnyOf<global::ElevenLabs.DataCollectionJsonSchemaPropertyType?, global::System.Collections.Generic.List<string>>))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0241.Create_SourceGenerationContextMetadataType_468C451EF8814D97(options);
                }
                if (type == typeof(global::ElevenLabs.AnyOf<global::ElevenLabs.DataCollectionJsonSchemaPropertyType?, global::System.Collections.Generic.IList<string>>?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0250.Create_SourceGenerationContextMetadataType_69216D78AF72AE73(options);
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