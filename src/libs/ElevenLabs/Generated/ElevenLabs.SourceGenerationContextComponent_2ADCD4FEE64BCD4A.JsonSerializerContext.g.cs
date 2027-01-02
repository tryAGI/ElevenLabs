
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_2ADCD4FEE64BCD4A
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                    static () => global::ElevenLabs.SourceGenerationContextComponent_2BAB5EFE1F47C8F9.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_52FAFF7EC24B624E.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_60AF85C54466A745.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_8E2C681CD32DB5CC.MetadataScope,                    static () => global::ElevenLabs.SourceGenerationContextComponent_FA4EF6D24D1A3AE1.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::ElevenLabs.JsonConverters.ForwardConditionVariant13JsonConverter>(static () => new global::ElevenLabs.JsonConverters.ForwardConditionVariant13JsonConverter());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.ForwardConditionVariant13))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0084.Create_ForwardConditionVariant132(options);
                }
                if (type == typeof(global::ElevenLabs.ForwardConditionVariant13?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0142.Create_NullableForwardConditionVariant132(options);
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