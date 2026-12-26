#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct WarningsItem2 : global::System.IEquatable<WarningsItem2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DubbingLanguageResponseWarningDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.VoicesNotPermittedWarning? VoicesNotPermitted { get; init; }
#else
        public global::ElevenLabs.VoicesNotPermittedWarning? VoicesNotPermitted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VoicesNotPermitted))]
#endif
        public bool IsVoicesNotPermitted => VoicesNotPermitted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVoicesNotPermitted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.VoicesNotPermittedWarning? value)
        {
            value = VoicesNotPermitted;
            return IsVoicesNotPermitted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.VoicesNotPermittedWarning PickVoicesNotPermitted() => VoicesNotPermitted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VoicesNotPermitted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.LyricsNotPermittedWarning? LyricsNotPermitted { get; init; }
#else
        public global::ElevenLabs.LyricsNotPermittedWarning? LyricsNotPermitted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LyricsNotPermitted))]
#endif
        public bool IsLyricsNotPermitted => LyricsNotPermitted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLyricsNotPermitted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.LyricsNotPermittedWarning? value)
        {
            value = LyricsNotPermitted;
            return IsLyricsNotPermitted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.LyricsNotPermittedWarning PickLyricsNotPermitted() => LyricsNotPermitted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LyricsNotPermitted' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator WarningsItem2(global::ElevenLabs.VoicesNotPermittedWarning value) => new WarningsItem2((global::ElevenLabs.VoicesNotPermittedWarning?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.VoicesNotPermittedWarning?(WarningsItem2 @this) => @this.VoicesNotPermitted;

        /// <summary>
        ///
        /// </summary>
        public WarningsItem2(global::ElevenLabs.VoicesNotPermittedWarning? value)
        {
            VoicesNotPermitted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WarningsItem2 FromVoicesNotPermitted(global::ElevenLabs.VoicesNotPermittedWarning? value) => new WarningsItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WarningsItem2(global::ElevenLabs.LyricsNotPermittedWarning value) => new WarningsItem2((global::ElevenLabs.LyricsNotPermittedWarning?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.LyricsNotPermittedWarning?(WarningsItem2 @this) => @this.LyricsNotPermitted;

        /// <summary>
        ///
        /// </summary>
        public WarningsItem2(global::ElevenLabs.LyricsNotPermittedWarning? value)
        {
            LyricsNotPermitted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WarningsItem2 FromLyricsNotPermitted(global::ElevenLabs.LyricsNotPermittedWarning? value) => new WarningsItem2(value);

        /// <summary>
        ///
        /// </summary>
        public WarningsItem2(
            global::ElevenLabs.DubbingLanguageResponseWarningDiscriminatorType? type,
            global::ElevenLabs.VoicesNotPermittedWarning? voicesNotPermitted,
            global::ElevenLabs.LyricsNotPermittedWarning? lyricsNotPermitted
            )
        {
            Type = type;

            VoicesNotPermitted = voicesNotPermitted;
            LyricsNotPermitted = lyricsNotPermitted;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            LyricsNotPermitted as object ??
            VoicesNotPermitted as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            VoicesNotPermitted?.ToString() ??
            LyricsNotPermitted?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsVoicesNotPermitted && !IsLyricsNotPermitted || !IsVoicesNotPermitted && IsLyricsNotPermitted;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.VoicesNotPermittedWarning, TResult>? voicesNotPermitted = null,
            global::System.Func<global::ElevenLabs.LyricsNotPermittedWarning, TResult>? lyricsNotPermitted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (VoicesNotPermitted is { } __value0 && voicesNotPermitted != null)
            {
                return voicesNotPermitted(__value0);
            }
            else if (LyricsNotPermitted is { } __value1 && lyricsNotPermitted != null)
            {
                return lyricsNotPermitted(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.VoicesNotPermittedWarning>? voicesNotPermitted = null,

            global::System.Action<global::ElevenLabs.LyricsNotPermittedWarning>? lyricsNotPermitted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (VoicesNotPermitted is { } __value0)
            {
                voicesNotPermitted?.Invoke(__value0);
            }
            else if (LyricsNotPermitted is { } __value1)
            {
                lyricsNotPermitted?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.VoicesNotPermittedWarning>? voicesNotPermitted = null,
            global::System.Action<global::ElevenLabs.LyricsNotPermittedWarning>? lyricsNotPermitted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (VoicesNotPermitted is { } __value0)
            {
                voicesNotPermitted?.Invoke(__value0);
            }
            else if (LyricsNotPermitted is { } __value1)
            {
                lyricsNotPermitted?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                VoicesNotPermitted,
                typeof(global::ElevenLabs.VoicesNotPermittedWarning),
                LyricsNotPermitted,
                typeof(global::ElevenLabs.LyricsNotPermittedWarning),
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
        public bool Equals(WarningsItem2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.VoicesNotPermittedWarning?>.Default.Equals(VoicesNotPermitted, other.VoicesNotPermitted) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.LyricsNotPermittedWarning?>.Default.Equals(LyricsNotPermitted, other.LyricsNotPermitted)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(WarningsItem2 obj1, WarningsItem2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<WarningsItem2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(WarningsItem2 obj1, WarningsItem2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is WarningsItem2 o && Equals(o);
        }
    }
}
