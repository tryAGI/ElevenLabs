
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedResourceAccessInfoAccessSource
    {
        /// <summary>
        ///
        /// </summary>
        Creator,
        /// <summary>
        ///
        /// </summary>
        Explicit,
        /// <summary>
        ///
        /// </summary>
        WorkspaceAdmin,
        /// <summary>
        ///
        /// </summary>
        WorkspaceDefault,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedResourceAccessInfoAccessSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedResourceAccessInfoAccessSource value)
        {
            return value switch
            {
                PermittedResourceAccessInfoAccessSource.Creator => "creator",
                PermittedResourceAccessInfoAccessSource.Explicit => "explicit",
                PermittedResourceAccessInfoAccessSource.WorkspaceAdmin => "workspace_admin",
                PermittedResourceAccessInfoAccessSource.WorkspaceDefault => "workspace_default",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedResourceAccessInfoAccessSource? ToEnum(string value)
        {
            return value switch
            {
                "creator" => PermittedResourceAccessInfoAccessSource.Creator,
                "explicit" => PermittedResourceAccessInfoAccessSource.Explicit,
                "workspace_admin" => PermittedResourceAccessInfoAccessSource.WorkspaceAdmin,
                "workspace_default" => PermittedResourceAccessInfoAccessSource.WorkspaceDefault,
                _ => null,
            };
        }
    }
}