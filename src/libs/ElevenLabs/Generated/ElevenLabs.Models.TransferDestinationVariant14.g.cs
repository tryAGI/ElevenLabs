#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct TransferDestinationVariant14 : global::System.IEquatable<TransferDestinationVariant14>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PhoneNumberTransferDestination? Phone { get; init; }
#else
        public global::ElevenLabs.PhoneNumberTransferDestination? Phone { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Phone))]
#endif
        public bool IsPhone => Phone != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPhone(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PhoneNumberTransferDestination? value)
        {
            value = Phone;
            return IsPhone;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PhoneNumberTransferDestination PickPhone() => Phone is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Phone' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SIPUriTransferDestination? SipUri { get; init; }
#else
        public global::ElevenLabs.SIPUriTransferDestination? SipUri { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SipUri))]
#endif
        public bool IsSipUri => SipUri != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSipUri(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SIPUriTransferDestination? value)
        {
            value = SipUri;
            return IsSipUri;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SIPUriTransferDestination PickSipUri() => SipUri is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SipUri' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination? PhoneDynamicVariable { get; init; }
#else
        public global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination? PhoneDynamicVariable { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PhoneDynamicVariable))]
#endif
        public bool IsPhoneDynamicVariable => PhoneDynamicVariable != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPhoneDynamicVariable(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination? value)
        {
            value = PhoneDynamicVariable;
            return IsPhoneDynamicVariable;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination PickPhoneDynamicVariable() => PhoneDynamicVariable is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PhoneDynamicVariable' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SIPUriDynamicVariableTransferDestination? SipUriDynamicVariable { get; init; }
#else
        public global::ElevenLabs.SIPUriDynamicVariableTransferDestination? SipUriDynamicVariable { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SipUriDynamicVariable))]
#endif
        public bool IsSipUriDynamicVariable => SipUriDynamicVariable != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSipUriDynamicVariable(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SIPUriDynamicVariableTransferDestination? value)
        {
            value = SipUriDynamicVariable;
            return IsSipUriDynamicVariable;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SIPUriDynamicVariableTransferDestination PickSipUriDynamicVariable() => SipUriDynamicVariable is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SipUriDynamicVariable' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TransferDestinationVariant14(global::ElevenLabs.PhoneNumberTransferDestination value) => new TransferDestinationVariant14((global::ElevenLabs.PhoneNumberTransferDestination?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PhoneNumberTransferDestination?(TransferDestinationVariant14 @this) => @this.Phone;

        /// <summary>
        ///
        /// </summary>
        public TransferDestinationVariant14(global::ElevenLabs.PhoneNumberTransferDestination? value)
        {
            Phone = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TransferDestinationVariant14 FromPhone(global::ElevenLabs.PhoneNumberTransferDestination? value) => new TransferDestinationVariant14(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TransferDestinationVariant14(global::ElevenLabs.SIPUriTransferDestination value) => new TransferDestinationVariant14((global::ElevenLabs.SIPUriTransferDestination?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SIPUriTransferDestination?(TransferDestinationVariant14 @this) => @this.SipUri;

        /// <summary>
        ///
        /// </summary>
        public TransferDestinationVariant14(global::ElevenLabs.SIPUriTransferDestination? value)
        {
            SipUri = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TransferDestinationVariant14 FromSipUri(global::ElevenLabs.SIPUriTransferDestination? value) => new TransferDestinationVariant14(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TransferDestinationVariant14(global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination value) => new TransferDestinationVariant14((global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination?(TransferDestinationVariant14 @this) => @this.PhoneDynamicVariable;

        /// <summary>
        ///
        /// </summary>
        public TransferDestinationVariant14(global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination? value)
        {
            PhoneDynamicVariable = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TransferDestinationVariant14 FromPhoneDynamicVariable(global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination? value) => new TransferDestinationVariant14(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TransferDestinationVariant14(global::ElevenLabs.SIPUriDynamicVariableTransferDestination value) => new TransferDestinationVariant14((global::ElevenLabs.SIPUriDynamicVariableTransferDestination?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SIPUriDynamicVariableTransferDestination?(TransferDestinationVariant14 @this) => @this.SipUriDynamicVariable;

        /// <summary>
        ///
        /// </summary>
        public TransferDestinationVariant14(global::ElevenLabs.SIPUriDynamicVariableTransferDestination? value)
        {
            SipUriDynamicVariable = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TransferDestinationVariant14 FromSipUriDynamicVariable(global::ElevenLabs.SIPUriDynamicVariableTransferDestination? value) => new TransferDestinationVariant14(value);

        /// <summary>
        ///
        /// </summary>
        public TransferDestinationVariant14(
            global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelTransferDestinationVariant1DiscriminatorType? type,
            global::ElevenLabs.PhoneNumberTransferDestination? phone,
            global::ElevenLabs.SIPUriTransferDestination? sipUri,
            global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination? phoneDynamicVariable,
            global::ElevenLabs.SIPUriDynamicVariableTransferDestination? sipUriDynamicVariable
            )
        {
            Type = type;

            Phone = phone;
            SipUri = sipUri;
            PhoneDynamicVariable = phoneDynamicVariable;
            SipUriDynamicVariable = sipUriDynamicVariable;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SipUriDynamicVariable as object ??
            PhoneDynamicVariable as object ??
            SipUri as object ??
            Phone as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Phone?.ToString() ??
            SipUri?.ToString() ??
            PhoneDynamicVariable?.ToString() ??
            SipUriDynamicVariable?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPhone && !IsSipUri && !IsPhoneDynamicVariable && !IsSipUriDynamicVariable || !IsPhone && IsSipUri && !IsPhoneDynamicVariable && !IsSipUriDynamicVariable || !IsPhone && !IsSipUri && IsPhoneDynamicVariable && !IsSipUriDynamicVariable || !IsPhone && !IsSipUri && !IsPhoneDynamicVariable && IsSipUriDynamicVariable;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PhoneNumberTransferDestination, TResult>? phone = null,
            global::System.Func<global::ElevenLabs.SIPUriTransferDestination, TResult>? sipUri = null,
            global::System.Func<global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination, TResult>? phoneDynamicVariable = null,
            global::System.Func<global::ElevenLabs.SIPUriDynamicVariableTransferDestination, TResult>? sipUriDynamicVariable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Phone is { } __value0 && phone != null)
            {
                return phone(__value0);
            }
            else if (SipUri is { } __value1 && sipUri != null)
            {
                return sipUri(__value1);
            }
            else if (PhoneDynamicVariable is { } __value2 && phoneDynamicVariable != null)
            {
                return phoneDynamicVariable(__value2);
            }
            else if (SipUriDynamicVariable is { } __value3 && sipUriDynamicVariable != null)
            {
                return sipUriDynamicVariable(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PhoneNumberTransferDestination>? phone = null,

            global::System.Action<global::ElevenLabs.SIPUriTransferDestination>? sipUri = null,

            global::System.Action<global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination>? phoneDynamicVariable = null,

            global::System.Action<global::ElevenLabs.SIPUriDynamicVariableTransferDestination>? sipUriDynamicVariable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Phone is { } __value0)
            {
                phone?.Invoke(__value0);
            }
            else if (SipUri is { } __value1)
            {
                sipUri?.Invoke(__value1);
            }
            else if (PhoneDynamicVariable is { } __value2)
            {
                phoneDynamicVariable?.Invoke(__value2);
            }
            else if (SipUriDynamicVariable is { } __value3)
            {
                sipUriDynamicVariable?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PhoneNumberTransferDestination>? phone = null,
            global::System.Action<global::ElevenLabs.SIPUriTransferDestination>? sipUri = null,
            global::System.Action<global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination>? phoneDynamicVariable = null,
            global::System.Action<global::ElevenLabs.SIPUriDynamicVariableTransferDestination>? sipUriDynamicVariable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Phone is { } __value0)
            {
                phone?.Invoke(__value0);
            }
            else if (SipUri is { } __value1)
            {
                sipUri?.Invoke(__value1);
            }
            else if (PhoneDynamicVariable is { } __value2)
            {
                phoneDynamicVariable?.Invoke(__value2);
            }
            else if (SipUriDynamicVariable is { } __value3)
            {
                sipUriDynamicVariable?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Phone,
                typeof(global::ElevenLabs.PhoneNumberTransferDestination),
                SipUri,
                typeof(global::ElevenLabs.SIPUriTransferDestination),
                PhoneDynamicVariable,
                typeof(global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination),
                SipUriDynamicVariable,
                typeof(global::ElevenLabs.SIPUriDynamicVariableTransferDestination),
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
        public bool Equals(TransferDestinationVariant14 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PhoneNumberTransferDestination?>.Default.Equals(Phone, other.Phone) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SIPUriTransferDestination?>.Default.Equals(SipUri, other.SipUri) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PhoneNumberDynamicVariableTransferDestination?>.Default.Equals(PhoneDynamicVariable, other.PhoneDynamicVariable) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SIPUriDynamicVariableTransferDestination?>.Default.Equals(SipUriDynamicVariable, other.SipUriDynamicVariable)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TransferDestinationVariant14 obj1, TransferDestinationVariant14 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TransferDestinationVariant14>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TransferDestinationVariant14 obj1, TransferDestinationVariant14 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TransferDestinationVariant14 o && Equals(o);
        }
    }
}
