#nullable enable

namespace ElevenLabs.JsonConverters
{
    /// <inheritdoc />
    public sealed class PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreferenceNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference?>
    {
        /// <inheritdoc />
        public override global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference? Read(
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
                        return global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreferenceExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreferenceExtensions.ToValueString(value.Value));
            }
        }
    }
}
