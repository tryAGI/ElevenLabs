
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"file_input_config":{"enabled":false,"max_files_in_memory":10,"max_files_per_conversation":10},"first_message":"Hello! How can I help you today?","language":"en","language_presets":{},"supported_language_overrides":["es","fr"],"supports_text_only":true,"text_only":false,"use_rtc":false}
    /// </summary>
    public sealed partial class WidgetConfigResponseModel
    {
        /// <summary>
        /// The variant of the widget<br/>
        /// Default Value: full
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variant")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.EmbedVariantJsonConverter))]
        public global::ElevenLabs.EmbedVariant? Variant { get; set; }

        /// <summary>
        /// The placement of the widget on the screen<br/>
        /// Default Value: bottom-right
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("placement")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WidgetPlacementJsonConverter))]
        public global::ElevenLabs.WidgetPlacement? Placement { get; set; }

        /// <summary>
        /// Whether the widget is expandable<br/>
        /// Default Value: never
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expandable")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WidgetExpandableJsonConverter))]
        public global::ElevenLabs.WidgetExpandable? Expandable { get; set; }

        /// <summary>
        /// The avatar of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.OrbAvatar, global::ElevenLabs.URLAvatar, global::ElevenLabs.ImageAvatar>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.OrbAvatar, global::ElevenLabs.URLAvatar, global::ElevenLabs.ImageAvatar>? Avatar { get; set; }

        /// <summary>
        /// The feedback mode of the widget<br/>
        /// Default Value: none
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feedback_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WidgetFeedbackModeJsonConverter))]
        public global::ElevenLabs.WidgetFeedbackMode? FeedbackMode { get; set; }

        /// <summary>
        /// Configuration for feedback collected at the end of the conversation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_feedback")]
        public global::ElevenLabs.WidgetEndFeedbackConfig? EndFeedback { get; set; }

        /// <summary>
        /// The background color of the widget<br/>
        /// Default Value: #ffffff
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bg_color")]
        public string? BgColor { get; set; }

        /// <summary>
        /// The text color of the widget<br/>
        /// Default Value: #000000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_color")]
        public string? TextColor { get; set; }

        /// <summary>
        /// The button color of the widget<br/>
        /// Default Value: #000000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("btn_color")]
        public string? BtnColor { get; set; }

        /// <summary>
        /// The button text color of the widget<br/>
        /// Default Value: #ffffff
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("btn_text_color")]
        public string? BtnTextColor { get; set; }

        /// <summary>
        /// The border color of the widget<br/>
        /// Default Value: #e1e1e1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("border_color")]
        public string? BorderColor { get; set; }

        /// <summary>
        /// The focus color of the widget<br/>
        /// Default Value: #000000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("focus_color")]
        public string? FocusColor { get; set; }

        /// <summary>
        /// The border radius of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("border_radius")]
        public int? BorderRadius { get; set; }

        /// <summary>
        /// The button radius of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("btn_radius")]
        public int? BtnRadius { get; set; }

        /// <summary>
        /// The action text of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action_text")]
        public string? ActionText { get; set; }

        /// <summary>
        /// The start call text of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_call_text")]
        public string? StartCallText { get; set; }

        /// <summary>
        /// The end call text of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_call_text")]
        public string? EndCallText { get; set; }

        /// <summary>
        /// The expand text of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expand_text")]
        public string? ExpandText { get; set; }

        /// <summary>
        /// The text to display when the agent is listening
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("listening_text")]
        public string? ListeningText { get; set; }

        /// <summary>
        /// The text to display when the agent is speaking
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaking_text")]
        public string? SpeakingText { get; set; }

        /// <summary>
        /// The text to display when sharing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shareable_page_text")]
        public string? ShareablePageText { get; set; }

        /// <summary>
        /// Whether to show terms and conditions on the shareable page<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shareable_page_show_terms")]
        public bool? ShareablePageShowTerms { get; set; }

        /// <summary>
        /// The text to display for terms and conditions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("terms_text")]
        public string? TermsText { get; set; }

        /// <summary>
        /// The HTML to display for terms and conditions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("terms_html")]
        public string? TermsHtml { get; set; }

        /// <summary>
        /// The key to display for terms and conditions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("terms_key")]
        public string? TermsKey { get; set; }

        /// <summary>
        /// Whether to show the avatar when the widget is collapsed<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_avatar_when_collapsed")]
        public bool? ShowAvatarWhenCollapsed { get; set; }

        /// <summary>
        /// Whether to disable the banner<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_banner")]
        public bool? DisableBanner { get; set; }

        /// <summary>
        /// The override link for the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("override_link")]
        public string? OverrideLink { get; set; }

        /// <summary>
        /// List of allowed hostnames for clickable markdown links. Use { hostname: '*' } to allow any domain. Empty means no links are allowed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("markdown_link_allowed_hosts")]
        public global::System.Collections.Generic.IList<global::ElevenLabs.AllowlistItem>? MarkdownLinkAllowedHosts { get; set; }

        /// <summary>
        /// Whether to automatically include www. variants of allowed hosts<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("markdown_link_include_www")]
        public bool? MarkdownLinkIncludeWww { get; set; }

        /// <summary>
        /// Whether to allow http:// in addition to https:// for allowed hosts<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("markdown_link_allow_http")]
        public bool? MarkdownLinkAllowHttp { get; set; }

        /// <summary>
        /// Whether to enable mic muting<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mic_muting_enabled")]
        public bool? MicMutingEnabled { get; set; }

        /// <summary>
        /// Whether the widget should show the conversation transcript as it goes on<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript_enabled")]
        public bool? TranscriptEnabled { get; set; }

        /// <summary>
        /// Whether the user should be able to send text messages<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_input_enabled")]
        public bool? TextInputEnabled { get; set; }

        /// <summary>
        /// Whether the user can dictate text messages with the microphone. Dictation is billed as realtime speech to text to the agent's workspace<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dictation_enabled")]
        public bool? DictationEnabled { get; set; }

        /// <summary>
        /// Whether to enable the conversation mode toggle in the widget<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_mode_toggle_enabled")]
        public bool? ConversationModeToggleEnabled { get; set; }

        /// <summary>
        /// Whether the widget should be expanded by default<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_expanded")]
        public bool? DefaultExpanded { get; set; }

        /// <summary>
        /// Whether the widget should always be expanded<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("always_expanded")]
        public bool? AlwaysExpanded { get; set; }

        /// <summary>
        /// Whether the widget can be dismissed by the user<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dismissible")]
        public bool? Dismissible { get; set; }

        /// <summary>
        /// Whether the launcher starts as just the agent's logo: never, on screens under 768px wide, or always<br/>
        /// Default Value: never
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_collapsed")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WidgetStartCollapsedJsonConverter))]
        public global::ElevenLabs.WidgetStartCollapsed? StartCollapsed { get; set; }

        /// <summary>
        /// Whether to show agent working/done/error status during tool use<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_agent_status")]
        public bool? ShowAgentStatus { get; set; }

        /// <summary>
        /// Whether to show the conversation ID after disconnection.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_conversation_id")]
        public bool? ShowConversationId { get; set; }

        /// <summary>
        /// Whether to strip audio markup from messages.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strip_audio_tags")]
        public bool? StripAudioTags { get; set; }

        /// <summary>
        /// Theme for code block syntax highlighting. Defaults to auto-detection by the widget when not set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("syntax_highlight_theme")]
        public global::ElevenLabs.WidgetConfigResponseModelSyntaxHighlightTheme? SyntaxHighlightTheme { get; set; }

        /// <summary>
        /// Text contents of the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_contents")]
        public global::ElevenLabs.WidgetTextContents? TextContents { get; set; }

        /// <summary>
        /// Styles for the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("styles")]
        public global::ElevenLabs.WidgetStyles? Styles { get; set; }

        /// <summary>
        /// Whether to show the resize button<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_resize_button")]
        public bool? ShowResizeButton { get; set; }

        /// <summary>
        /// Whether to ask the user to confirm before ending a chat or call<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_confirmation_enabled")]
        public bool? EndConfirmationEnabled { get; set; }

        /// <summary>
        /// Whether the widget opens fullscreen on mobile<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mobile_fullscreen")]
        public bool? MobileFullscreen { get; set; }

        /// <summary>
        /// Whether voice call transcripts are revealed as the agent speaks<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript_speech_sync_enabled")]
        public bool? TranscriptSpeechSyncEnabled { get; set; }

        /// <summary>
        /// Whether the widget floats over a corner of the page or opens as a full-height side panel<br/>
        /// Default Value: default
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("layout")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.WidgetLayoutJsonConverter))]
        public global::ElevenLabs.WidgetLayout? Layout { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supported_language_overrides")]
        public global::System.Collections.Generic.IList<string>? SupportedLanguageOverrides { get; set; }

        /// <summary>
        /// Language presets for the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_presets")]
        public global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.WidgetLanguagePresetResponse>? LanguagePresets { get; set; }

        /// <summary>
        /// Whether the agent uses text-only mode<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_only")]
        public bool? TextOnly { get; set; }

        /// <summary>
        /// Whether the agent can be switched to text-only mode<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supports_text_only")]
        public bool? SupportsTextOnly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_message")]
        public string? FirstMessage { get; set; }

        /// <summary>
        /// Whether to use WebRTC for conversation connections
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_rtc")]
        public bool? UseRtc { get; set; }

        /// <summary>
        /// Configuration for file upload in the widget
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_input_config")]
        public global::ElevenLabs.FileInputConfig? FileInputConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WidgetConfigResponseModel" /> class.
        /// </summary>
        /// <param name="language"></param>
        /// <param name="variant">
        /// The variant of the widget<br/>
        /// Default Value: full
        /// </param>
        /// <param name="placement">
        /// The placement of the widget on the screen<br/>
        /// Default Value: bottom-right
        /// </param>
        /// <param name="expandable">
        /// Whether the widget is expandable<br/>
        /// Default Value: never
        /// </param>
        /// <param name="avatar">
        /// The avatar of the widget
        /// </param>
        /// <param name="feedbackMode">
        /// The feedback mode of the widget<br/>
        /// Default Value: none
        /// </param>
        /// <param name="endFeedback">
        /// Configuration for feedback collected at the end of the conversation
        /// </param>
        /// <param name="bgColor">
        /// The background color of the widget<br/>
        /// Default Value: #ffffff
        /// </param>
        /// <param name="textColor">
        /// The text color of the widget<br/>
        /// Default Value: #000000
        /// </param>
        /// <param name="btnColor">
        /// The button color of the widget<br/>
        /// Default Value: #000000
        /// </param>
        /// <param name="btnTextColor">
        /// The button text color of the widget<br/>
        /// Default Value: #ffffff
        /// </param>
        /// <param name="borderColor">
        /// The border color of the widget<br/>
        /// Default Value: #e1e1e1
        /// </param>
        /// <param name="focusColor">
        /// The focus color of the widget<br/>
        /// Default Value: #000000
        /// </param>
        /// <param name="borderRadius">
        /// The border radius of the widget
        /// </param>
        /// <param name="btnRadius">
        /// The button radius of the widget
        /// </param>
        /// <param name="actionText">
        /// The action text of the widget
        /// </param>
        /// <param name="startCallText">
        /// The start call text of the widget
        /// </param>
        /// <param name="endCallText">
        /// The end call text of the widget
        /// </param>
        /// <param name="expandText">
        /// The expand text of the widget
        /// </param>
        /// <param name="listeningText">
        /// The text to display when the agent is listening
        /// </param>
        /// <param name="speakingText">
        /// The text to display when the agent is speaking
        /// </param>
        /// <param name="shareablePageText">
        /// The text to display when sharing
        /// </param>
        /// <param name="shareablePageShowTerms">
        /// Whether to show terms and conditions on the shareable page<br/>
        /// Default Value: true
        /// </param>
        /// <param name="termsText">
        /// The text to display for terms and conditions
        /// </param>
        /// <param name="termsHtml">
        /// The HTML to display for terms and conditions
        /// </param>
        /// <param name="termsKey">
        /// The key to display for terms and conditions
        /// </param>
        /// <param name="showAvatarWhenCollapsed">
        /// Whether to show the avatar when the widget is collapsed<br/>
        /// Default Value: false
        /// </param>
        /// <param name="disableBanner">
        /// Whether to disable the banner<br/>
        /// Default Value: false
        /// </param>
        /// <param name="overrideLink">
        /// The override link for the widget
        /// </param>
        /// <param name="markdownLinkAllowedHosts">
        /// List of allowed hostnames for clickable markdown links. Use { hostname: '*' } to allow any domain. Empty means no links are allowed.
        /// </param>
        /// <param name="markdownLinkIncludeWww">
        /// Whether to automatically include www. variants of allowed hosts<br/>
        /// Default Value: true
        /// </param>
        /// <param name="markdownLinkAllowHttp">
        /// Whether to allow http:// in addition to https:// for allowed hosts<br/>
        /// Default Value: true
        /// </param>
        /// <param name="micMutingEnabled">
        /// Whether to enable mic muting<br/>
        /// Default Value: true
        /// </param>
        /// <param name="transcriptEnabled">
        /// Whether the widget should show the conversation transcript as it goes on<br/>
        /// Default Value: true
        /// </param>
        /// <param name="textInputEnabled">
        /// Whether the user should be able to send text messages<br/>
        /// Default Value: true
        /// </param>
        /// <param name="dictationEnabled">
        /// Whether the user can dictate text messages with the microphone. Dictation is billed as realtime speech to text to the agent's workspace<br/>
        /// Default Value: false
        /// </param>
        /// <param name="conversationModeToggleEnabled">
        /// Whether to enable the conversation mode toggle in the widget<br/>
        /// Default Value: false
        /// </param>
        /// <param name="defaultExpanded">
        /// Whether the widget should be expanded by default<br/>
        /// Default Value: false
        /// </param>
        /// <param name="alwaysExpanded">
        /// Whether the widget should always be expanded<br/>
        /// Default Value: false
        /// </param>
        /// <param name="dismissible">
        /// Whether the widget can be dismissed by the user<br/>
        /// Default Value: false
        /// </param>
        /// <param name="startCollapsed">
        /// Whether the launcher starts as just the agent's logo: never, on screens under 768px wide, or always<br/>
        /// Default Value: never
        /// </param>
        /// <param name="showAgentStatus">
        /// Whether to show agent working/done/error status during tool use<br/>
        /// Default Value: false
        /// </param>
        /// <param name="showConversationId">
        /// Whether to show the conversation ID after disconnection.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="stripAudioTags">
        /// Whether to strip audio markup from messages.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="syntaxHighlightTheme">
        /// Theme for code block syntax highlighting. Defaults to auto-detection by the widget when not set.
        /// </param>
        /// <param name="textContents">
        /// Text contents of the widget
        /// </param>
        /// <param name="styles">
        /// Styles for the widget
        /// </param>
        /// <param name="showResizeButton">
        /// Whether to show the resize button<br/>
        /// Default Value: true
        /// </param>
        /// <param name="endConfirmationEnabled">
        /// Whether to ask the user to confirm before ending a chat or call<br/>
        /// Default Value: false
        /// </param>
        /// <param name="mobileFullscreen">
        /// Whether the widget opens fullscreen on mobile<br/>
        /// Default Value: true
        /// </param>
        /// <param name="transcriptSpeechSyncEnabled">
        /// Whether voice call transcripts are revealed as the agent speaks<br/>
        /// Default Value: true
        /// </param>
        /// <param name="layout">
        /// Whether the widget floats over a corner of the page or opens as a full-height side panel<br/>
        /// Default Value: default
        /// </param>
        /// <param name="supportedLanguageOverrides"></param>
        /// <param name="languagePresets">
        /// Language presets for the widget
        /// </param>
        /// <param name="textOnly">
        /// Whether the agent uses text-only mode<br/>
        /// Default Value: false
        /// </param>
        /// <param name="supportsTextOnly">
        /// Whether the agent can be switched to text-only mode<br/>
        /// Default Value: false
        /// </param>
        /// <param name="firstMessage"></param>
        /// <param name="useRtc">
        /// Whether to use WebRTC for conversation connections
        /// </param>
        /// <param name="fileInputConfig">
        /// Configuration for file upload in the widget
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WidgetConfigResponseModel(
            string language,
            global::ElevenLabs.EmbedVariant? variant,
            global::ElevenLabs.WidgetPlacement? placement,
            global::ElevenLabs.WidgetExpandable? expandable,
            global::ElevenLabs.AnyOf<global::ElevenLabs.OrbAvatar, global::ElevenLabs.URLAvatar, global::ElevenLabs.ImageAvatar>? avatar,
            global::ElevenLabs.WidgetFeedbackMode? feedbackMode,
            global::ElevenLabs.WidgetEndFeedbackConfig? endFeedback,
            string? bgColor,
            string? textColor,
            string? btnColor,
            string? btnTextColor,
            string? borderColor,
            string? focusColor,
            int? borderRadius,
            int? btnRadius,
            string? actionText,
            string? startCallText,
            string? endCallText,
            string? expandText,
            string? listeningText,
            string? speakingText,
            string? shareablePageText,
            bool? shareablePageShowTerms,
            string? termsText,
            string? termsHtml,
            string? termsKey,
            bool? showAvatarWhenCollapsed,
            bool? disableBanner,
            string? overrideLink,
            global::System.Collections.Generic.IList<global::ElevenLabs.AllowlistItem>? markdownLinkAllowedHosts,
            bool? markdownLinkIncludeWww,
            bool? markdownLinkAllowHttp,
            bool? micMutingEnabled,
            bool? transcriptEnabled,
            bool? textInputEnabled,
            bool? dictationEnabled,
            bool? conversationModeToggleEnabled,
            bool? defaultExpanded,
            bool? alwaysExpanded,
            bool? dismissible,
            global::ElevenLabs.WidgetStartCollapsed? startCollapsed,
            bool? showAgentStatus,
            bool? showConversationId,
            bool? stripAudioTags,
            global::ElevenLabs.WidgetConfigResponseModelSyntaxHighlightTheme? syntaxHighlightTheme,
            global::ElevenLabs.WidgetTextContents? textContents,
            global::ElevenLabs.WidgetStyles? styles,
            bool? showResizeButton,
            bool? endConfirmationEnabled,
            bool? mobileFullscreen,
            bool? transcriptSpeechSyncEnabled,
            global::ElevenLabs.WidgetLayout? layout,
            global::System.Collections.Generic.IList<string>? supportedLanguageOverrides,
            global::System.Collections.Generic.Dictionary<string, global::ElevenLabs.WidgetLanguagePresetResponse>? languagePresets,
            bool? textOnly,
            bool? supportsTextOnly,
            string? firstMessage,
            bool? useRtc,
            global::ElevenLabs.FileInputConfig? fileInputConfig)
        {
            this.Variant = variant;
            this.Placement = placement;
            this.Expandable = expandable;
            this.Avatar = avatar;
            this.FeedbackMode = feedbackMode;
            this.EndFeedback = endFeedback;
            this.BgColor = bgColor;
            this.TextColor = textColor;
            this.BtnColor = btnColor;
            this.BtnTextColor = btnTextColor;
            this.BorderColor = borderColor;
            this.FocusColor = focusColor;
            this.BorderRadius = borderRadius;
            this.BtnRadius = btnRadius;
            this.ActionText = actionText;
            this.StartCallText = startCallText;
            this.EndCallText = endCallText;
            this.ExpandText = expandText;
            this.ListeningText = listeningText;
            this.SpeakingText = speakingText;
            this.ShareablePageText = shareablePageText;
            this.ShareablePageShowTerms = shareablePageShowTerms;
            this.TermsText = termsText;
            this.TermsHtml = termsHtml;
            this.TermsKey = termsKey;
            this.ShowAvatarWhenCollapsed = showAvatarWhenCollapsed;
            this.DisableBanner = disableBanner;
            this.OverrideLink = overrideLink;
            this.MarkdownLinkAllowedHosts = markdownLinkAllowedHosts;
            this.MarkdownLinkIncludeWww = markdownLinkIncludeWww;
            this.MarkdownLinkAllowHttp = markdownLinkAllowHttp;
            this.MicMutingEnabled = micMutingEnabled;
            this.TranscriptEnabled = transcriptEnabled;
            this.TextInputEnabled = textInputEnabled;
            this.DictationEnabled = dictationEnabled;
            this.ConversationModeToggleEnabled = conversationModeToggleEnabled;
            this.DefaultExpanded = defaultExpanded;
            this.AlwaysExpanded = alwaysExpanded;
            this.Dismissible = dismissible;
            this.StartCollapsed = startCollapsed;
            this.ShowAgentStatus = showAgentStatus;
            this.ShowConversationId = showConversationId;
            this.StripAudioTags = stripAudioTags;
            this.SyntaxHighlightTheme = syntaxHighlightTheme;
            this.TextContents = textContents;
            this.Styles = styles;
            this.ShowResizeButton = showResizeButton;
            this.EndConfirmationEnabled = endConfirmationEnabled;
            this.MobileFullscreen = mobileFullscreen;
            this.TranscriptSpeechSyncEnabled = transcriptSpeechSyncEnabled;
            this.Layout = layout;
            this.Language = language ?? throw new global::System.ArgumentNullException(nameof(language));
            this.SupportedLanguageOverrides = supportedLanguageOverrides;
            this.LanguagePresets = languagePresets;
            this.TextOnly = textOnly;
            this.SupportsTextOnly = supportsTextOnly;
            this.FirstMessage = firstMessage;
            this.UseRtc = useRtc;
            this.FileInputConfig = fileInputConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WidgetConfigResponseModel" /> class.
        /// </summary>
        public WidgetConfigResponseModel()
        {
        }

    }
}