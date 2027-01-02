#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct MessageVariant1 : global::System.IEquatable<MessageVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SayNodeLiteralMessageOutput? Literal { get; init; }
#else
        public global::ElevenLabs.SayNodeLiteralMessageOutput? Literal { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Literal))]
#endif
        public bool IsLiteral => Literal != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLiteral(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SayNodeLiteralMessageOutput? value)
        {
            value = Literal;
            return IsLiteral;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SayNodeLiteralMessageOutput PickLiteral() => Literal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Literal' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SayNodePromptMessageOutput? Prompt { get; init; }
#else
        public global::ElevenLabs.SayNodePromptMessageOutput? Prompt { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Prompt))]
#endif
        public bool IsPrompt => Prompt != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPrompt(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SayNodePromptMessageOutput? value)
        {
            value = Prompt;
            return IsPrompt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SayNodePromptMessageOutput PickPrompt() => Prompt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Prompt' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator MessageVariant1(global::ElevenLabs.SayNodeLiteralMessageOutput value) => new MessageVariant1((global::ElevenLabs.SayNodeLiteralMessageOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SayNodeLiteralMessageOutput?(MessageVariant1 @this) => @this.Literal;

        /// <summary>
        ///
        /// </summary>
        public MessageVariant1(global::ElevenLabs.SayNodeLiteralMessageOutput? value)
        {
            Literal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MessageVariant1 FromLiteral(global::ElevenLabs.SayNodeLiteralMessageOutput? value) => new MessageVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator MessageVariant1(global::ElevenLabs.SayNodePromptMessageOutput value) => new MessageVariant1((global::ElevenLabs.SayNodePromptMessageOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SayNodePromptMessageOutput?(MessageVariant1 @this) => @this.Prompt;

        /// <summary>
        ///
        /// </summary>
        public MessageVariant1(global::ElevenLabs.SayNodePromptMessageOutput? value)
        {
            Prompt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static MessageVariant1 FromPrompt(global::ElevenLabs.SayNodePromptMessageOutput? value) => new MessageVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public MessageVariant1(
            global::ElevenLabs.PermittedWorkflowSayNodeModelMessageVariant1DiscriminatorType? type,
            global::ElevenLabs.SayNodeLiteralMessageOutput? literal,
            global::ElevenLabs.SayNodePromptMessageOutput? prompt
            )
        {
            Type = type;

            Literal = literal;
            Prompt = prompt;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Prompt as object ??
            Literal as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Literal?.ToString() ??
            Prompt?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsLiteral && !IsPrompt || !IsLiteral && IsPrompt;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.SayNodeLiteralMessageOutput, TResult>? literal = null,
            global::System.Func<global::ElevenLabs.SayNodePromptMessageOutput, TResult>? prompt = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Literal is { } __value0 && literal != null)
            {
                return literal(__value0);
            }
            else if (Prompt is { } __value1 && prompt != null)
            {
                return prompt(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.SayNodeLiteralMessageOutput>? literal = null,

            global::System.Action<global::ElevenLabs.SayNodePromptMessageOutput>? prompt = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Literal is { } __value0)
            {
                literal?.Invoke(__value0);
            }
            else if (Prompt is { } __value1)
            {
                prompt?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.SayNodeLiteralMessageOutput>? literal = null,
            global::System.Action<global::ElevenLabs.SayNodePromptMessageOutput>? prompt = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Literal is { } __value0)
            {
                literal?.Invoke(__value0);
            }
            else if (Prompt is { } __value1)
            {
                prompt?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Literal,
                typeof(global::ElevenLabs.SayNodeLiteralMessageOutput),
                Prompt,
                typeof(global::ElevenLabs.SayNodePromptMessageOutput),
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
        public bool Equals(MessageVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SayNodeLiteralMessageOutput?>.Default.Equals(Literal, other.Literal) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SayNodePromptMessageOutput?>.Default.Equals(Prompt, other.Prompt)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(MessageVariant1 obj1, MessageVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<MessageVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(MessageVariant1 obj1, MessageVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is MessageVariant1 o && Equals(o);
        }
    }
}
