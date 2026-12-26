
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApiIntegrationWebhook,
        /// <summary>
        ///
        /// </summary>
        Client,
        /// <summary>
        ///
        /// </summary>
        Mcp,
        /// <summary>
        ///
        /// </summary>
        Smb,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        Webhook,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.ApiIntegrationWebhook => "api_integration_webhook",
                PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Client => "client",
                PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Mcp => "mcp",
                PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Smb => "smb",
                PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.System => "system",
                PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_integration_webhook" => PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.ApiIntegrationWebhook,
                "client" => PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Client,
                "mcp" => PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Mcp,
                "smb" => PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Smb,
                "system" => PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.System,
                "webhook" => PermittedPromptAgentAPIModelWorkflowOverrideToolsVariant1ItemDiscriminatorType.Webhook,
                _ => null,
            };
        }
    }
}