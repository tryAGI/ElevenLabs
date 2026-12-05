
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Enum representing the possible sources for conversation initiation.<br/>
    /// Default Value: unknown
    /// </summary>
    public enum ConversationInitiationSource
    {
        /// <summary>
        ///
        /// </summary>
        AgentMessagesApi,
        /// <summary>
        ///
        /// </summary>
        AndroidSdk,
        /// <summary>
        ///
        /// </summary>
        Audiocodes,
        /// <summary>
        ///
        /// </summary>
        Avaya,
        /// <summary>
        ///
        /// </summary>
        DotnetSdk,
        /// <summary>
        ///
        /// </summary>
        Exotel,
        /// <summary>
        ///
        /// </summary>
        FlutterSdk,
        /// <summary>
        ///
        /// </summary>
        FreshdeskIntegration,
        /// <summary>
        ///
        /// </summary>
        Genesys,
        /// <summary>
        ///
        /// </summary>
        GenesysBotConnector,
        /// <summary>
        ///
        /// </summary>
        GoSdk,
        /// <summary>
        ///
        /// </summary>
        IntercomIntegration,
        /// <summary>
        ///
        /// </summary>
        JavaSdk,
        /// <summary>
        ///
        /// </summary>
        JsSdk,
        /// <summary>
        ///
        /// </summary>
        NodeJsSdk,
        /// <summary>
        ///
        /// </summary>
        PhpSdk,
        /// <summary>
        ///
        /// </summary>
        PlainIntegration,
        /// <summary>
        ///
        /// </summary>
        PythonSdk,
        /// <summary>
        ///
        /// </summary>
        ReactNativeSdk,
        /// <summary>
        ///
        /// </summary>
        ReactSdk,
        /// <summary>
        ///
        /// </summary>
        RubySdk,
        /// <summary>
        ///
        /// </summary>
        RustSdk,
        /// <summary>
        ///
        /// </summary>
        SalesforceIntegration,
        /// <summary>
        ///
        /// </summary>
        SipTrunk,
        /// <summary>
        ///
        /// </summary>
        SlackIntegration,
        /// <summary>
        ///
        /// </summary>
        SubagentTool,
        /// <summary>
        ///
        /// </summary>
        SwiftSdk,
        /// <summary>
        ///
        /// </summary>
        TelegramIntegration,
        /// <summary>
        ///
        /// </summary>
        TemplatePreview,
        /// <summary>
        ///
        /// </summary>
        Twilio,
        /// <summary>
        ///
        /// </summary>
        TwilioSms,
        /// <summary>
        ///
        /// </summary>
        UnitySdk,
        /// <summary>
        ///
        /// </summary>
        Unknown,
        /// <summary>
        ///
        /// </summary>
        WebsocketApi,
        /// <summary>
        ///
        /// </summary>
        Whatsapp,
        /// <summary>
        ///
        /// </summary>
        Widget,
        /// <summary>
        ///
        /// </summary>
        ZendeskIntegration,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConversationInitiationSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConversationInitiationSource value)
        {
            return value switch
            {
                ConversationInitiationSource.AgentMessagesApi => "agent_messages_api",
                ConversationInitiationSource.AndroidSdk => "android_sdk",
                ConversationInitiationSource.Audiocodes => "audiocodes",
                ConversationInitiationSource.Avaya => "avaya",
                ConversationInitiationSource.DotnetSdk => "dotnet_sdk",
                ConversationInitiationSource.Exotel => "exotel",
                ConversationInitiationSource.FlutterSdk => "flutter_sdk",
                ConversationInitiationSource.FreshdeskIntegration => "freshdesk_integration",
                ConversationInitiationSource.Genesys => "genesys",
                ConversationInitiationSource.GenesysBotConnector => "genesys_bot_connector",
                ConversationInitiationSource.GoSdk => "go_sdk",
                ConversationInitiationSource.IntercomIntegration => "intercom_integration",
                ConversationInitiationSource.JavaSdk => "java_sdk",
                ConversationInitiationSource.JsSdk => "js_sdk",
                ConversationInitiationSource.NodeJsSdk => "node_js_sdk",
                ConversationInitiationSource.PhpSdk => "php_sdk",
                ConversationInitiationSource.PlainIntegration => "plain_integration",
                ConversationInitiationSource.PythonSdk => "python_sdk",
                ConversationInitiationSource.ReactNativeSdk => "react_native_sdk",
                ConversationInitiationSource.ReactSdk => "react_sdk",
                ConversationInitiationSource.RubySdk => "ruby_sdk",
                ConversationInitiationSource.RustSdk => "rust_sdk",
                ConversationInitiationSource.SalesforceIntegration => "salesforce_integration",
                ConversationInitiationSource.SipTrunk => "sip_trunk",
                ConversationInitiationSource.SlackIntegration => "slack_integration",
                ConversationInitiationSource.SubagentTool => "subagent_tool",
                ConversationInitiationSource.SwiftSdk => "swift_sdk",
                ConversationInitiationSource.TelegramIntegration => "telegram_integration",
                ConversationInitiationSource.TemplatePreview => "template_preview",
                ConversationInitiationSource.Twilio => "twilio",
                ConversationInitiationSource.TwilioSms => "twilio_sms",
                ConversationInitiationSource.UnitySdk => "unity_sdk",
                ConversationInitiationSource.Unknown => "unknown",
                ConversationInitiationSource.WebsocketApi => "websocket_api",
                ConversationInitiationSource.Whatsapp => "whatsapp",
                ConversationInitiationSource.Widget => "widget",
                ConversationInitiationSource.ZendeskIntegration => "zendesk_integration",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConversationInitiationSource? ToEnum(string value)
        {
            return value switch
            {
                "agent_messages_api" => ConversationInitiationSource.AgentMessagesApi,
                "android_sdk" => ConversationInitiationSource.AndroidSdk,
                "audiocodes" => ConversationInitiationSource.Audiocodes,
                "avaya" => ConversationInitiationSource.Avaya,
                "dotnet_sdk" => ConversationInitiationSource.DotnetSdk,
                "exotel" => ConversationInitiationSource.Exotel,
                "flutter_sdk" => ConversationInitiationSource.FlutterSdk,
                "freshdesk_integration" => ConversationInitiationSource.FreshdeskIntegration,
                "genesys" => ConversationInitiationSource.Genesys,
                "genesys_bot_connector" => ConversationInitiationSource.GenesysBotConnector,
                "go_sdk" => ConversationInitiationSource.GoSdk,
                "intercom_integration" => ConversationInitiationSource.IntercomIntegration,
                "java_sdk" => ConversationInitiationSource.JavaSdk,
                "js_sdk" => ConversationInitiationSource.JsSdk,
                "node_js_sdk" => ConversationInitiationSource.NodeJsSdk,
                "php_sdk" => ConversationInitiationSource.PhpSdk,
                "plain_integration" => ConversationInitiationSource.PlainIntegration,
                "python_sdk" => ConversationInitiationSource.PythonSdk,
                "react_native_sdk" => ConversationInitiationSource.ReactNativeSdk,
                "react_sdk" => ConversationInitiationSource.ReactSdk,
                "ruby_sdk" => ConversationInitiationSource.RubySdk,
                "rust_sdk" => ConversationInitiationSource.RustSdk,
                "salesforce_integration" => ConversationInitiationSource.SalesforceIntegration,
                "sip_trunk" => ConversationInitiationSource.SipTrunk,
                "slack_integration" => ConversationInitiationSource.SlackIntegration,
                "subagent_tool" => ConversationInitiationSource.SubagentTool,
                "swift_sdk" => ConversationInitiationSource.SwiftSdk,
                "telegram_integration" => ConversationInitiationSource.TelegramIntegration,
                "template_preview" => ConversationInitiationSource.TemplatePreview,
                "twilio" => ConversationInitiationSource.Twilio,
                "twilio_sms" => ConversationInitiationSource.TwilioSms,
                "unity_sdk" => ConversationInitiationSource.UnitySdk,
                "unknown" => ConversationInitiationSource.Unknown,
                "websocket_api" => ConversationInitiationSource.WebsocketApi,
                "whatsapp" => ConversationInitiationSource.Whatsapp,
                "widget" => ConversationInitiationSource.Widget,
                "zendesk_integration" => ConversationInitiationSource.ZendeskIntegration,
                _ => null,
            };
        }
    }
}