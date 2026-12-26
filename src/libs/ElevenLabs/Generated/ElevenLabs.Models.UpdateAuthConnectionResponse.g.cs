#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// The type of auth connection config
    /// </summary>
    public readonly partial struct UpdateAuthConnectionResponse : global::System.IEquatable<UpdateAuthConnectionResponse>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateAuthConnectionResponseDiscriminatorAuthType? AuthType { get; }

        /// <summary>
        /// Response model for oauth2 client creds
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OAuth2ClientCredsResponse? Oauth2ClientCredentials { get; init; }
#else
        public global::ElevenLabs.OAuth2ClientCredsResponse? Oauth2ClientCredentials { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2ClientCredentials))]
#endif
        public bool IsOauth2ClientCredentials => Oauth2ClientCredentials != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2ClientCredentials(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OAuth2ClientCredsResponse? value)
        {
            value = Oauth2ClientCredentials;
            return IsOauth2ClientCredentials;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OAuth2ClientCredsResponse PickOauth2ClientCredentials() => Oauth2ClientCredentials is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2ClientCredentials' but the value was {ToString()}.");

        /// <summary>
        /// Response model for OAuth2 refresh-token-grant auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.RefreshTokenAuthResponse? RefreshTokenAuth { get; init; }
#else
        public global::ElevenLabs.RefreshTokenAuthResponse? RefreshTokenAuth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RefreshTokenAuth))]
#endif
        public bool IsRefreshTokenAuth => RefreshTokenAuth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRefreshTokenAuth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.RefreshTokenAuthResponse? value)
        {
            value = RefreshTokenAuth;
            return IsRefreshTokenAuth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.RefreshTokenAuthResponse PickRefreshTokenAuth() => RefreshTokenAuth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RefreshTokenAuth' but the value was {ToString()}.");

        /// <summary>
        /// Response model for integration-managed OAuth2 password-grant auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OAuth2PasswordGrantResponse? Oauth2PasswordGrant { get; init; }
#else
        public global::ElevenLabs.OAuth2PasswordGrantResponse? Oauth2PasswordGrant { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2PasswordGrant))]
#endif
        public bool IsOauth2PasswordGrant => Oauth2PasswordGrant != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2PasswordGrant(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OAuth2PasswordGrantResponse? value)
        {
            value = Oauth2PasswordGrant;
            return IsOauth2PasswordGrant;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OAuth2PasswordGrantResponse PickOauth2PasswordGrant() => Oauth2PasswordGrant is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2PasswordGrant' but the value was {ToString()}.");

        /// <summary>
        /// Response model for basic auth
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BasicAuthResponse? BasicAuth { get; init; }
#else
        public global::ElevenLabs.BasicAuthResponse? BasicAuth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BasicAuth))]
#endif
        public bool IsBasicAuth => BasicAuth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBasicAuth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BasicAuthResponse? value)
        {
            value = BasicAuth;
            return IsBasicAuth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BasicAuthResponse PickBasicAuth() => BasicAuth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BasicAuth' but the value was {ToString()}.");

        /// <summary>
        /// Response model for bearer auth
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BearerAuthResponse? BearerAuth { get; init; }
#else
        public global::ElevenLabs.BearerAuthResponse? BearerAuth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BearerAuth))]
#endif
        public bool IsBearerAuth => BearerAuth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBearerAuth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BearerAuthResponse? value)
        {
            value = BearerAuth;
            return IsBearerAuth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BearerAuthResponse PickBearerAuth() => BearerAuth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BearerAuth' but the value was {ToString()}.");

        /// <summary>
        /// Response model for OAuth2 JWT auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.OAuth2JWTResponse? Oauth2Jwt { get; init; }
#else
        public global::ElevenLabs.OAuth2JWTResponse? Oauth2Jwt { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2Jwt))]
#endif
        public bool IsOauth2Jwt => Oauth2Jwt != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2Jwt(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.OAuth2JWTResponse? value)
        {
            value = Oauth2Jwt;
            return IsOauth2Jwt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.OAuth2JWTResponse PickOauth2Jwt() => Oauth2Jwt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2Jwt' but the value was {ToString()}.");

        /// <summary>
        /// Response model for Private Key JWT auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PrivateKeyJWTResponse? PrivateKeyJwt { get; init; }
#else
        public global::ElevenLabs.PrivateKeyJWTResponse? PrivateKeyJwt { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PrivateKeyJwt))]
#endif
        public bool IsPrivateKeyJwt => PrivateKeyJwt != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPrivateKeyJwt(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PrivateKeyJWTResponse? value)
        {
            value = PrivateKeyJwt;
            return IsPrivateKeyJwt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PrivateKeyJWTResponse PickPrivateKeyJwt() => PrivateKeyJwt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PrivateKeyJwt' but the value was {ToString()}.");

        /// <summary>
        /// Response model for mTLS auth connections.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.MTLSAuthResponse? Mtls { get; init; }
#else
        public global::ElevenLabs.MTLSAuthResponse? Mtls { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Mtls))]
#endif
        public bool IsMtls => Mtls != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMtls(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.MTLSAuthResponse? value)
        {
            value = Mtls;
            return IsMtls;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.MTLSAuthResponse PickMtls() => Mtls is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mtls' but the value was {ToString()}.");

        /// <summary>
        /// Response model for Custom Header Auth auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.CustomHeaderAuthResponse? CustomHeaderAuth { get; init; }
#else
        public global::ElevenLabs.CustomHeaderAuthResponse? CustomHeaderAuth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomHeaderAuth))]
#endif
        public bool IsCustomHeaderAuth => CustomHeaderAuth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomHeaderAuth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.CustomHeaderAuthResponse? value)
        {
            value = CustomHeaderAuth;
            return IsCustomHeaderAuth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.CustomHeaderAuthResponse PickCustomHeaderAuth() => CustomHeaderAuth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomHeaderAuth' but the value was {ToString()}.");

        /// <summary>
        /// Response model for integration-managed OAuth2 Auth Code auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse? ApiIntegrationOauth2AuthCode { get; init; }
#else
        public global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse? ApiIntegrationOauth2AuthCode { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiIntegrationOauth2AuthCode))]
#endif
        public bool IsApiIntegrationOauth2AuthCode => ApiIntegrationOauth2AuthCode != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiIntegrationOauth2AuthCode(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse? value)
        {
            value = ApiIntegrationOauth2AuthCode;
            return IsApiIntegrationOauth2AuthCode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse PickApiIntegrationOauth2AuthCode() => ApiIntegrationOauth2AuthCode is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiIntegrationOauth2AuthCode' but the value was {ToString()}.");

        /// <summary>
        /// Response model for user-owned OAuth2 Custom App auth connections
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse? ApiIntegrationOauth2CustomApp { get; init; }
#else
        public global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse? ApiIntegrationOauth2CustomApp { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiIntegrationOauth2CustomApp))]
#endif
        public bool IsApiIntegrationOauth2CustomApp => ApiIntegrationOauth2CustomApp != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiIntegrationOauth2CustomApp(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse? value)
        {
            value = ApiIntegrationOauth2CustomApp;
            return IsApiIntegrationOauth2CustomApp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse PickApiIntegrationOauth2CustomApp() => ApiIntegrationOauth2CustomApp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiIntegrationOauth2CustomApp' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.WhatsAppAuthResponse? WhatsappAuth { get; init; }
#else
        public global::ElevenLabs.WhatsAppAuthResponse? WhatsappAuth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WhatsappAuth))]
#endif
        public bool IsWhatsappAuth => WhatsappAuth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWhatsappAuth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.WhatsAppAuthResponse? value)
        {
            value = WhatsappAuth;
            return IsWhatsappAuth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.WhatsAppAuthResponse PickWhatsappAuth() => WhatsappAuth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WhatsappAuth' but the value was {ToString()}.");

        /// <summary>
        /// Response model for the internal Slack BYO bot auth connection.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SlackBotAuthResponse? SlackBotAuth { get; init; }
#else
        public global::ElevenLabs.SlackBotAuthResponse? SlackBotAuth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SlackBotAuth))]
#endif
        public bool IsSlackBotAuth => SlackBotAuth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSlackBotAuth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SlackBotAuthResponse? value)
        {
            value = SlackBotAuth;
            return IsSlackBotAuth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SlackBotAuthResponse PickSlackBotAuth() => SlackBotAuth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SlackBotAuth' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UrlSecretAuthResponse? UrlSecret { get; init; }
#else
        public global::ElevenLabs.UrlSecretAuthResponse? UrlSecret { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UrlSecret))]
#endif
        public bool IsUrlSecret => UrlSecret != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUrlSecret(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UrlSecretAuthResponse? value)
        {
            value = UrlSecret;
            return IsUrlSecret;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UrlSecretAuthResponse PickUrlSecret() => UrlSecret is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UrlSecret' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.OAuth2ClientCredsResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.OAuth2ClientCredsResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OAuth2ClientCredsResponse?(UpdateAuthConnectionResponse @this) => @this.Oauth2ClientCredentials;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.OAuth2ClientCredsResponse? value)
        {
            Oauth2ClientCredentials = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromOauth2ClientCredentials(global::ElevenLabs.OAuth2ClientCredsResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.RefreshTokenAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.RefreshTokenAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.RefreshTokenAuthResponse?(UpdateAuthConnectionResponse @this) => @this.RefreshTokenAuth;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.RefreshTokenAuthResponse? value)
        {
            RefreshTokenAuth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromRefreshTokenAuth(global::ElevenLabs.RefreshTokenAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.OAuth2PasswordGrantResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.OAuth2PasswordGrantResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OAuth2PasswordGrantResponse?(UpdateAuthConnectionResponse @this) => @this.Oauth2PasswordGrant;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.OAuth2PasswordGrantResponse? value)
        {
            Oauth2PasswordGrant = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromOauth2PasswordGrant(global::ElevenLabs.OAuth2PasswordGrantResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.BasicAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.BasicAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BasicAuthResponse?(UpdateAuthConnectionResponse @this) => @this.BasicAuth;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.BasicAuthResponse? value)
        {
            BasicAuth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromBasicAuth(global::ElevenLabs.BasicAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.BearerAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.BearerAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BearerAuthResponse?(UpdateAuthConnectionResponse @this) => @this.BearerAuth;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.BearerAuthResponse? value)
        {
            BearerAuth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromBearerAuth(global::ElevenLabs.BearerAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.OAuth2JWTResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.OAuth2JWTResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.OAuth2JWTResponse?(UpdateAuthConnectionResponse @this) => @this.Oauth2Jwt;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.OAuth2JWTResponse? value)
        {
            Oauth2Jwt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromOauth2Jwt(global::ElevenLabs.OAuth2JWTResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.PrivateKeyJWTResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.PrivateKeyJWTResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PrivateKeyJWTResponse?(UpdateAuthConnectionResponse @this) => @this.PrivateKeyJwt;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.PrivateKeyJWTResponse? value)
        {
            PrivateKeyJwt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromPrivateKeyJwt(global::ElevenLabs.PrivateKeyJWTResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.MTLSAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.MTLSAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.MTLSAuthResponse?(UpdateAuthConnectionResponse @this) => @this.Mtls;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.MTLSAuthResponse? value)
        {
            Mtls = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromMtls(global::ElevenLabs.MTLSAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.CustomHeaderAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.CustomHeaderAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.CustomHeaderAuthResponse?(UpdateAuthConnectionResponse @this) => @this.CustomHeaderAuth;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.CustomHeaderAuthResponse? value)
        {
            CustomHeaderAuth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromCustomHeaderAuth(global::ElevenLabs.CustomHeaderAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse?(UpdateAuthConnectionResponse @this) => @this.ApiIntegrationOauth2AuthCode;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse? value)
        {
            ApiIntegrationOauth2AuthCode = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromApiIntegrationOauth2AuthCode(global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse?(UpdateAuthConnectionResponse @this) => @this.ApiIntegrationOauth2CustomApp;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse? value)
        {
            ApiIntegrationOauth2CustomApp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromApiIntegrationOauth2CustomApp(global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.WhatsAppAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.WhatsAppAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.WhatsAppAuthResponse?(UpdateAuthConnectionResponse @this) => @this.WhatsappAuth;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.WhatsAppAuthResponse? value)
        {
            WhatsappAuth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromWhatsappAuth(global::ElevenLabs.WhatsAppAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.SlackBotAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.SlackBotAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SlackBotAuthResponse?(UpdateAuthConnectionResponse @this) => @this.SlackBotAuth;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.SlackBotAuthResponse? value)
        {
            SlackBotAuth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromSlackBotAuth(global::ElevenLabs.SlackBotAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateAuthConnectionResponse(global::ElevenLabs.UrlSecretAuthResponse value) => new UpdateAuthConnectionResponse((global::ElevenLabs.UrlSecretAuthResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UrlSecretAuthResponse?(UpdateAuthConnectionResponse @this) => @this.UrlSecret;

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(global::ElevenLabs.UrlSecretAuthResponse? value)
        {
            UrlSecret = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateAuthConnectionResponse FromUrlSecret(global::ElevenLabs.UrlSecretAuthResponse? value) => new UpdateAuthConnectionResponse(value);

        /// <summary>
        ///
        /// </summary>
        public UpdateAuthConnectionResponse(
            global::ElevenLabs.UpdateAuthConnectionResponseDiscriminatorAuthType? authType,
            global::ElevenLabs.OAuth2ClientCredsResponse? oauth2ClientCredentials,
            global::ElevenLabs.RefreshTokenAuthResponse? refreshTokenAuth,
            global::ElevenLabs.OAuth2PasswordGrantResponse? oauth2PasswordGrant,
            global::ElevenLabs.BasicAuthResponse? basicAuth,
            global::ElevenLabs.BearerAuthResponse? bearerAuth,
            global::ElevenLabs.OAuth2JWTResponse? oauth2Jwt,
            global::ElevenLabs.PrivateKeyJWTResponse? privateKeyJwt,
            global::ElevenLabs.MTLSAuthResponse? mtls,
            global::ElevenLabs.CustomHeaderAuthResponse? customHeaderAuth,
            global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse? apiIntegrationOauth2AuthCode,
            global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse? apiIntegrationOauth2CustomApp,
            global::ElevenLabs.WhatsAppAuthResponse? whatsappAuth,
            global::ElevenLabs.SlackBotAuthResponse? slackBotAuth,
            global::ElevenLabs.UrlSecretAuthResponse? urlSecret
            )
        {
            AuthType = authType;

            Oauth2ClientCredentials = oauth2ClientCredentials;
            RefreshTokenAuth = refreshTokenAuth;
            Oauth2PasswordGrant = oauth2PasswordGrant;
            BasicAuth = basicAuth;
            BearerAuth = bearerAuth;
            Oauth2Jwt = oauth2Jwt;
            PrivateKeyJwt = privateKeyJwt;
            Mtls = mtls;
            CustomHeaderAuth = customHeaderAuth;
            ApiIntegrationOauth2AuthCode = apiIntegrationOauth2AuthCode;
            ApiIntegrationOauth2CustomApp = apiIntegrationOauth2CustomApp;
            WhatsappAuth = whatsappAuth;
            SlackBotAuth = slackBotAuth;
            UrlSecret = urlSecret;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UrlSecret as object ??
            SlackBotAuth as object ??
            WhatsappAuth as object ??
            ApiIntegrationOauth2CustomApp as object ??
            ApiIntegrationOauth2AuthCode as object ??
            CustomHeaderAuth as object ??
            Mtls as object ??
            PrivateKeyJwt as object ??
            Oauth2Jwt as object ??
            BearerAuth as object ??
            BasicAuth as object ??
            Oauth2PasswordGrant as object ??
            RefreshTokenAuth as object ??
            Oauth2ClientCredentials as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Oauth2ClientCredentials?.ToString() ??
            RefreshTokenAuth?.ToString() ??
            Oauth2PasswordGrant?.ToString() ??
            BasicAuth?.ToString() ??
            BearerAuth?.ToString() ??
            Oauth2Jwt?.ToString() ??
            PrivateKeyJwt?.ToString() ??
            Mtls?.ToString() ??
            CustomHeaderAuth?.ToString() ??
            ApiIntegrationOauth2AuthCode?.ToString() ??
            ApiIntegrationOauth2CustomApp?.ToString() ??
            WhatsappAuth?.ToString() ??
            SlackBotAuth?.ToString() ??
            UrlSecret?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && IsWhatsappAuth && !IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && IsSlackBotAuth && !IsUrlSecret || !IsOauth2ClientCredentials && !IsRefreshTokenAuth && !IsOauth2PasswordGrant && !IsBasicAuth && !IsBearerAuth && !IsOauth2Jwt && !IsPrivateKeyJwt && !IsMtls && !IsCustomHeaderAuth && !IsApiIntegrationOauth2AuthCode && !IsApiIntegrationOauth2CustomApp && !IsWhatsappAuth && !IsSlackBotAuth && IsUrlSecret;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.OAuth2ClientCredsResponse, TResult>? oauth2ClientCredentials = null,
            global::System.Func<global::ElevenLabs.RefreshTokenAuthResponse, TResult>? refreshTokenAuth = null,
            global::System.Func<global::ElevenLabs.OAuth2PasswordGrantResponse, TResult>? oauth2PasswordGrant = null,
            global::System.Func<global::ElevenLabs.BasicAuthResponse, TResult>? basicAuth = null,
            global::System.Func<global::ElevenLabs.BearerAuthResponse, TResult>? bearerAuth = null,
            global::System.Func<global::ElevenLabs.OAuth2JWTResponse, TResult>? oauth2Jwt = null,
            global::System.Func<global::ElevenLabs.PrivateKeyJWTResponse, TResult>? privateKeyJwt = null,
            global::System.Func<global::ElevenLabs.MTLSAuthResponse, TResult>? mtls = null,
            global::System.Func<global::ElevenLabs.CustomHeaderAuthResponse, TResult>? customHeaderAuth = null,
            global::System.Func<global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse, TResult>? apiIntegrationOauth2AuthCode = null,
            global::System.Func<global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse, TResult>? apiIntegrationOauth2CustomApp = null,
            global::System.Func<global::ElevenLabs.WhatsAppAuthResponse, TResult>? whatsappAuth = null,
            global::System.Func<global::ElevenLabs.SlackBotAuthResponse, TResult>? slackBotAuth = null,
            global::System.Func<global::ElevenLabs.UrlSecretAuthResponse, TResult>? urlSecret = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Oauth2ClientCredentials is { } __value0 && oauth2ClientCredentials != null)
            {
                return oauth2ClientCredentials(__value0);
            }
            else if (RefreshTokenAuth is { } __value1 && refreshTokenAuth != null)
            {
                return refreshTokenAuth(__value1);
            }
            else if (Oauth2PasswordGrant is { } __value2 && oauth2PasswordGrant != null)
            {
                return oauth2PasswordGrant(__value2);
            }
            else if (BasicAuth is { } __value3 && basicAuth != null)
            {
                return basicAuth(__value3);
            }
            else if (BearerAuth is { } __value4 && bearerAuth != null)
            {
                return bearerAuth(__value4);
            }
            else if (Oauth2Jwt is { } __value5 && oauth2Jwt != null)
            {
                return oauth2Jwt(__value5);
            }
            else if (PrivateKeyJwt is { } __value6 && privateKeyJwt != null)
            {
                return privateKeyJwt(__value6);
            }
            else if (Mtls is { } __value7 && mtls != null)
            {
                return mtls(__value7);
            }
            else if (CustomHeaderAuth is { } __value8 && customHeaderAuth != null)
            {
                return customHeaderAuth(__value8);
            }
            else if (ApiIntegrationOauth2AuthCode is { } __value9 && apiIntegrationOauth2AuthCode != null)
            {
                return apiIntegrationOauth2AuthCode(__value9);
            }
            else if (ApiIntegrationOauth2CustomApp is { } __value10 && apiIntegrationOauth2CustomApp != null)
            {
                return apiIntegrationOauth2CustomApp(__value10);
            }
            else if (WhatsappAuth is { } __value11 && whatsappAuth != null)
            {
                return whatsappAuth(__value11);
            }
            else if (SlackBotAuth is { } __value12 && slackBotAuth != null)
            {
                return slackBotAuth(__value12);
            }
            else if (UrlSecret is { } __value13 && urlSecret != null)
            {
                return urlSecret(__value13);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.OAuth2ClientCredsResponse>? oauth2ClientCredentials = null,

            global::System.Action<global::ElevenLabs.RefreshTokenAuthResponse>? refreshTokenAuth = null,

            global::System.Action<global::ElevenLabs.OAuth2PasswordGrantResponse>? oauth2PasswordGrant = null,

            global::System.Action<global::ElevenLabs.BasicAuthResponse>? basicAuth = null,

            global::System.Action<global::ElevenLabs.BearerAuthResponse>? bearerAuth = null,

            global::System.Action<global::ElevenLabs.OAuth2JWTResponse>? oauth2Jwt = null,

            global::System.Action<global::ElevenLabs.PrivateKeyJWTResponse>? privateKeyJwt = null,

            global::System.Action<global::ElevenLabs.MTLSAuthResponse>? mtls = null,

            global::System.Action<global::ElevenLabs.CustomHeaderAuthResponse>? customHeaderAuth = null,

            global::System.Action<global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse>? apiIntegrationOauth2AuthCode = null,

            global::System.Action<global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse>? apiIntegrationOauth2CustomApp = null,

            global::System.Action<global::ElevenLabs.WhatsAppAuthResponse>? whatsappAuth = null,

            global::System.Action<global::ElevenLabs.SlackBotAuthResponse>? slackBotAuth = null,

            global::System.Action<global::ElevenLabs.UrlSecretAuthResponse>? urlSecret = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Oauth2ClientCredentials is { } __value0)
            {
                oauth2ClientCredentials?.Invoke(__value0);
            }
            else if (RefreshTokenAuth is { } __value1)
            {
                refreshTokenAuth?.Invoke(__value1);
            }
            else if (Oauth2PasswordGrant is { } __value2)
            {
                oauth2PasswordGrant?.Invoke(__value2);
            }
            else if (BasicAuth is { } __value3)
            {
                basicAuth?.Invoke(__value3);
            }
            else if (BearerAuth is { } __value4)
            {
                bearerAuth?.Invoke(__value4);
            }
            else if (Oauth2Jwt is { } __value5)
            {
                oauth2Jwt?.Invoke(__value5);
            }
            else if (PrivateKeyJwt is { } __value6)
            {
                privateKeyJwt?.Invoke(__value6);
            }
            else if (Mtls is { } __value7)
            {
                mtls?.Invoke(__value7);
            }
            else if (CustomHeaderAuth is { } __value8)
            {
                customHeaderAuth?.Invoke(__value8);
            }
            else if (ApiIntegrationOauth2AuthCode is { } __value9)
            {
                apiIntegrationOauth2AuthCode?.Invoke(__value9);
            }
            else if (ApiIntegrationOauth2CustomApp is { } __value10)
            {
                apiIntegrationOauth2CustomApp?.Invoke(__value10);
            }
            else if (WhatsappAuth is { } __value11)
            {
                whatsappAuth?.Invoke(__value11);
            }
            else if (SlackBotAuth is { } __value12)
            {
                slackBotAuth?.Invoke(__value12);
            }
            else if (UrlSecret is { } __value13)
            {
                urlSecret?.Invoke(__value13);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.OAuth2ClientCredsResponse>? oauth2ClientCredentials = null,
            global::System.Action<global::ElevenLabs.RefreshTokenAuthResponse>? refreshTokenAuth = null,
            global::System.Action<global::ElevenLabs.OAuth2PasswordGrantResponse>? oauth2PasswordGrant = null,
            global::System.Action<global::ElevenLabs.BasicAuthResponse>? basicAuth = null,
            global::System.Action<global::ElevenLabs.BearerAuthResponse>? bearerAuth = null,
            global::System.Action<global::ElevenLabs.OAuth2JWTResponse>? oauth2Jwt = null,
            global::System.Action<global::ElevenLabs.PrivateKeyJWTResponse>? privateKeyJwt = null,
            global::System.Action<global::ElevenLabs.MTLSAuthResponse>? mtls = null,
            global::System.Action<global::ElevenLabs.CustomHeaderAuthResponse>? customHeaderAuth = null,
            global::System.Action<global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse>? apiIntegrationOauth2AuthCode = null,
            global::System.Action<global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse>? apiIntegrationOauth2CustomApp = null,
            global::System.Action<global::ElevenLabs.WhatsAppAuthResponse>? whatsappAuth = null,
            global::System.Action<global::ElevenLabs.SlackBotAuthResponse>? slackBotAuth = null,
            global::System.Action<global::ElevenLabs.UrlSecretAuthResponse>? urlSecret = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Oauth2ClientCredentials is { } __value0)
            {
                oauth2ClientCredentials?.Invoke(__value0);
            }
            else if (RefreshTokenAuth is { } __value1)
            {
                refreshTokenAuth?.Invoke(__value1);
            }
            else if (Oauth2PasswordGrant is { } __value2)
            {
                oauth2PasswordGrant?.Invoke(__value2);
            }
            else if (BasicAuth is { } __value3)
            {
                basicAuth?.Invoke(__value3);
            }
            else if (BearerAuth is { } __value4)
            {
                bearerAuth?.Invoke(__value4);
            }
            else if (Oauth2Jwt is { } __value5)
            {
                oauth2Jwt?.Invoke(__value5);
            }
            else if (PrivateKeyJwt is { } __value6)
            {
                privateKeyJwt?.Invoke(__value6);
            }
            else if (Mtls is { } __value7)
            {
                mtls?.Invoke(__value7);
            }
            else if (CustomHeaderAuth is { } __value8)
            {
                customHeaderAuth?.Invoke(__value8);
            }
            else if (ApiIntegrationOauth2AuthCode is { } __value9)
            {
                apiIntegrationOauth2AuthCode?.Invoke(__value9);
            }
            else if (ApiIntegrationOauth2CustomApp is { } __value10)
            {
                apiIntegrationOauth2CustomApp?.Invoke(__value10);
            }
            else if (WhatsappAuth is { } __value11)
            {
                whatsappAuth?.Invoke(__value11);
            }
            else if (SlackBotAuth is { } __value12)
            {
                slackBotAuth?.Invoke(__value12);
            }
            else if (UrlSecret is { } __value13)
            {
                urlSecret?.Invoke(__value13);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Oauth2ClientCredentials,
                typeof(global::ElevenLabs.OAuth2ClientCredsResponse),
                RefreshTokenAuth,
                typeof(global::ElevenLabs.RefreshTokenAuthResponse),
                Oauth2PasswordGrant,
                typeof(global::ElevenLabs.OAuth2PasswordGrantResponse),
                BasicAuth,
                typeof(global::ElevenLabs.BasicAuthResponse),
                BearerAuth,
                typeof(global::ElevenLabs.BearerAuthResponse),
                Oauth2Jwt,
                typeof(global::ElevenLabs.OAuth2JWTResponse),
                PrivateKeyJwt,
                typeof(global::ElevenLabs.PrivateKeyJWTResponse),
                Mtls,
                typeof(global::ElevenLabs.MTLSAuthResponse),
                CustomHeaderAuth,
                typeof(global::ElevenLabs.CustomHeaderAuthResponse),
                ApiIntegrationOauth2AuthCode,
                typeof(global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse),
                ApiIntegrationOauth2CustomApp,
                typeof(global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse),
                WhatsappAuth,
                typeof(global::ElevenLabs.WhatsAppAuthResponse),
                SlackBotAuth,
                typeof(global::ElevenLabs.SlackBotAuthResponse),
                UrlSecret,
                typeof(global::ElevenLabs.UrlSecretAuthResponse),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(UpdateAuthConnectionResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OAuth2ClientCredsResponse?>.Default.Equals(Oauth2ClientCredentials, other.Oauth2ClientCredentials) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.RefreshTokenAuthResponse?>.Default.Equals(RefreshTokenAuth, other.RefreshTokenAuth) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OAuth2PasswordGrantResponse?>.Default.Equals(Oauth2PasswordGrant, other.Oauth2PasswordGrant) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BasicAuthResponse?>.Default.Equals(BasicAuth, other.BasicAuth) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BearerAuthResponse?>.Default.Equals(BearerAuth, other.BearerAuth) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.OAuth2JWTResponse?>.Default.Equals(Oauth2Jwt, other.Oauth2Jwt) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PrivateKeyJWTResponse?>.Default.Equals(PrivateKeyJwt, other.PrivateKeyJwt) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.MTLSAuthResponse?>.Default.Equals(Mtls, other.Mtls) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.CustomHeaderAuthResponse?>.Default.Equals(CustomHeaderAuth, other.CustomHeaderAuth) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ApiIntegrationOAuth2AuthCodeResponse?>.Default.Equals(ApiIntegrationOauth2AuthCode, other.ApiIntegrationOauth2AuthCode) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.ApiIntegrationOAuth2CustomAppResponse?>.Default.Equals(ApiIntegrationOauth2CustomApp, other.ApiIntegrationOauth2CustomApp) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.WhatsAppAuthResponse?>.Default.Equals(WhatsappAuth, other.WhatsappAuth) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SlackBotAuthResponse?>.Default.Equals(SlackBotAuth, other.SlackBotAuth) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UrlSecretAuthResponse?>.Default.Equals(UrlSecret, other.UrlSecret)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UpdateAuthConnectionResponse obj1, UpdateAuthConnectionResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UpdateAuthConnectionResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UpdateAuthConnectionResponse obj1, UpdateAuthConnectionResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UpdateAuthConnectionResponse o && Equals(o);
        }
    }
}
