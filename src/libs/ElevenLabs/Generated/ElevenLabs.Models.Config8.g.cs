#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Config8 : global::System.IEquatable<Config8>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedExotelTransferConfigDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedExotelColdBlindTransferConfig? ExotelColdBlindTransfer { get; init; }
#else
        public global::ElevenLabs.PermittedExotelColdBlindTransferConfig? ExotelColdBlindTransfer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExotelColdBlindTransfer))]
#endif
        public bool IsExotelColdBlindTransfer => ExotelColdBlindTransfer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExotelColdBlindTransfer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedExotelColdBlindTransferConfig? value)
        {
            value = ExotelColdBlindTransfer;
            return IsExotelColdBlindTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedExotelColdBlindTransferConfig PickExotelColdBlindTransfer() => ExotelColdBlindTransfer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExotelColdBlindTransfer' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedExotelWarmTransferConfig? ExotelWarmTransfer { get; init; }
#else
        public global::ElevenLabs.PermittedExotelWarmTransferConfig? ExotelWarmTransfer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ExotelWarmTransfer))]
#endif
        public bool IsExotelWarmTransfer => ExotelWarmTransfer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExotelWarmTransfer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedExotelWarmTransferConfig? value)
        {
            value = ExotelWarmTransfer;
            return IsExotelWarmTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedExotelWarmTransferConfig PickExotelWarmTransfer() => ExotelWarmTransfer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ExotelWarmTransfer' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Config8(global::ElevenLabs.PermittedExotelColdBlindTransferConfig value) => new Config8((global::ElevenLabs.PermittedExotelColdBlindTransferConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedExotelColdBlindTransferConfig?(Config8 @this) => @this.ExotelColdBlindTransfer;

        /// <summary>
        ///
        /// </summary>
        public Config8(global::ElevenLabs.PermittedExotelColdBlindTransferConfig? value)
        {
            ExotelColdBlindTransfer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Config8 FromExotelColdBlindTransfer(global::ElevenLabs.PermittedExotelColdBlindTransferConfig? value) => new Config8(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Config8(global::ElevenLabs.PermittedExotelWarmTransferConfig value) => new Config8((global::ElevenLabs.PermittedExotelWarmTransferConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedExotelWarmTransferConfig?(Config8 @this) => @this.ExotelWarmTransfer;

        /// <summary>
        ///
        /// </summary>
        public Config8(global::ElevenLabs.PermittedExotelWarmTransferConfig? value)
        {
            ExotelWarmTransfer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Config8 FromExotelWarmTransfer(global::ElevenLabs.PermittedExotelWarmTransferConfig? value) => new Config8(value);

        /// <summary>
        ///
        /// </summary>
        public Config8(
            global::ElevenLabs.PermittedExotelTransferConfigDiscriminatorType? type,
            global::ElevenLabs.PermittedExotelColdBlindTransferConfig? exotelColdBlindTransfer,
            global::ElevenLabs.PermittedExotelWarmTransferConfig? exotelWarmTransfer
            )
        {
            Type = type;

            ExotelColdBlindTransfer = exotelColdBlindTransfer;
            ExotelWarmTransfer = exotelWarmTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ExotelWarmTransfer as object ??
            ExotelColdBlindTransfer as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ExotelColdBlindTransfer?.ToString() ??
            ExotelWarmTransfer?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsExotelColdBlindTransfer && !IsExotelWarmTransfer || !IsExotelColdBlindTransfer && IsExotelWarmTransfer;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedExotelColdBlindTransferConfig, TResult>? exotelColdBlindTransfer = null,
            global::System.Func<global::ElevenLabs.PermittedExotelWarmTransferConfig, TResult>? exotelWarmTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ExotelColdBlindTransfer is { } __value0 && exotelColdBlindTransfer != null)
            {
                return exotelColdBlindTransfer(__value0);
            }
            else if (ExotelWarmTransfer is { } __value1 && exotelWarmTransfer != null)
            {
                return exotelWarmTransfer(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedExotelColdBlindTransferConfig>? exotelColdBlindTransfer = null,

            global::System.Action<global::ElevenLabs.PermittedExotelWarmTransferConfig>? exotelWarmTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ExotelColdBlindTransfer is { } __value0)
            {
                exotelColdBlindTransfer?.Invoke(__value0);
            }
            else if (ExotelWarmTransfer is { } __value1)
            {
                exotelWarmTransfer?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedExotelColdBlindTransferConfig>? exotelColdBlindTransfer = null,
            global::System.Action<global::ElevenLabs.PermittedExotelWarmTransferConfig>? exotelWarmTransfer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ExotelColdBlindTransfer is { } __value0)
            {
                exotelColdBlindTransfer?.Invoke(__value0);
            }
            else if (ExotelWarmTransfer is { } __value1)
            {
                exotelWarmTransfer?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ExotelColdBlindTransfer,
                typeof(global::ElevenLabs.PermittedExotelColdBlindTransferConfig),
                ExotelWarmTransfer,
                typeof(global::ElevenLabs.PermittedExotelWarmTransferConfig),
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
        public bool Equals(Config8 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedExotelColdBlindTransferConfig?>.Default.Equals(ExotelColdBlindTransfer, other.ExotelColdBlindTransfer) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedExotelWarmTransferConfig?>.Default.Equals(ExotelWarmTransfer, other.ExotelWarmTransfer)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Config8 obj1, Config8 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Config8>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Config8 obj1, Config8 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Config8 o && Equals(o);
        }
    }
}
