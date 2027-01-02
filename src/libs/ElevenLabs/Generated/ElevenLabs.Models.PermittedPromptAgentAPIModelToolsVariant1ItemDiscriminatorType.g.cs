
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType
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
    public static class PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.ApiIntegrationWebhook => "api_integration_webhook",
                PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Client => "client",
                PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Mcp => "mcp",
                PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Smb => "smb",
                PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.System => "system",
                PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_integration_webhook" => PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.ApiIntegrationWebhook,
                "client" => PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Client,
                "mcp" => PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Mcp,
                "smb" => PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Smb,
                "system" => PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.System,
                "webhook" => PermittedPromptAgentAPIModelToolsVariant1ItemDiscriminatorType.Webhook,
                _ => null,
            };
        }
    }
}