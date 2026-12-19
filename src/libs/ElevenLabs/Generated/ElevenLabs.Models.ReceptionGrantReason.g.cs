
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    /// Why a period ended. Stripe values map from ``invoice.billing_reason``.
    /// </summary>
    public enum ReceptionGrantReason
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        AnnualRefresh,
        /// <summary>
        ///
        /// </summary>
        NewSubscription,
        /// <summary>
        ///
        /// </summary>
        Renewal,
        /// <summary>
        ///
        /// </summary>
        SubscriptionEnded,
        /// <summary>
        ///
        /// </summary>
        TierChange,
        /// <summary>
        ///
        /// </summary>
        Trial,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReceptionGrantReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReceptionGrantReason value)
        {
            return value switch
            {
                ReceptionGrantReason.Admin => "admin",
                ReceptionGrantReason.AnnualRefresh => "annual_refresh",
                ReceptionGrantReason.NewSubscription => "new_subscription",
                ReceptionGrantReason.Renewal => "renewal",
                ReceptionGrantReason.SubscriptionEnded => "subscription_ended",
                ReceptionGrantReason.TierChange => "tier_change",
                ReceptionGrantReason.Trial => "trial",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReceptionGrantReason? ToEnum(string value)
        {
            return value switch
            {
                "admin" => ReceptionGrantReason.Admin,
                "annual_refresh" => ReceptionGrantReason.AnnualRefresh,
                "new_subscription" => ReceptionGrantReason.NewSubscription,
                "renewal" => ReceptionGrantReason.Renewal,
                "subscription_ended" => ReceptionGrantReason.SubscriptionEnded,
                "tier_change" => ReceptionGrantReason.TierChange,
                "trial" => ReceptionGrantReason.Trial,
                _ => null,
            };
        }
    }
}