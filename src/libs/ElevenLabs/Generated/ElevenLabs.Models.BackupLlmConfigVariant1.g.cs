#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BackupLlmConfigVariant1 : global::System.IEquatable<BackupLlmConfigVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference? Preference { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BackupLLMDefault? Default { get; init; }
#else
        public global::ElevenLabs.BackupLLMDefault? Default { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Default))]
#endif
        public bool IsDefault => Default != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDefault(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BackupLLMDefault? value)
        {
            value = Default;
            return IsDefault;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BackupLLMDefault PickDefault() => Default is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Default' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BackupLLMDisabled? Disabled { get; init; }
#else
        public global::ElevenLabs.BackupLLMDisabled? Disabled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Disabled))]
#endif
        public bool IsDisabled => Disabled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDisabled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BackupLLMDisabled? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BackupLLMDisabled PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BackupLLMOverride? Override { get; init; }
#else
        public global::ElevenLabs.BackupLLMOverride? Override { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Override))]
#endif
        public bool IsOverride => Override != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOverride(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BackupLLMOverride? value)
        {
            value = Override;
            return IsOverride;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BackupLLMOverride PickOverride() => Override is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Override' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackupLlmConfigVariant1(global::ElevenLabs.BackupLLMDefault value) => new BackupLlmConfigVariant1((global::ElevenLabs.BackupLLMDefault?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BackupLLMDefault?(BackupLlmConfigVariant1 @this) => @this.Default;

        /// <summary>
        ///
        /// </summary>
        public BackupLlmConfigVariant1(global::ElevenLabs.BackupLLMDefault? value)
        {
            Default = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackupLlmConfigVariant1 FromDefault(global::ElevenLabs.BackupLLMDefault? value) => new BackupLlmConfigVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackupLlmConfigVariant1(global::ElevenLabs.BackupLLMDisabled value) => new BackupLlmConfigVariant1((global::ElevenLabs.BackupLLMDisabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BackupLLMDisabled?(BackupLlmConfigVariant1 @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public BackupLlmConfigVariant1(global::ElevenLabs.BackupLLMDisabled? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackupLlmConfigVariant1 FromDisabled(global::ElevenLabs.BackupLLMDisabled? value) => new BackupLlmConfigVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackupLlmConfigVariant1(global::ElevenLabs.BackupLLMOverride value) => new BackupLlmConfigVariant1((global::ElevenLabs.BackupLLMOverride?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BackupLLMOverride?(BackupLlmConfigVariant1 @this) => @this.Override;

        /// <summary>
        ///
        /// </summary>
        public BackupLlmConfigVariant1(global::ElevenLabs.BackupLLMOverride? value)
        {
            Override = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackupLlmConfigVariant1 FromOverride(global::ElevenLabs.BackupLLMOverride? value) => new BackupLlmConfigVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public BackupLlmConfigVariant1(
            global::ElevenLabs.PermittedPromptAgentAPIModelBackupLlmConfigVariant1DiscriminatorPreference? preference,
            global::ElevenLabs.BackupLLMDefault? @default,
            global::ElevenLabs.BackupLLMDisabled? disabled,
            global::ElevenLabs.BackupLLMOverride? @override
            )
        {
            Preference = preference;

            Default = @default;
            Disabled = disabled;
            Override = @override;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Override as object ??
            Disabled as object ??
            Default as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Default?.ToString() ??
            Disabled?.ToString() ??
            Override?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsDefault && !IsDisabled && !IsOverride || !IsDefault && IsDisabled && !IsOverride || !IsDefault && !IsDisabled && IsOverride;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.BackupLLMDefault, TResult>? @default = null,
            global::System.Func<global::ElevenLabs.BackupLLMDisabled, TResult>? disabled = null,
            global::System.Func<global::ElevenLabs.BackupLLMOverride, TResult>? @override = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Default is { } __value0 && @default != null)
            {
                return @default(__value0);
            }
            else if (Disabled is { } __value1 && disabled != null)
            {
                return disabled(__value1);
            }
            else if (Override is { } __value2 && @override != null)
            {
                return @override(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.BackupLLMDefault>? @default = null,

            global::System.Action<global::ElevenLabs.BackupLLMDisabled>? disabled = null,

            global::System.Action<global::ElevenLabs.BackupLLMOverride>? @override = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Default is { } __value0)
            {
                @default?.Invoke(__value0);
            }
            else if (Disabled is { } __value1)
            {
                disabled?.Invoke(__value1);
            }
            else if (Override is { } __value2)
            {
                @override?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.BackupLLMDefault>? @default = null,
            global::System.Action<global::ElevenLabs.BackupLLMDisabled>? disabled = null,
            global::System.Action<global::ElevenLabs.BackupLLMOverride>? @override = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Default is { } __value0)
            {
                @default?.Invoke(__value0);
            }
            else if (Disabled is { } __value1)
            {
                disabled?.Invoke(__value1);
            }
            else if (Override is { } __value2)
            {
                @override?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Default,
                typeof(global::ElevenLabs.BackupLLMDefault),
                Disabled,
                typeof(global::ElevenLabs.BackupLLMDisabled),
                Override,
                typeof(global::ElevenLabs.BackupLLMOverride),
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
        public bool Equals(BackupLlmConfigVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BackupLLMDefault?>.Default.Equals(Default, other.Default) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BackupLLMDisabled?>.Default.Equals(Disabled, other.Disabled) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BackupLLMOverride?>.Default.Equals(Override, other.Override)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BackupLlmConfigVariant1 obj1, BackupLlmConfigVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BackupLlmConfigVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BackupLlmConfigVariant1 obj1, BackupLlmConfigVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BackupLlmConfigVariant1 o && Equals(o);
        }
    }
}
