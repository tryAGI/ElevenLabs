
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Example: {"allowed_to_extend_character_limit":true,"billing_period":"monthly_period","can_extend_character_limit":true,"can_extend_voice_limit":true,"can_use_instant_voice_cloning":true,"can_use_professional_voice_cloning":true,"character_count":1000,"character_limit":10000,"character_refresh_period":"monthly_period","currency":"usd","current_overage":{"amount":"0","currency":"usd"},"has_open_invoices":true,"has_used_creator_coupon_on_account":false,"has_used_starter_coupon_on_account":false,"is_eligible_for_starter_promo":false,"max_character_limit_extension":10000,"max_credit_limit_extension":10000,"next_character_count_reset_unix":1738356858,"next_invoice":{"amount_due_cents":1000,"discounts":[{"discount_percent_off":20.0}],"next_payment_attempt_unix":1738356858,"payment_intent_status":"processing","payment_intent_statusses":["processing","succeeded"],"subtotal_cents":900,"tax_cents":100},"open_invoices":[{"amount_due_cents":1000,"discounts":[{"discount_percent_off":20.0}],"next_payment_attempt_unix":1738356858,"payment_intent_status":"processing","payment_intent_statusses":["processing","succeeded"],"subtotal_cents":900,"tax_cents":100}],"professional_voice_limit":1,"professional_voice_slots_used":0,"professional_voice_slots_used_in_workspace":0,"status":"active","tier":"starter","voice_add_edit_counter":0,"voice_limit":10,"voice_slots_used":1}
    /// </summary>
    public sealed partial class ExtendedSubscriptionResponseModel
    {
        /// <summary>
        /// The tier of the user's subscription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Tier { get; set; }

        /// <summary>
        /// The number of characters used by the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("character_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CharacterCount { get; set; }

        /// <summary>
        /// The maximum number of characters allowed in the current billing period.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("character_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CharacterLimit { get; set; }

        /// <summary>
        /// Deprecated: use `max_credit_limit_extension`. Maximum number of characters that the character limit can be exceeded by. Managed by the workspace admin.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_character_limit_extension")]
        public int? MaxCharacterLimitExtension { get; set; }

        /// <summary>
        /// Maximum number of credits that the credit limit can be exceeded by. Managed by the workspace admin. `"unlimited"` means no cap, `0` means usage-based billing is disabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_credit_limit_extension")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<int?, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.AnyOf<int?, string> MaxCreditLimitExtension { get; set; }

        /// <summary>
        /// Whether the workspace is entitled to enter overages (usage-based billing).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_extend_character_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CanExtendCharacterLimit { get; set; }

        /// <summary>
        /// Deprecated: use `max_credit_limit_extension != 0`. Whether the user is allowed to extend their character limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_to_extend_character_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AllowedToExtendCharacterLimit { get; set; }

        /// <summary>
        /// The Unix timestamp of the next character count reset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_character_count_reset_unix")]
        public int? NextCharacterCountResetUnix { get; set; }

        /// <summary>
        /// The number of voice slots used by the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_slots_used")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int VoiceSlotsUsed { get; set; }

        /// <summary>
        /// The number of professional voice slots used. For consolidated billing this is the group-wide count across all workspaces in the group; see professional_voice_slots_used_in_workspace for the current workspace only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("professional_voice_slots_used")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ProfessionalVoiceSlotsUsed { get; set; }

        /// <summary>
        /// The number of professional voice slots used in the current workspace. For consolidated billing, professional_voice_slots_used counts across all workspaces in the group, while this counts only the current workspace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("professional_voice_slots_used_in_workspace")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ProfessionalVoiceSlotsUsedInWorkspace { get; set; }

        /// <summary>
        /// The maximum number of voice slots allowed for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int VoiceLimit { get; set; }

        /// <summary>
        /// The maximum number of voice add/edits allowed for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_voice_add_edits")]
        public int? MaxVoiceAddEdits { get; set; }

        /// <summary>
        /// The number of voice add/edits used by the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_add_edit_counter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int VoiceAddEditCounter { get; set; }

        /// <summary>
        /// The maximum number of professional voices allowed for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("professional_voice_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ProfessionalVoiceLimit { get; set; }

        /// <summary>
        /// Whether the user can extend their voice limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_extend_voice_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CanExtendVoiceLimit { get; set; }

        /// <summary>
        /// Whether the user can use instant voice cloning.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_instant_voice_cloning")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CanUseInstantVoiceCloning { get; set; }

        /// <summary>
        /// Whether the user can use professional voice cloning.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_professional_voice_cloning")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CanUseProfessionalVoiceCloning { get; set; }

        /// <summary>
        /// The currency of the user's subscription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        public global::ElevenLabs.Currency? Currency { get; set; }

        /// <summary>
        /// The current usage-based overage cost.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_overage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.Price CurrentOverage { get; set; }

        /// <summary>
        /// The status of the user's subscription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.SubscriptionStatusTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ElevenLabs.SubscriptionStatusType Status { get; set; }

        /// <summary>
        /// The billing period of the user's subscription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billing_period")]
        public global::ElevenLabs.BillingPeriod? BillingPeriod { get; set; }

        /// <summary>
        /// The character refresh period of the user's subscription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("character_refresh_period")]
        public global::ElevenLabs.CharacterRefreshPeriod? CharacterRefreshPeriod { get; set; }

        /// <summary>
        /// The next invoice for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_invoice")]
        public global::ElevenLabs.InvoiceResponseModel? NextInvoice { get; set; }

        /// <summary>
        /// The open invoices for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("open_invoices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ElevenLabs.InvoiceResponseModel> OpenInvoices { get; set; }

        /// <summary>
        /// Whether the user has open invoices.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_open_invoices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasOpenInvoices { get; set; }

        /// <summary>
        /// Whether cancelling the subscription now ends it immediately, because an unpaid invoice is being collected, rather than at the end of the billing period.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancels_immediately")]
        public bool? CancelsImmediately { get; set; }

        /// <summary>
        /// The pending change for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pending_change")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ElevenLabs.JsonConverters.AnyOfJsonConverter<global::ElevenLabs.PendingSubscriptionSwitchResponseModel, global::ElevenLabs.PendingCancellationResponseModel>))]
        public global::ElevenLabs.AnyOf<global::ElevenLabs.PendingSubscriptionSwitchResponseModel, global::ElevenLabs.PendingCancellationResponseModel>? PendingChange { get; set; }

        /// <summary>
        /// True if any workspace owned by this user's auth account has redeemed the starter first-month discount coupon.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_used_starter_coupon_on_account")]
        public bool? HasUsedStarterCouponOnAccount { get; set; }

        /// <summary>
        /// True if this workspace, or any workspace owned by this user's auth account, has redeemed a coupon that rules out the Creator first-month discount: that discount itself or a student one.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_used_creator_coupon_on_account")]
        public bool? HasUsedCreatorCouponOnAccount { get; set; }

        /// <summary>
        /// True if this user's auth account qualifies for the Starter first-month promo, using the same check as checkout. The starter_discount feature flag still decides whether the promo is offered.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_eligible_for_starter_promo")]
        public bool? IsEligibleForStarterPromo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedSubscriptionResponseModel" /> class.
        /// </summary>
        /// <param name="tier">
        /// The tier of the user's subscription.
        /// </param>
        /// <param name="characterCount">
        /// The number of characters used by the user.
        /// </param>
        /// <param name="characterLimit">
        /// The maximum number of characters allowed in the current billing period.
        /// </param>
        /// <param name="maxCreditLimitExtension">
        /// Maximum number of credits that the credit limit can be exceeded by. Managed by the workspace admin. `"unlimited"` means no cap, `0` means usage-based billing is disabled.
        /// </param>
        /// <param name="canExtendCharacterLimit">
        /// Whether the workspace is entitled to enter overages (usage-based billing).
        /// </param>
        /// <param name="allowedToExtendCharacterLimit">
        /// Deprecated: use `max_credit_limit_extension != 0`. Whether the user is allowed to extend their character limit.
        /// </param>
        /// <param name="voiceSlotsUsed">
        /// The number of voice slots used by the user.
        /// </param>
        /// <param name="professionalVoiceSlotsUsed">
        /// The number of professional voice slots used. For consolidated billing this is the group-wide count across all workspaces in the group; see professional_voice_slots_used_in_workspace for the current workspace only.
        /// </param>
        /// <param name="professionalVoiceSlotsUsedInWorkspace">
        /// The number of professional voice slots used in the current workspace. For consolidated billing, professional_voice_slots_used counts across all workspaces in the group, while this counts only the current workspace.
        /// </param>
        /// <param name="voiceLimit">
        /// The maximum number of voice slots allowed for the user.
        /// </param>
        /// <param name="voiceAddEditCounter">
        /// The number of voice add/edits used by the user.
        /// </param>
        /// <param name="professionalVoiceLimit">
        /// The maximum number of professional voices allowed for the user.
        /// </param>
        /// <param name="canExtendVoiceLimit">
        /// Whether the user can extend their voice limit.
        /// </param>
        /// <param name="canUseInstantVoiceCloning">
        /// Whether the user can use instant voice cloning.
        /// </param>
        /// <param name="canUseProfessionalVoiceCloning">
        /// Whether the user can use professional voice cloning.
        /// </param>
        /// <param name="currentOverage">
        /// The current usage-based overage cost.
        /// </param>
        /// <param name="status">
        /// The status of the user's subscription.
        /// </param>
        /// <param name="openInvoices">
        /// The open invoices for the user.
        /// </param>
        /// <param name="hasOpenInvoices">
        /// Whether the user has open invoices.
        /// </param>
        /// <param name="maxCharacterLimitExtension">
        /// Deprecated: use `max_credit_limit_extension`. Maximum number of characters that the character limit can be exceeded by. Managed by the workspace admin.
        /// </param>
        /// <param name="nextCharacterCountResetUnix">
        /// The Unix timestamp of the next character count reset.
        /// </param>
        /// <param name="maxVoiceAddEdits">
        /// The maximum number of voice add/edits allowed for the user.
        /// </param>
        /// <param name="currency">
        /// The currency of the user's subscription.
        /// </param>
        /// <param name="billingPeriod">
        /// The billing period of the user's subscription.
        /// </param>
        /// <param name="characterRefreshPeriod">
        /// The character refresh period of the user's subscription.
        /// </param>
        /// <param name="nextInvoice">
        /// The next invoice for the user.
        /// </param>
        /// <param name="cancelsImmediately">
        /// Whether cancelling the subscription now ends it immediately, because an unpaid invoice is being collected, rather than at the end of the billing period.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="pendingChange">
        /// The pending change for the user.
        /// </param>
        /// <param name="hasUsedStarterCouponOnAccount">
        /// True if any workspace owned by this user's auth account has redeemed the starter first-month discount coupon.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="hasUsedCreatorCouponOnAccount">
        /// True if this workspace, or any workspace owned by this user's auth account, has redeemed a coupon that rules out the Creator first-month discount: that discount itself or a student one.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="isEligibleForStarterPromo">
        /// True if this user's auth account qualifies for the Starter first-month promo, using the same check as checkout. The starter_discount feature flag still decides whether the promo is offered.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExtendedSubscriptionResponseModel(
            string tier,
            int characterCount,
            int characterLimit,
            global::ElevenLabs.AnyOf<int?, string> maxCreditLimitExtension,
            bool canExtendCharacterLimit,
            bool allowedToExtendCharacterLimit,
            int voiceSlotsUsed,
            int professionalVoiceSlotsUsed,
            int professionalVoiceSlotsUsedInWorkspace,
            int voiceLimit,
            int voiceAddEditCounter,
            int professionalVoiceLimit,
            bool canExtendVoiceLimit,
            bool canUseInstantVoiceCloning,
            bool canUseProfessionalVoiceCloning,
            global::ElevenLabs.Price currentOverage,
            global::ElevenLabs.SubscriptionStatusType status,
            global::System.Collections.Generic.IList<global::ElevenLabs.InvoiceResponseModel> openInvoices,
            bool hasOpenInvoices,
            int? maxCharacterLimitExtension,
            int? nextCharacterCountResetUnix,
            int? maxVoiceAddEdits,
            global::ElevenLabs.Currency? currency,
            global::ElevenLabs.BillingPeriod? billingPeriod,
            global::ElevenLabs.CharacterRefreshPeriod? characterRefreshPeriod,
            global::ElevenLabs.InvoiceResponseModel? nextInvoice,
            bool? cancelsImmediately,
            global::ElevenLabs.AnyOf<global::ElevenLabs.PendingSubscriptionSwitchResponseModel, global::ElevenLabs.PendingCancellationResponseModel>? pendingChange,
            bool? hasUsedStarterCouponOnAccount,
            bool? hasUsedCreatorCouponOnAccount,
            bool? isEligibleForStarterPromo)
        {
            this.Tier = tier ?? throw new global::System.ArgumentNullException(nameof(tier));
            this.CharacterCount = characterCount;
            this.CharacterLimit = characterLimit;
            this.MaxCharacterLimitExtension = maxCharacterLimitExtension;
            this.MaxCreditLimitExtension = maxCreditLimitExtension;
            this.CanExtendCharacterLimit = canExtendCharacterLimit;
            this.AllowedToExtendCharacterLimit = allowedToExtendCharacterLimit;
            this.NextCharacterCountResetUnix = nextCharacterCountResetUnix;
            this.VoiceSlotsUsed = voiceSlotsUsed;
            this.ProfessionalVoiceSlotsUsed = professionalVoiceSlotsUsed;
            this.ProfessionalVoiceSlotsUsedInWorkspace = professionalVoiceSlotsUsedInWorkspace;
            this.VoiceLimit = voiceLimit;
            this.MaxVoiceAddEdits = maxVoiceAddEdits;
            this.VoiceAddEditCounter = voiceAddEditCounter;
            this.ProfessionalVoiceLimit = professionalVoiceLimit;
            this.CanExtendVoiceLimit = canExtendVoiceLimit;
            this.CanUseInstantVoiceCloning = canUseInstantVoiceCloning;
            this.CanUseProfessionalVoiceCloning = canUseProfessionalVoiceCloning;
            this.Currency = currency;
            this.CurrentOverage = currentOverage ?? throw new global::System.ArgumentNullException(nameof(currentOverage));
            this.Status = status;
            this.BillingPeriod = billingPeriod;
            this.CharacterRefreshPeriod = characterRefreshPeriod;
            this.NextInvoice = nextInvoice;
            this.OpenInvoices = openInvoices ?? throw new global::System.ArgumentNullException(nameof(openInvoices));
            this.HasOpenInvoices = hasOpenInvoices;
            this.CancelsImmediately = cancelsImmediately;
            this.PendingChange = pendingChange;
            this.HasUsedStarterCouponOnAccount = hasUsedStarterCouponOnAccount;
            this.HasUsedCreatorCouponOnAccount = hasUsedCreatorCouponOnAccount;
            this.IsEligibleForStarterPromo = isEligibleForStarterPromo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedSubscriptionResponseModel" /> class.
        /// </summary>
        public ExtendedSubscriptionResponseModel()
        {
        }

    }
}