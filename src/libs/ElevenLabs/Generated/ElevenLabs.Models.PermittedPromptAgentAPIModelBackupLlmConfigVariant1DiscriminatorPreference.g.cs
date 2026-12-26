
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference
    {
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Override,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreferenceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference value)
        {
            return value switch
            {
                PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference.Default => "default",
                PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference.Disabled => "disabled",
                PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference.Override => "override",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference? ToEnum(string value)
        {
            return value switch
            {
                "default" => PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference.Default,
                "disabled" => PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference.Disabled,
                "override" => PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference.Override,
                _ => null,
            };
        }
    }
}