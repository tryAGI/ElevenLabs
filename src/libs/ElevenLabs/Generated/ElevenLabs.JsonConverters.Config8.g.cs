#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace ElevenLabs.JsonConverters
{
    /// <inheritdoc />
    public class Config8JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ElevenLabs.Config8>
    {
        /// <inheritdoc />
        public override global::ElevenLabs.Config8 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::ElevenLabs.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedExotelTransferConfigDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedExotelTransferConfigDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedExotelTransferConfigDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::ElevenLabs.PermittedExotelColdBlindTransferConfig? exotelColdBlindTransfer = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedExotelTransferConfigDiscriminatorType.ExotelColdBlindTransfer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedExotelColdBlindTransferConfig), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedExotelColdBlindTransferConfig> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedExotelColdBlindTransferConfig)}");
                exotelColdBlindTransfer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedExotelWarmTransferConfig? exotelWarmTransfer = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedExotelTransferConfigDiscriminatorType.ExotelWarmTransfer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedExotelWarmTransferConfig), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedExotelWarmTransferConfig> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedExotelWarmTransferConfig)}");
                exotelWarmTransfer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::ElevenLabs.Config8(
                discriminator?.Type,
                exotelColdBlindTransfer,

                exotelWarmTransfer
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ElevenLabs.Config8 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::ElevenLabs.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsExotelColdBlindTransfer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedExotelColdBlindTransferConfig), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedExotelColdBlindTransferConfig?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedExotelColdBlindTransferConfig).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExotelColdBlindTransfer(), typeInfo);
            }
            else if (value.IsExotelWarmTransfer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedExotelWarmTransferConfig), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedExotelWarmTransferConfig?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedExotelWarmTransferConfig).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExotelWarmTransfer(), typeInfo);
            }
        }
    }
}