#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace ElevenLabs.JsonConverters
{
    /// <inheritdoc />
    public class WarningsItem2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ElevenLabs.WarningsItem2>
    {
        /// <inheritdoc />
        public override global::ElevenLabs.WarningsItem2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::ElevenLabs.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.DubbingLanguageResponseWarningDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.DubbingLanguageResponseWarningDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.DubbingLanguageResponseWarningDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::ElevenLabs.VoicesNotPermittedWarning? voicesNotPermitted = default;
            if (discriminator?.Type == global::ElevenLabs.DubbingLanguageResponseWarningDiscriminatorType.VoicesNotPermitted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.VoicesNotPermittedWarning), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.VoicesNotPermittedWarning> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.VoicesNotPermittedWarning)}");
                voicesNotPermitted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.LyricsNotPermittedWarning? lyricsNotPermitted = default;
            if (discriminator?.Type == global::ElevenLabs.DubbingLanguageResponseWarningDiscriminatorType.LyricsNotPermitted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.LyricsNotPermittedWarning), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.LyricsNotPermittedWarning> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.LyricsNotPermittedWarning)}");
                lyricsNotPermitted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::ElevenLabs.WarningsItem2(
                discriminator?.Type,
                voicesNotPermitted,

                lyricsNotPermitted
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ElevenLabs.WarningsItem2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::ElevenLabs.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsVoicesNotPermitted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.VoicesNotPermittedWarning), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.VoicesNotPermittedWarning?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.VoicesNotPermittedWarning).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVoicesNotPermitted(), typeInfo);
            }
            else if (value.IsLyricsNotPermitted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.LyricsNotPermittedWarning), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.LyricsNotPermittedWarning?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.LyricsNotPermittedWarning).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLyricsNotPermitted(), typeInfo);
            }
        }
    }
}