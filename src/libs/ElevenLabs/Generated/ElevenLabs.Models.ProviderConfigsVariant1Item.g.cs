#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProviderConfigsVariant1Item : global::System.IEquatable<ProviderConfigsVariant1Item>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedTwilioTransfer? Twilio { get; init; }
#else
        public global::ElevenLabs.PermittedTwilioTransfer? Twilio { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Twilio))]
#endif
        public bool IsTwilio => Twilio != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTwilio(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedTwilioTransfer? value)
        {
            value = Twilio;
            return IsTwilio;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedTwilioTransfer PickTwilio() => Twilio is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Twilio' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedSIPTransfer? SipTrunk { get; init; }
#else
        public global::ElevenLabs.PermittedSIPTransfer? SipTrunk { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SipTrunk))]
#endif
        public bool IsSipTrunk => SipTrunk != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSipTrunk(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedSIPTransfer? value)
        {
            value = SipTrunk;
            return IsSipTrunk;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedSIPTransfer PickSipTrunk() => SipTrunk is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SipTrunk' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedExotelTransfer? Exotel { get; init; }
#else
        public global::ElevenLabs.PermittedExotelTransfer? Exotel { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Exotel))]
#endif
        public bool IsExotel => Exotel != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExotel(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedExotelTransfer? value)
        {
            value = Exotel;
            return IsExotel;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedExotelTransfer PickExotel() => Exotel is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Exotel' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderConfigsVariant1Item(global::ElevenLabs.PermittedTwilioTransfer value) => new ProviderConfigsVariant1Item((global::ElevenLabs.PermittedTwilioTransfer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedTwilioTransfer?(ProviderConfigsVariant1Item @this) => @this.Twilio;

        /// <summary>
        ///
        /// </summary>
        public ProviderConfigsVariant1Item(global::ElevenLabs.PermittedTwilioTransfer? value)
        {
            Twilio = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderConfigsVariant1Item FromTwilio(global::ElevenLabs.PermittedTwilioTransfer? value) => new ProviderConfigsVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderConfigsVariant1Item(global::ElevenLabs.PermittedSIPTransfer value) => new ProviderConfigsVariant1Item((global::ElevenLabs.PermittedSIPTransfer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedSIPTransfer?(ProviderConfigsVariant1Item @this) => @this.SipTrunk;

        /// <summary>
        ///
        /// </summary>
        public ProviderConfigsVariant1Item(global::ElevenLabs.PermittedSIPTransfer? value)
        {
            SipTrunk = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderConfigsVariant1Item FromSipTrunk(global::ElevenLabs.PermittedSIPTransfer? value) => new ProviderConfigsVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProviderConfigsVariant1Item(global::ElevenLabs.PermittedExotelTransfer value) => new ProviderConfigsVariant1Item((global::ElevenLabs.PermittedExotelTransfer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedExotelTransfer?(ProviderConfigsVariant1Item @this) => @this.Exotel;

        /// <summary>
        ///
        /// </summary>
        public ProviderConfigsVariant1Item(global::ElevenLabs.PermittedExotelTransfer? value)
        {
            Exotel = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProviderConfigsVariant1Item FromExotel(global::ElevenLabs.PermittedExotelTransfer? value) => new ProviderConfigsVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public ProviderConfigsVariant1Item(
            global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModelProviderConfigsVariant1ItemDiscriminatorType? type,
            global::ElevenLabs.PermittedTwilioTransfer? twilio,
            global::ElevenLabs.PermittedSIPTransfer? sipTrunk,
            global::ElevenLabs.PermittedExotelTransfer? exotel
            )
        {
            Type = type;

            Twilio = twilio;
            SipTrunk = sipTrunk;
            Exotel = exotel;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Exotel as object ??
            SipTrunk as object ??
            Twilio as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Twilio?.ToString() ??
            SipTrunk?.ToString() ??
            Exotel?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTwilio && !IsSipTrunk && !IsExotel || !IsTwilio && IsSipTrunk && !IsExotel || !IsTwilio && !IsSipTrunk && IsExotel;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedTwilioTransfer, TResult>? twilio = null,
            global::System.Func<global::ElevenLabs.PermittedSIPTransfer, TResult>? sipTrunk = null,
            global::System.Func<global::ElevenLabs.PermittedExotelTransfer, TResult>? exotel = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Twilio is { } __value0 && twilio != null)
            {
                return twilio(__value0);
            }
            else if (SipTrunk is { } __value1 && sipTrunk != null)
            {
                return sipTrunk(__value1);
            }
            else if (Exotel is { } __value2 && exotel != null)
            {
                return exotel(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedTwilioTransfer>? twilio = null,

            global::System.Action<global::ElevenLabs.PermittedSIPTransfer>? sipTrunk = null,

            global::System.Action<global::ElevenLabs.PermittedExotelTransfer>? exotel = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Twilio is { } __value0)
            {
                twilio?.Invoke(__value0);
            }
            else if (SipTrunk is { } __value1)
            {
                sipTrunk?.Invoke(__value1);
            }
            else if (Exotel is { } __value2)
            {
                exotel?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedTwilioTransfer>? twilio = null,
            global::System.Action<global::ElevenLabs.PermittedSIPTransfer>? sipTrunk = null,
            global::System.Action<global::ElevenLabs.PermittedExotelTransfer>? exotel = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Twilio is { } __value0)
            {
                twilio?.Invoke(__value0);
            }
            else if (SipTrunk is { } __value1)
            {
                sipTrunk?.Invoke(__value1);
            }
            else if (Exotel is { } __value2)
            {
                exotel?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Twilio,
                typeof(global::ElevenLabs.PermittedTwilioTransfer),
                SipTrunk,
                typeof(global::ElevenLabs.PermittedSIPTransfer),
                Exotel,
                typeof(global::ElevenLabs.PermittedExotelTransfer),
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
        public bool Equals(ProviderConfigsVariant1Item other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedTwilioTransfer?>.Default.Equals(Twilio, other.Twilio) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedSIPTransfer?>.Default.Equals(SipTrunk, other.SipTrunk) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedExotelTransfer?>.Default.Equals(Exotel, other.Exotel)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ProviderConfigsVariant1Item obj1, ProviderConfigsVariant1Item obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ProviderConfigsVariant1Item>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProviderConfigsVariant1Item obj1, ProviderConfigsVariant1Item obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProviderConfigsVariant1Item o && Equals(o);
        }
    }
}
