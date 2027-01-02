
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider
    {
        /// <summary>
        ///
        /// </summary>
        Exotel,
        /// <summary>
        ///
        /// </summary>
        SipTrunk,
        /// <summary>
        ///
        /// </summary>
        Twilio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider value)
        {
            return value switch
            {
                PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Exotel => "exotel",
                PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.SipTrunk => "sip_trunk",
                PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Twilio => "twilio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider? ToEnum(string value)
        {
            return value switch
            {
                "exotel" => PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Exotel,
                "sip_trunk" => PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.SipTrunk,
                "twilio" => PermittedMergePreviewResponseModelPhoneNumbersVariant1ItemDiscriminatorProvider.Twilio,
                _ => null,
            };
        }
    }
}