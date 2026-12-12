#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct GreetingItem2 : global::System.IEquatable<GreetingItem2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ResellerWelcomeCopyRequestGreetingItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TextBlock? Text { get; init; }
#else
        public global::ElevenLabs.TextBlock? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TextBlock? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TextBlock PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PlaceholderBlock? Placeholder { get; init; }
#else
        public global::ElevenLabs.PlaceholderBlock? Placeholder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Placeholder))]
#endif
        public bool IsPlaceholder => Placeholder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlaceholder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PlaceholderBlock? value)
        {
            value = Placeholder;
            return IsPlaceholder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PlaceholderBlock PickPlaceholder() => Placeholder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Placeholder' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator GreetingItem2(global::ElevenLabs.TextBlock value) => new GreetingItem2((global::ElevenLabs.TextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TextBlock?(GreetingItem2 @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public GreetingItem2(global::ElevenLabs.TextBlock? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GreetingItem2 FromText(global::ElevenLabs.TextBlock? value) => new GreetingItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator GreetingItem2(global::ElevenLabs.PlaceholderBlock value) => new GreetingItem2((global::ElevenLabs.PlaceholderBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PlaceholderBlock?(GreetingItem2 @this) => @this.Placeholder;

        /// <summary>
        ///
        /// </summary>
        public GreetingItem2(global::ElevenLabs.PlaceholderBlock? value)
        {
            Placeholder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GreetingItem2 FromPlaceholder(global::ElevenLabs.PlaceholderBlock? value) => new GreetingItem2(value);

        /// <summary>
        ///
        /// </summary>
        public GreetingItem2(
            global::ElevenLabs.ResellerWelcomeCopyRequestGreetingItemDiscriminatorType? type,
            global::ElevenLabs.TextBlock? text,
            global::ElevenLabs.PlaceholderBlock? placeholder
            )
        {
            Type = type;

            Text = text;
            Placeholder = placeholder;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Placeholder as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Placeholder?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsPlaceholder || !IsText && IsPlaceholder;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.TextBlock, TResult>? text = null,
            global::System.Func<global::ElevenLabs.PlaceholderBlock, TResult>? placeholder = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (Placeholder is { } __value1 && placeholder != null)
            {
                return placeholder(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.TextBlock>? text = null,

            global::System.Action<global::ElevenLabs.PlaceholderBlock>? placeholder = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Placeholder is { } __value1)
            {
                placeholder?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.TextBlock>? text = null,
            global::System.Action<global::ElevenLabs.PlaceholderBlock>? placeholder = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Placeholder is { } __value1)
            {
                placeholder?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::ElevenLabs.TextBlock),
                Placeholder,
                typeof(global::ElevenLabs.PlaceholderBlock),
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
        public bool Equals(GreetingItem2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TextBlock?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PlaceholderBlock?>.Default.Equals(Placeholder, other.Placeholder)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(GreetingItem2 obj1, GreetingItem2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<GreetingItem2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GreetingItem2 obj1, GreetingItem2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GreetingItem2 o && Equals(o);
        }
    }
}
