
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateAuthConnectionResponseDiscriminatorAuthType
    {
        /// <summary>
        ///
        /// </summary>
        ApiIntegrationOauth2AuthCode,
        /// <summary>
        ///
        /// </summary>
        ApiIntegrationOauth2CustomApp,
        /// <summary>
        ///
        /// </summary>
        BasicAuth,
        /// <summary>
        ///
        /// </summary>
        BearerAuth,
        /// <summary>
        ///
        /// </summary>
        CustomHeaderAuth,
        /// <summary>
        ///
        /// </summary>
        Mtls,
        /// <summary>
        ///
        /// </summary>
        Oauth2ClientCredentials,
        /// <summary>
        ///
        /// </summary>
        Oauth2Jwt,
        /// <summary>
        ///
        /// </summary>
        Oauth2PasswordGrant,
        /// <summary>
        ///
        /// </summary>
        PrivateKeyJwt,
        /// <summary>
        ///
        /// </summary>
        RefreshTokenAuth,
        /// <summary>
        ///
        /// </summary>
        SlackBotAuth,
        /// <summary>
        ///
        /// </summary>
        UrlSecret,
        /// <summary>
        ///
        /// </summary>
        WhatsappAuth,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateAuthConnectionResponseDiscriminatorAuthTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateAuthConnectionResponseDiscriminatorAuthType value)
        {
            return value switch
            {
                UpdateAuthConnectionResponseDiscriminatorAuthType.ApiIntegrationOauth2AuthCode => "api_integration_oauth2_auth_code",
                UpdateAuthConnectionResponseDiscriminatorAuthType.ApiIntegrationOauth2CustomApp => "api_integration_oauth2_custom_app",
                UpdateAuthConnectionResponseDiscriminatorAuthType.BasicAuth => "basic_auth",
                UpdateAuthConnectionResponseDiscriminatorAuthType.BearerAuth => "bearer_auth",
                UpdateAuthConnectionResponseDiscriminatorAuthType.CustomHeaderAuth => "custom_header_auth",
                UpdateAuthConnectionResponseDiscriminatorAuthType.Mtls => "mtls",
                UpdateAuthConnectionResponseDiscriminatorAuthType.Oauth2ClientCredentials => "oauth2_client_credentials",
                UpdateAuthConnectionResponseDiscriminatorAuthType.Oauth2Jwt => "oauth2_jwt",
                UpdateAuthConnectionResponseDiscriminatorAuthType.Oauth2PasswordGrant => "oauth2_password_grant",
                UpdateAuthConnectionResponseDiscriminatorAuthType.PrivateKeyJwt => "private_key_jwt",
                UpdateAuthConnectionResponseDiscriminatorAuthType.RefreshTokenAuth => "refresh_token_auth",
                UpdateAuthConnectionResponseDiscriminatorAuthType.SlackBotAuth => "slack_bot_auth",
                UpdateAuthConnectionResponseDiscriminatorAuthType.UrlSecret => "url_secret",
                UpdateAuthConnectionResponseDiscriminatorAuthType.WhatsappAuth => "whatsapp_auth",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateAuthConnectionResponseDiscriminatorAuthType? ToEnum(string value)
        {
            return value switch
            {
                "api_integration_oauth2_auth_code" => UpdateAuthConnectionResponseDiscriminatorAuthType.ApiIntegrationOauth2AuthCode,
                "api_integration_oauth2_custom_app" => UpdateAuthConnectionResponseDiscriminatorAuthType.ApiIntegrationOauth2CustomApp,
                "basic_auth" => UpdateAuthConnectionResponseDiscriminatorAuthType.BasicAuth,
                "bearer_auth" => UpdateAuthConnectionResponseDiscriminatorAuthType.BearerAuth,
                "custom_header_auth" => UpdateAuthConnectionResponseDiscriminatorAuthType.CustomHeaderAuth,
                "mtls" => UpdateAuthConnectionResponseDiscriminatorAuthType.Mtls,
                "oauth2_client_credentials" => UpdateAuthConnectionResponseDiscriminatorAuthType.Oauth2ClientCredentials,
                "oauth2_jwt" => UpdateAuthConnectionResponseDiscriminatorAuthType.Oauth2Jwt,
                "oauth2_password_grant" => UpdateAuthConnectionResponseDiscriminatorAuthType.Oauth2PasswordGrant,
                "private_key_jwt" => UpdateAuthConnectionResponseDiscriminatorAuthType.PrivateKeyJwt,
                "refresh_token_auth" => UpdateAuthConnectionResponseDiscriminatorAuthType.RefreshTokenAuth,
                "slack_bot_auth" => UpdateAuthConnectionResponseDiscriminatorAuthType.SlackBotAuth,
                "url_secret" => UpdateAuthConnectionResponseDiscriminatorAuthType.UrlSecret,
                "whatsapp_auth" => UpdateAuthConnectionResponseDiscriminatorAuthType.WhatsappAuth,
                _ => null,
            };
        }
    }
}