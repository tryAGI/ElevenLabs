
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum WorkspaceGroupPermission
    {
        /// <summary>
        ///
        /// </summary>
        AddVoiceFromVoiceLibrary,
        /// <summary>
        ///
        /// </summary>
        AgentsEnvironmentVariablesWrite,
        /// <summary>
        ///
        /// </summary>
        AiSpeechClassifier,
        /// <summary>
        ///
        /// </summary>
        AllResourcesAccess,
        /// <summary>
        ///
        /// </summary>
        Architect,
        /// <summary>
        ///
        /// </summary>
        AudioNative,
        /// <summary>
        ///
        /// </summary>
        AuditLogRead,
        /// <summary>
        ///
        /// </summary>
        ConversationPrivacyManage,
        /// <summary>
        ///
        /// </summary>
        ConversationalAi,
        /// <summary>
        ///
        /// </summary>
        ConversationalAiRead,
        /// <summary>
        ///
        /// </summary>
        CopyResourcesCrossWorkspace,
        /// <summary>
        ///
        /// </summary>
        CreateInstantVoiceClone,
        /// <summary>
        ///
        /// </summary>
        CreateProfessionalVoiceClone,
        /// <summary>
        ///
        /// </summary>
        CreateUserApiKey,
        /// <summary>
        ///
        /// </summary>
        Dubbing,
        /// <summary>
        ///
        /// </summary>
        Flows,
        /// <summary>
        ///
        /// </summary>
        GroupMembersManage,
        /// <summary>
        ///
        /// </summary>
        ImageVideoGeneration,
        /// <summary>
        ///
        /// </summary>
        Music,
        /// <summary>
        ///
        /// </summary>
        Projects,
        /// <summary>
        ///
        /// </summary>
        PublishStudioProject,
        /// <summary>
        ///
        /// </summary>
        PublishVoiceToVoiceLibrary,
        /// <summary>
        ///
        /// </summary>
        ServiceAccountsManage,
        /// <summary>
        ///
        /// </summary>
        ShareVoiceExternally,
        /// <summary>
        ///
        /// </summary>
        SoundEffects,
        /// <summary>
        ///
        /// </summary>
        SpeechToSpeech,
        /// <summary>
        ///
        /// </summary>
        SpeechToText,
        /// <summary>
        ///
        /// </summary>
        SynthidDetector,
        /// <summary>
        ///
        /// </summary>
        Templates,
        /// <summary>
        ///
        /// </summary>
        TermsOfServiceAccept,
        /// <summary>
        ///
        /// </summary>
        TextToSpeech,
        /// <summary>
        ///
        /// </summary>
        UsageLimitsManage,
        /// <summary>
        ///
        /// </summary>
        ViewFiatBalance,
        /// <summary>
        ///
        /// </summary>
        VoiceDesign,
        /// <summary>
        ///
        /// </summary>
        VoiceIsolator,
        /// <summary>
        ///
        /// </summary>
        VoiceLab,
        /// <summary>
        ///
        /// </summary>
        VoiceoverStudio,
        /// <summary>
        ///
        /// </summary>
        Watermark,
        /// <summary>
        ///
        /// </summary>
        WebhooksManage,
        /// <summary>
        ///
        /// </summary>
        WorkspaceAnalyticsFullRead,
        /// <summary>
        ///
        /// </summary>
        WorkspaceMembersInvite,
        /// <summary>
        ///
        /// </summary>
        WorkspaceMembersRemove,
        /// <summary>
        ///
        /// </summary>
        WorkspaceMembersUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WorkspaceGroupPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WorkspaceGroupPermission value)
        {
            return value switch
            {
                WorkspaceGroupPermission.AddVoiceFromVoiceLibrary => "add_voice_from_voice_library",
                WorkspaceGroupPermission.AgentsEnvironmentVariablesWrite => "agents_environment_variables_write",
                WorkspaceGroupPermission.AiSpeechClassifier => "ai_speech_classifier",
                WorkspaceGroupPermission.AllResourcesAccess => "all_resources_access",
                WorkspaceGroupPermission.Architect => "architect",
                WorkspaceGroupPermission.AudioNative => "audio_native",
                WorkspaceGroupPermission.AuditLogRead => "audit_log_read",
                WorkspaceGroupPermission.ConversationPrivacyManage => "conversation_privacy_manage",
                WorkspaceGroupPermission.ConversationalAi => "conversational_ai",
                WorkspaceGroupPermission.ConversationalAiRead => "conversational_ai_read",
                WorkspaceGroupPermission.CopyResourcesCrossWorkspace => "copy_resources_cross_workspace",
                WorkspaceGroupPermission.CreateInstantVoiceClone => "create_instant_voice_clone",
                WorkspaceGroupPermission.CreateProfessionalVoiceClone => "create_professional_voice_clone",
                WorkspaceGroupPermission.CreateUserApiKey => "create_user_api_key",
                WorkspaceGroupPermission.Dubbing => "dubbing",
                WorkspaceGroupPermission.Flows => "flows",
                WorkspaceGroupPermission.GroupMembersManage => "group_members_manage",
                WorkspaceGroupPermission.ImageVideoGeneration => "image_video_generation",
                WorkspaceGroupPermission.Music => "music",
                WorkspaceGroupPermission.Projects => "projects",
                WorkspaceGroupPermission.PublishStudioProject => "publish_studio_project",
                WorkspaceGroupPermission.PublishVoiceToVoiceLibrary => "publish_voice_to_voice_library",
                WorkspaceGroupPermission.ServiceAccountsManage => "service_accounts_manage",
                WorkspaceGroupPermission.ShareVoiceExternally => "share_voice_externally",
                WorkspaceGroupPermission.SoundEffects => "sound_effects",
                WorkspaceGroupPermission.SpeechToSpeech => "speech_to_speech",
                WorkspaceGroupPermission.SpeechToText => "speech_to_text",
                WorkspaceGroupPermission.SynthidDetector => "synthid_detector",
                WorkspaceGroupPermission.Templates => "templates",
                WorkspaceGroupPermission.TermsOfServiceAccept => "terms_of_service_accept",
                WorkspaceGroupPermission.TextToSpeech => "text_to_speech",
                WorkspaceGroupPermission.UsageLimitsManage => "usage_limits_manage",
                WorkspaceGroupPermission.ViewFiatBalance => "view_fiat_balance",
                WorkspaceGroupPermission.VoiceDesign => "voice_design",
                WorkspaceGroupPermission.VoiceIsolator => "voice_isolator",
                WorkspaceGroupPermission.VoiceLab => "voice_lab",
                WorkspaceGroupPermission.VoiceoverStudio => "voiceover_studio",
                WorkspaceGroupPermission.Watermark => "watermark",
                WorkspaceGroupPermission.WebhooksManage => "webhooks_manage",
                WorkspaceGroupPermission.WorkspaceAnalyticsFullRead => "workspace_analytics_full_read",
                WorkspaceGroupPermission.WorkspaceMembersInvite => "workspace_members_invite",
                WorkspaceGroupPermission.WorkspaceMembersRemove => "workspace_members_remove",
                WorkspaceGroupPermission.WorkspaceMembersUpdate => "workspace_members_update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WorkspaceGroupPermission? ToEnum(string value)
        {
            return value switch
            {
                "add_voice_from_voice_library" => WorkspaceGroupPermission.AddVoiceFromVoiceLibrary,
                "agents_environment_variables_write" => WorkspaceGroupPermission.AgentsEnvironmentVariablesWrite,
                "ai_speech_classifier" => WorkspaceGroupPermission.AiSpeechClassifier,
                "all_resources_access" => WorkspaceGroupPermission.AllResourcesAccess,
                "architect" => WorkspaceGroupPermission.Architect,
                "audio_native" => WorkspaceGroupPermission.AudioNative,
                "audit_log_read" => WorkspaceGroupPermission.AuditLogRead,
                "conversation_privacy_manage" => WorkspaceGroupPermission.ConversationPrivacyManage,
                "conversational_ai" => WorkspaceGroupPermission.ConversationalAi,
                "conversational_ai_read" => WorkspaceGroupPermission.ConversationalAiRead,
                "copy_resources_cross_workspace" => WorkspaceGroupPermission.CopyResourcesCrossWorkspace,
                "create_instant_voice_clone" => WorkspaceGroupPermission.CreateInstantVoiceClone,
                "create_professional_voice_clone" => WorkspaceGroupPermission.CreateProfessionalVoiceClone,
                "create_user_api_key" => WorkspaceGroupPermission.CreateUserApiKey,
                "dubbing" => WorkspaceGroupPermission.Dubbing,
                "flows" => WorkspaceGroupPermission.Flows,
                "group_members_manage" => WorkspaceGroupPermission.GroupMembersManage,
                "image_video_generation" => WorkspaceGroupPermission.ImageVideoGeneration,
                "music" => WorkspaceGroupPermission.Music,
                "projects" => WorkspaceGroupPermission.Projects,
                "publish_studio_project" => WorkspaceGroupPermission.PublishStudioProject,
                "publish_voice_to_voice_library" => WorkspaceGroupPermission.PublishVoiceToVoiceLibrary,
                "service_accounts_manage" => WorkspaceGroupPermission.ServiceAccountsManage,
                "share_voice_externally" => WorkspaceGroupPermission.ShareVoiceExternally,
                "sound_effects" => WorkspaceGroupPermission.SoundEffects,
                "speech_to_speech" => WorkspaceGroupPermission.SpeechToSpeech,
                "speech_to_text" => WorkspaceGroupPermission.SpeechToText,
                "synthid_detector" => WorkspaceGroupPermission.SynthidDetector,
                "templates" => WorkspaceGroupPermission.Templates,
                "terms_of_service_accept" => WorkspaceGroupPermission.TermsOfServiceAccept,
                "text_to_speech" => WorkspaceGroupPermission.TextToSpeech,
                "usage_limits_manage" => WorkspaceGroupPermission.UsageLimitsManage,
                "view_fiat_balance" => WorkspaceGroupPermission.ViewFiatBalance,
                "voice_design" => WorkspaceGroupPermission.VoiceDesign,
                "voice_isolator" => WorkspaceGroupPermission.VoiceIsolator,
                "voice_lab" => WorkspaceGroupPermission.VoiceLab,
                "voiceover_studio" => WorkspaceGroupPermission.VoiceoverStudio,
                "watermark" => WorkspaceGroupPermission.Watermark,
                "webhooks_manage" => WorkspaceGroupPermission.WebhooksManage,
                "workspace_analytics_full_read" => WorkspaceGroupPermission.WorkspaceAnalyticsFullRead,
                "workspace_members_invite" => WorkspaceGroupPermission.WorkspaceMembersInvite,
                "workspace_members_remove" => WorkspaceGroupPermission.WorkspaceMembersRemove,
                "workspace_members_update" => WorkspaceGroupPermission.WorkspaceMembersUpdate,
                _ => null,
            };
        }
    }
}