#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace ElevenLabs.JsonConverters
{
    /// <inheritdoc />
    public class NodesVariant1JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ElevenLabs.NodesVariant1>
    {
        /// <inheritdoc />
        public override global::ElevenLabs.NodesVariant1 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::ElevenLabs.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::ElevenLabs.PermittedWorkflowStartNodeModel? start = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Start)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowStartNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowStartNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowStartNodeModel)}");
                start = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowEndNodeModel? end = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.End)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowEndNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowEndNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowEndNodeModel)}");
                end = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? phoneNumber = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.PhoneNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel)}");
                phoneNumber = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? overrideAgent = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.OverrideAgent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel)}");
                overrideAgent = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? standaloneAgent = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.StandaloneAgent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel)}");
                standaloneAgent = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowSayNodeModel? say = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Say)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowSayNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowSayNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowSayNodeModel)}");
                say = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowToolNodeModel? tool = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.Tool)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowToolNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowToolNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowToolNodeModel)}");
                tool = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? updateState = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.UpdateState)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel)}");
                updateState = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? startProcedure = default;
            if (discriminator?.Type == global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType.StartProcedure)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel)}");
                startProcedure = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::ElevenLabs.NodesVariant1(
                discriminator?.Type,
                start,

                end,

                phoneNumber,

                overrideAgent,

                standaloneAgent,

                say,

                tool,

                updateState,

                startProcedure
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ElevenLabs.NodesVariant1 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::ElevenLabs.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsStart)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowStartNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowStartNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowStartNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickStart(), typeInfo);
            }
            else if (value.IsEnd)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowEndNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowEndNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowEndNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEnd(), typeInfo);
            }
            else if (value.IsPhoneNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPhoneNumber(), typeInfo);
            }
            else if (value.IsOverrideAgent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOverrideAgent(), typeInfo);
            }
            else if (value.IsStandaloneAgent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickStandaloneAgent(), typeInfo);
            }
            else if (value.IsSay)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowSayNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowSayNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowSayNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSay(), typeInfo);
            }
            else if (value.IsTool)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowToolNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowToolNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowToolNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTool(), typeInfo);
            }
            else if (value.IsUpdateState)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUpdateState(), typeInfo);
            }
            else if (value.IsStartProcedure)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickStartProcedure(), typeInfo);
            }
        }
    }
}