#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Config9 : global::System.IEquatable<Config9>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedTwilioTransferConfigDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig? TwilioWarmConferenceTransfer { get; init; }
#else
        public global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig? TwilioWarmConferenceTransfer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TwilioWarmConferenceTransfer))]
#endif
        public bool IsTwilioWarmConferenceTransfer => TwilioWarmConferenceTransfer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTwilioWarmConferenceTransfer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig? value)
        {
            value = TwilioWarmConferenceTransfer;
            return IsTwilioWarmConferenceTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig PickTwilioWarmConferenceTransfer() => TwilioWarmConferenceTransfer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TwilioWarmConferenceTransfer' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedTwilioColdBlindTransferConfig? TwilioColdBlindTransfer { get; init; }
#else
        public global::ElevenLabs.PermittedTwilioColdBlindTransferConfig? TwilioColdBlindTransfer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TwilioColdBlindTransfer))]
#endif
        public bool IsTwilioColdBlindTransfer => TwilioColdBlindTransfer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTwilioColdBlindTransfer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedTwilioColdBlindTransferConfig? value)
        {
            value = TwilioColdBlindTransfer;
            return IsTwilioColdBlindTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedTwilioColdBlindTransferConfig PickTwilioColdBlindTransfer() => TwilioColdBlindTransfer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TwilioColdBlindTransfer' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Config9(global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig value) => new Config9((global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig?(Config9 @this) => @this.TwilioWarmConferenceTransfer;

        /// <summary>
        ///
        /// </summary>
        public Config9(global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig? value)
        {
            TwilioWarmConferenceTransfer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Config9 FromTwilioWarmConferenceTransfer(global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig? value) => new Config9(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Config9(global::ElevenLabs.PermittedTwilioColdBlindTransferConfig value) => new Config9((global::ElevenLabs.PermittedTwilioColdBlindTransferConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedTwilioColdBlindTransferConfig?(Config9 @this) => @this.TwilioColdBlindTransfer;

        /// <summary>
        ///
        /// </summary>
        public Config9(global::ElevenLabs.PermittedTwilioColdBlindTransferConfig? value)
        {
            TwilioColdBlindTransfer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Config9 FromTwilioColdBlindTransfer(global::ElevenLabs.PermittedTwilioColdBlindTransferConfig? value) => new Config9(value);

        /// <summary>
        ///
        /// </summary>
        public Config9(
            global::ElevenLabs.PermittedTwilioTransferConfigDiscriminatorType? type,
            global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig? twilioWarmConferenceTransfer,
            global::ElevenLabs.PermittedTwilioColdBlindTransferConfig? twilioColdBlindTransfer
            )
        {
            Type = type;

            TwilioWarmConferenceTransfer = twilioWarmConferenceTransfer;
            TwilioColdBlindTransfer = twilioColdBlindTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            TwilioColdBlindTransfer as object ??
            TwilioWarmConferenceTransfer as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TwilioWarmConferenceTransfer?.ToString() ??
            TwilioColdBlindTransfer?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTwilioWarmConferenceTransfer && !IsTwilioColdBlindTransfer || !IsTwilioWarmConferenceTransfer && IsTwilioColdBlindTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig, TResult>? twilioWarmConferenceTransfer = null,
            global::System.Func<global::ElevenLabs.PermittedTwilioColdBlindTransferConfig, TResult>? twilioColdBlindTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TwilioWarmConferenceTransfer is { } __value0 && twilioWarmConferenceTransfer != null)
            {
                return twilioWarmConferenceTransfer(__value0);
            }
            else if (TwilioColdBlindTransfer is { } __value1 && twilioColdBlindTransfer != null)
            {
                return twilioColdBlindTransfer(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig>? twilioWarmConferenceTransfer = null,

            global::System.Action<global::ElevenLabs.PermittedTwilioColdBlindTransferConfig>? twilioColdBlindTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TwilioWarmConferenceTransfer is { } __value0)
            {
                twilioWarmConferenceTransfer?.Invoke(__value0);
            }
            else if (TwilioColdBlindTransfer is { } __value1)
            {
                twilioColdBlindTransfer?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig>? twilioWarmConferenceTransfer = null,
            global::System.Action<global::ElevenLabs.PermittedTwilioColdBlindTransferConfig>? twilioColdBlindTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TwilioWarmConferenceTransfer is { } __value0)
            {
                twilioWarmConferenceTransfer?.Invoke(__value0);
            }
            else if (TwilioColdBlindTransfer is { } __value1)
            {
                twilioColdBlindTransfer?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TwilioWarmConferenceTransfer,
                typeof(global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig),
                TwilioColdBlindTransfer,
                typeof(global::ElevenLabs.PermittedTwilioColdBlindTransferConfig),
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
        public bool Equals(Config9 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedTwilioWarmConferenceTransferConfig?>.Default.Equals(TwilioWarmConferenceTransfer, other.TwilioWarmConferenceTransfer) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedTwilioColdBlindTransferConfig?>.Default.Equals(TwilioColdBlindTransfer, other.TwilioColdBlindTransfer)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Config9 obj1, Config9 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Config9>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Config9 obj1, Config9 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Config9 o && Equals(o);
        }
    }
}
