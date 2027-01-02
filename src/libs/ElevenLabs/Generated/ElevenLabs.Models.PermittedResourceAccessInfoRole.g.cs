
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The role of the user making the request
    /// </summary>
    public enum PermittedResourceAccessInfoRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Commenter,
        /// <summary>
        ///
        /// </summary>
        Editor,
        /// <summary>
        ///
        /// </summary>
        Viewer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedResourceAccessInfoRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedResourceAccessInfoRole value)
        {
            return value switch
            {
                PermittedResourceAccessInfoRole.Admin => "admin",
                PermittedResourceAccessInfoRole.Commenter => "commenter",
                PermittedResourceAccessInfoRole.Editor => "editor",
                PermittedResourceAccessInfoRole.Viewer => "viewer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedResourceAccessInfoRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => PermittedResourceAccessInfoRole.Admin,
                "commenter" => PermittedResourceAccessInfoRole.Commenter,
                "editor" => PermittedResourceAccessInfoRole.Editor,
                "viewer" => PermittedResourceAccessInfoRole.Viewer,
                _ => null,
            };
        }
    }
}