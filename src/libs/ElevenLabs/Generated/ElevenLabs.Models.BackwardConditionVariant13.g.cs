#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BackwardConditionVariant13 : global::System.IEquatable<BackwardConditionVariant13>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType? Type { get; }

        /// <summary>
        /// Condition that is always true.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowUnconditionalModel? Unconditional { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowUnconditionalModel? Unconditional { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Unconditional))]
#endif
        public bool IsUnconditional => Unconditional != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUnconditional(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowUnconditionalModel? value)
        {
            value = Unconditional;
            return IsUnconditional;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowUnconditionalModel PickUnconditional() => Unconditional is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Unconditional' but the value was {ToString()}.");

        /// <summary>
        /// Condition described using human language and evaluated by an LLM.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowLLMConditionModel? Llm { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowLLMConditionModel? Llm { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Llm))]
#endif
        public bool IsLlm => Llm != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLlm(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowLLMConditionModel? value)
        {
            value = Llm;
            return IsLlm;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowLLMConditionModel PickLlm() => Llm is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Llm' but the value was {ToString()}.");

        /// <summary>
        /// Condition based on the result of the last executed tool dispatch node.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowResultConditionModel? Result { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowResultConditionModel? Result { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Result))]
#endif
        public bool IsResult => Result != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowResultConditionModel? value)
        {
            value = Result;
            return IsResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowResultConditionModel PickResult() => Result is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Result' but the value was {ToString()}.");

        /// <summary>
        /// Condition described using a deterministic expression.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowExpressionConditionModel? Expression { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowExpressionConditionModel? Expression { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Expression))]
#endif
        public bool IsExpression => Expression != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExpression(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowExpressionConditionModel? value)
        {
            value = Expression;
            return IsExpression;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowExpressionConditionModel PickExpression() => Expression is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Expression' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowUnconditionalModel value) => new BackwardConditionVariant13((global::ElevenLabs.PermittedWorkflowUnconditionalModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowUnconditionalModel?(BackwardConditionVariant13 @this) => @this.Unconditional;

        /// <summary>
        ///
        /// </summary>
        public BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowUnconditionalModel? value)
        {
            Unconditional = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackwardConditionVariant13 FromUnconditional(global::ElevenLabs.PermittedWorkflowUnconditionalModel? value) => new BackwardConditionVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowLLMConditionModel value) => new BackwardConditionVariant13((global::ElevenLabs.PermittedWorkflowLLMConditionModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowLLMConditionModel?(BackwardConditionVariant13 @this) => @this.Llm;

        /// <summary>
        ///
        /// </summary>
        public BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowLLMConditionModel? value)
        {
            Llm = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackwardConditionVariant13 FromLlm(global::ElevenLabs.PermittedWorkflowLLMConditionModel? value) => new BackwardConditionVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowResultConditionModel value) => new BackwardConditionVariant13((global::ElevenLabs.PermittedWorkflowResultConditionModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowResultConditionModel?(BackwardConditionVariant13 @this) => @this.Result;

        /// <summary>
        ///
        /// </summary>
        public BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowResultConditionModel? value)
        {
            Result = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackwardConditionVariant13 FromResult(global::ElevenLabs.PermittedWorkflowResultConditionModel? value) => new BackwardConditionVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowExpressionConditionModel value) => new BackwardConditionVariant13((global::ElevenLabs.PermittedWorkflowExpressionConditionModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowExpressionConditionModel?(BackwardConditionVariant13 @this) => @this.Expression;

        /// <summary>
        ///
        /// </summary>
        public BackwardConditionVariant13(global::ElevenLabs.PermittedWorkflowExpressionConditionModel? value)
        {
            Expression = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BackwardConditionVariant13 FromExpression(global::ElevenLabs.PermittedWorkflowExpressionConditionModel? value) => new BackwardConditionVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public BackwardConditionVariant13(
            global::ElevenLabs.PermittedWorkflowEdgeModelBackwardConditionVariant1DiscriminatorType? type,
            global::ElevenLabs.PermittedWorkflowUnconditionalModel? unconditional,
            global::ElevenLabs.PermittedWorkflowLLMConditionModel? llm,
            global::ElevenLabs.PermittedWorkflowResultConditionModel? result,
            global::ElevenLabs.PermittedWorkflowExpressionConditionModel? expression
            )
        {
            Type = type;

            Unconditional = unconditional;
            Llm = llm;
            Result = result;
            Expression = expression;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Expression as object ??
            Result as object ??
            Llm as object ??
            Unconditional as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Unconditional?.ToString() ??
            Llm?.ToString() ??
            Result?.ToString() ??
            Expression?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUnconditional && !IsLlm && !IsResult && !IsExpression || !IsUnconditional && IsLlm && !IsResult && !IsExpression || !IsUnconditional && !IsLlm && IsResult && !IsExpression || !IsUnconditional && !IsLlm && !IsResult && IsExpression;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedWorkflowUnconditionalModel, TResult>? unconditional = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowLLMConditionModel, TResult>? llm = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowResultConditionModel, TResult>? result = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowExpressionConditionModel, TResult>? expression = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Unconditional is { } __value0 && unconditional != null)
            {
                return unconditional(__value0);
            }
            else if (Llm is { } __value1 && llm != null)
            {
                return llm(__value1);
            }
            else if (Result is { } __value2 && result != null)
            {
                return result(__value2);
            }
            else if (Expression is { } __value3 && expression != null)
            {
                return expression(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedWorkflowUnconditionalModel>? unconditional = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowLLMConditionModel>? llm = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowResultConditionModel>? result = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowExpressionConditionModel>? expression = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Unconditional is { } __value0)
            {
                unconditional?.Invoke(__value0);
            }
            else if (Llm is { } __value1)
            {
                llm?.Invoke(__value1);
            }
            else if (Result is { } __value2)
            {
                result?.Invoke(__value2);
            }
            else if (Expression is { } __value3)
            {
                expression?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedWorkflowUnconditionalModel>? unconditional = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowLLMConditionModel>? llm = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowResultConditionModel>? result = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowExpressionConditionModel>? expression = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Unconditional is { } __value0)
            {
                unconditional?.Invoke(__value0);
            }
            else if (Llm is { } __value1)
            {
                llm?.Invoke(__value1);
            }
            else if (Result is { } __value2)
            {
                result?.Invoke(__value2);
            }
            else if (Expression is { } __value3)
            {
                expression?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Unconditional,
                typeof(global::ElevenLabs.PermittedWorkflowUnconditionalModel),
                Llm,
                typeof(global::ElevenLabs.PermittedWorkflowLLMConditionModel),
                Result,
                typeof(global::ElevenLabs.PermittedWorkflowResultConditionModel),
                Expression,
                typeof(global::ElevenLabs.PermittedWorkflowExpressionConditionModel),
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
        public bool Equals(BackwardConditionVariant13 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowUnconditionalModel?>.Default.Equals(Unconditional, other.Unconditional) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowLLMConditionModel?>.Default.Equals(Llm, other.Llm) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowResultConditionModel?>.Default.Equals(Result, other.Result) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowExpressionConditionModel?>.Default.Equals(Expression, other.Expression)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BackwardConditionVariant13 obj1, BackwardConditionVariant13 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BackwardConditionVariant13>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BackwardConditionVariant13 obj1, BackwardConditionVariant13 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BackwardConditionVariant13 o && Equals(o);
        }
    }
}
