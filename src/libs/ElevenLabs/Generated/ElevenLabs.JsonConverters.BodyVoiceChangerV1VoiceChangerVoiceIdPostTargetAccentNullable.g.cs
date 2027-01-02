#nullable enable

namespace ElevenLabs.JsonConverters
{
    /// <inheritdoc />
    public sealed class BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccentNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent?>
    {
        /// <inheritdoc />
        public override global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccentExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccentExtensions.ToValueString(value.Value));
            }
        }
    }
}
