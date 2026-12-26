
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_CEDAA5A11659AB51
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_16934B21DC66B766.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_388B7D0F1C5F9373.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_48A56B3514544588.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_6B4D216E3B772D05.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_85721759F42AB0AF.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.TransferDestinationVariant13JsonConverter>(static () => new global::ElevenLabs.JsonConverters.TransferDestinationVariant13JsonConverter());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.TransferDestinationVariant13))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0351.Create_TransferDestinationVariant132(options);
                }
                if (type == typeof(global::ElevenLabs.TransferDestinationVariant13?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0178.Create_NullableTransferDestinationVariant132(options);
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