#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct TestInfoVariant12 : global::System.IEquatable<TestInfoVariant12>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedResponseUnitTestModel? Llm { get; init; }
#else
        public global::ElevenLabs.PermittedResponseUnitTestModel? Llm { get; }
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
            out global::ElevenLabs.PermittedResponseUnitTestModel? value)
        {
            value = Llm;
            return IsLlm;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedResponseUnitTestModel PickLlm() => Llm is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Llm' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedToolCallUnitTestModel? Tool { get; init; }
#else
        public global::ElevenLabs.PermittedToolCallUnitTestModel? Tool { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Tool))]
#endif
        public bool IsTool => Tool != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTool(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedToolCallUnitTestModel? value)
        {
            value = Tool;
            return IsTool;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedToolCallUnitTestModel PickTool() => Tool is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Tool' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedSimulationTestModel? Simulation { get; init; }
#else
        public global::ElevenLabs.PermittedSimulationTestModel? Simulation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Simulation))]
#endif
        public bool IsSimulation => Simulation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSimulation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedSimulationTestModel? value)
        {
            value = Simulation;
            return IsSimulation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedSimulationTestModel PickSimulation() => Simulation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Simulation' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TestInfoVariant12(global::ElevenLabs.PermittedResponseUnitTestModel value) => new TestInfoVariant12((global::ElevenLabs.PermittedResponseUnitTestModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedResponseUnitTestModel?(TestInfoVariant12 @this) => @this.Llm;

        /// <summary>
        ///
        /// </summary>
        public TestInfoVariant12(global::ElevenLabs.PermittedResponseUnitTestModel? value)
        {
            Llm = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TestInfoVariant12 FromLlm(global::ElevenLabs.PermittedResponseUnitTestModel? value) => new TestInfoVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TestInfoVariant12(global::ElevenLabs.PermittedToolCallUnitTestModel value) => new TestInfoVariant12((global::ElevenLabs.PermittedToolCallUnitTestModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedToolCallUnitTestModel?(TestInfoVariant12 @this) => @this.Tool;

        /// <summary>
        ///
        /// </summary>
        public TestInfoVariant12(global::ElevenLabs.PermittedToolCallUnitTestModel? value)
        {
            Tool = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TestInfoVariant12 FromTool(global::ElevenLabs.PermittedToolCallUnitTestModel? value) => new TestInfoVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TestInfoVariant12(global::ElevenLabs.PermittedSimulationTestModel value) => new TestInfoVariant12((global::ElevenLabs.PermittedSimulationTestModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedSimulationTestModel?(TestInfoVariant12 @this) => @this.Simulation;

        /// <summary>
        ///
        /// </summary>
        public TestInfoVariant12(global::ElevenLabs.PermittedSimulationTestModel? value)
        {
            Simulation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TestInfoVariant12 FromSimulation(global::ElevenLabs.PermittedSimulationTestModel? value) => new TestInfoVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public TestInfoVariant12(
            global::ElevenLabs.PermittedUnitTestRunResponseModelTestInfoVariant1DiscriminatorType? type,
            global::ElevenLabs.PermittedResponseUnitTestModel? llm,
            global::ElevenLabs.PermittedToolCallUnitTestModel? tool,
            global::ElevenLabs.PermittedSimulationTestModel? simulation
            )
        {
            Type = type;

            Llm = llm;
            Tool = tool;
            Simulation = simulation;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Simulation as object ??
            Tool as object ??
            Llm as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Llm?.ToString() ??
            Tool?.ToString() ??
            Simulation?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsLlm && !IsTool && !IsSimulation || !IsLlm && IsTool && !IsSimulation || !IsLlm && !IsTool && IsSimulation;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedResponseUnitTestModel, TResult>? llm = null,
            global::System.Func<global::ElevenLabs.PermittedToolCallUnitTestModel, TResult>? tool = null,
            global::System.Func<global::ElevenLabs.PermittedSimulationTestModel, TResult>? simulation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Llm is { } __value0 && llm != null)
            {
                return llm(__value0);
            }
            else if (Tool is { } __value1 && tool != null)
            {
                return tool(__value1);
            }
            else if (Simulation is { } __value2 && simulation != null)
            {
                return simulation(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedResponseUnitTestModel>? llm = null,

            global::System.Action<global::ElevenLabs.PermittedToolCallUnitTestModel>? tool = null,

            global::System.Action<global::ElevenLabs.PermittedSimulationTestModel>? simulation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Llm is { } __value0)
            {
                llm?.Invoke(__value0);
            }
            else if (Tool is { } __value1)
            {
                tool?.Invoke(__value1);
            }
            else if (Simulation is { } __value2)
            {
                simulation?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedResponseUnitTestModel>? llm = null,
            global::System.Action<global::ElevenLabs.PermittedToolCallUnitTestModel>? tool = null,
            global::System.Action<global::ElevenLabs.PermittedSimulationTestModel>? simulation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Llm is { } __value0)
            {
                llm?.Invoke(__value0);
            }
            else if (Tool is { } __value1)
            {
                tool?.Invoke(__value1);
            }
            else if (Simulation is { } __value2)
            {
                simulation?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Llm,
                typeof(global::ElevenLabs.PermittedResponseUnitTestModel),
                Tool,
                typeof(global::ElevenLabs.PermittedToolCallUnitTestModel),
                Simulation,
                typeof(global::ElevenLabs.PermittedSimulationTestModel),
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
        public bool Equals(TestInfoVariant12 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedResponseUnitTestModel?>.Default.Equals(Llm, other.Llm) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedToolCallUnitTestModel?>.Default.Equals(Tool, other.Tool) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedSimulationTestModel?>.Default.Equals(Simulation, other.Simulation)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TestInfoVariant12 obj1, TestInfoVariant12 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TestInfoVariant12>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TestInfoVariant12 obj1, TestInfoVariant12 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TestInfoVariant12 o && Equals(o);
        }
    }
}
