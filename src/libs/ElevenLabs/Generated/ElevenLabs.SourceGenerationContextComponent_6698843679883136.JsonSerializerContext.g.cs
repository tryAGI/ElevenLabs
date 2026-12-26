
#nullable enable
namespace ElevenLabs
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_6698843679883136
    {

        internal static readonly global::ElevenLabs.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::ElevenLabs.SourceGenerationContextMetadataScope>[] {
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::ElevenLabs.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEnum(typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType), static () => new global::ElevenLabs.JsonConverters.PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorTypeJsonConverter());
            collector.AddEnum(typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType?), static () => new global::ElevenLabs.JsonConverters.PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorTypeNullableJsonConverter());
            collector.AddEager<global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter>(static () => new global::ElevenLabs.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0204.Create_PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType2(options);
                }
                if (type == typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType?))
                {
                    return global::ElevenLabs.SourceGenerationContextMetadata0FactoryBatch0159.Create_NullablePermittedWorkflowPhoneNumberNodeModelCustomSipHeadersVariant1ItemDiscriminatorType2(options);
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