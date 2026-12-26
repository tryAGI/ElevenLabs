#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Config4 : global::System.IEquatable<Config4>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedSIPTransferConfigDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedSIPColdConferenceTransferConfig? SipColdConferenceTransfer { get; init; }
#else
        public global::ElevenLabs.PermittedSIPColdConferenceTransferConfig? SipColdConferenceTransfer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SipColdConferenceTransfer))]
#endif
        public bool IsSipColdConferenceTransfer => SipColdConferenceTransfer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSipColdConferenceTransfer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedSIPColdConferenceTransferConfig? value)
        {
            value = SipColdConferenceTransfer;
            return IsSipColdConferenceTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedSIPColdConferenceTransferConfig PickSipColdConferenceTransfer() => SipColdConferenceTransfer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SipColdConferenceTransfer' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedSIPColdReferTransferConfig? SipColdReferTransfer { get; init; }
#else
        public global::ElevenLabs.PermittedSIPColdReferTransferConfig? SipColdReferTransfer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SipColdReferTransfer))]
#endif
        public bool IsSipColdReferTransfer => SipColdReferTransfer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSipColdReferTransfer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedSIPColdReferTransferConfig? value)
        {
            value = SipColdReferTransfer;
            return IsSipColdReferTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedSIPColdReferTransferConfig PickSipColdReferTransfer() => SipColdReferTransfer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SipColdReferTransfer' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Config4(global::ElevenLabs.PermittedSIPColdConferenceTransferConfig value) => new Config4((global::ElevenLabs.PermittedSIPColdConferenceTransferConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedSIPColdConferenceTransferConfig?(Config4 @this) => @this.SipColdConferenceTransfer;

        /// <summary>
        ///
        /// </summary>
        public Config4(global::ElevenLabs.PermittedSIPColdConferenceTransferConfig? value)
        {
            SipColdConferenceTransfer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Config4 FromSipColdConferenceTransfer(global::ElevenLabs.PermittedSIPColdConferenceTransferConfig? value) => new Config4(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Config4(global::ElevenLabs.PermittedSIPColdReferTransferConfig value) => new Config4((global::ElevenLabs.PermittedSIPColdReferTransferConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedSIPColdReferTransferConfig?(Config4 @this) => @this.SipColdReferTransfer;

        /// <summary>
        ///
        /// </summary>
        public Config4(global::ElevenLabs.PermittedSIPColdReferTransferConfig? value)
        {
            SipColdReferTransfer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Config4 FromSipColdReferTransfer(global::ElevenLabs.PermittedSIPColdReferTransferConfig? value) => new Config4(value);

        /// <summary>
        ///
        /// </summary>
        public Config4(
            global::ElevenLabs.PermittedSIPTransferConfigDiscriminatorType? type,
            global::ElevenLabs.PermittedSIPColdConferenceTransferConfig? sipColdConferenceTransfer,
            global::ElevenLabs.PermittedSIPColdReferTransferConfig? sipColdReferTransfer
            )
        {
            Type = type;

            SipColdConferenceTransfer = sipColdConferenceTransfer;
            SipColdReferTransfer = sipColdReferTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SipColdReferTransfer as object ??
            SipColdConferenceTransfer as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SipColdConferenceTransfer?.ToString() ??
            SipColdReferTransfer?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSipColdConferenceTransfer && !IsSipColdReferTransfer || !IsSipColdConferenceTransfer && IsSipColdReferTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedSIPColdConferenceTransferConfig, TResult>? sipColdConferenceTransfer = null,
            global::System.Func<global::ElevenLabs.PermittedSIPColdReferTransferConfig, TResult>? sipColdReferTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SipColdConferenceTransfer is { } __value0 && sipColdConferenceTransfer != null)
            {
                return sipColdConferenceTransfer(__value0);
            }
            else if (SipColdReferTransfer is { } __value1 && sipColdReferTransfer != null)
            {
                return sipColdReferTransfer(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedSIPColdConferenceTransferConfig>? sipColdConferenceTransfer = null,

            global::System.Action<global::ElevenLabs.PermittedSIPColdReferTransferConfig>? sipColdReferTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SipColdConferenceTransfer is { } __value0)
            {
                sipColdConferenceTransfer?.Invoke(__value0);
            }
            else if (SipColdReferTransfer is { } __value1)
            {
                sipColdReferTransfer?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedSIPColdConferenceTransferConfig>? sipColdConferenceTransfer = null,
            global::System.Action<global::ElevenLabs.PermittedSIPColdReferTransferConfig>? sipColdReferTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SipColdConferenceTransfer is { } __value0)
            {
                sipColdConferenceTransfer?.Invoke(__value0);
            }
            else if (SipColdReferTransfer is { } __value1)
            {
                sipColdReferTransfer?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SipColdConferenceTransfer,
                typeof(global::ElevenLabs.PermittedSIPColdConferenceTransferConfig),
                SipColdReferTransfer,
                typeof(global::ElevenLabs.PermittedSIPColdReferTransferConfig),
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
        public bool Equals(Config4 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedSIPColdConferenceTransferConfig?>.Default.Equals(SipColdConferenceTransfer, other.SipColdConferenceTransfer) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedSIPColdReferTransferConfig?>.Default.Equals(SipColdReferTransfer, other.SipColdReferTransfer)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Config4 obj1, Config4 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Config4>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Config4 obj1, Config4 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Config4 o && Equals(o);
        }
    }
}
