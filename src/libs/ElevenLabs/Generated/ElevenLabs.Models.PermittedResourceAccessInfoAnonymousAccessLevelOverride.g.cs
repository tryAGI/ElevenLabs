
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedResourceAccessInfoAnonymousAccessLevelOverride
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
    public static class PermittedResourceAccessInfoAnonymousAccessLevelOverrideExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedResourceAccessInfoAnonymousAccessLevelOverride value)
        {
            return value switch
            {
                PermittedResourceAccessInfoAnonymousAccessLevelOverride.Admin => "admin",
                PermittedResourceAccessInfoAnonymousAccessLevelOverride.Commenter => "commenter",
                PermittedResourceAccessInfoAnonymousAccessLevelOverride.Editor => "editor",
                PermittedResourceAccessInfoAnonymousAccessLevelOverride.Viewer => "viewer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedResourceAccessInfoAnonymousAccessLevelOverride? ToEnum(string value)
        {
            return value switch
            {
                "admin" => PermittedResourceAccessInfoAnonymousAccessLevelOverride.Admin,
                "commenter" => PermittedResourceAccessInfoAnonymousAccessLevelOverride.Commenter,
                "editor" => PermittedResourceAccessInfoAnonymousAccessLevelOverride.Editor,
                "viewer" => PermittedResourceAccessInfoAnonymousAccessLevelOverride.Viewer,
                _ => null,
            };
        }
    }
}