#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct NodesVariant1 : global::System.IEquatable<NodesVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType? Type { get; }

        /// <summary>
        /// Entry point of the workflow.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowStartNodeModel? Start { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowStartNodeModel? Start { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Start))]
#endif
        public bool IsStart => Start != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStart(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowStartNodeModel? value)
        {
            value = Start;
            return IsStart;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowStartNodeModel PickStart() => Start is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Start' but the value was {ToString()}.");

        /// <summary>
        /// Terminates the conversation upon reaching this node.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowEndNodeModel? End { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowEndNodeModel? End { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(End))]
#endif
        public bool IsEnd => End != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnd(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowEndNodeModel? value)
        {
            value = End;
            return IsEnd;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowEndNodeModel PickEnd() => End is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'End' but the value was {ToString()}.");

        /// <summary>
        /// Transfers the conversation to a phone number.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? PhoneNumber { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? PhoneNumber { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PhoneNumber))]
#endif
        public bool IsPhoneNumber => PhoneNumber != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPhoneNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? value)
        {
            value = PhoneNumber;
            return IsPhoneNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel PickPhoneNumber() => PhoneNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PhoneNumber' but the value was {ToString()}.");

        /// <summary>
        /// A subagent conducting the conversation until one of the exit conditions is met. Each subagent can override the base settings, changing the prompt, knowledge base, and more.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? OverrideAgent { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? OverrideAgent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OverrideAgent))]
#endif
        public bool IsOverrideAgent => OverrideAgent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOverrideAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? value)
        {
            value = OverrideAgent;
            return IsOverrideAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel PickOverrideAgent() => OverrideAgent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OverrideAgent' but the value was {ToString()}.");

        /// <summary>
        /// Transfer the conversation to a standalone agent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? StandaloneAgent { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? StandaloneAgent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StandaloneAgent))]
#endif
        public bool IsStandaloneAgent => StandaloneAgent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStandaloneAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? value)
        {
            value = StandaloneAgent;
            return IsStandaloneAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel PickStandaloneAgent() => StandaloneAgent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StandaloneAgent' but the value was {ToString()}.");

        /// <summary>
        /// Say a predefined literal message or generate a single LLM response according to a given prompt.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowSayNodeModel? Say { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowSayNodeModel? Say { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Say))]
#endif
        public bool IsSay => Say != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSay(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowSayNodeModel? value)
        {
            value = Say;
            return IsSay;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowSayNodeModel PickSay() => Say is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Say' but the value was {ToString()}.");

        /// <summary>
        /// Executes one or more tools in parallel.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowToolNodeModel? Tool { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowToolNodeModel? Tool { get; }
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
            out global::ElevenLabs.PermittedWorkflowToolNodeModel? value)
        {
            value = Tool;
            return IsTool;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowToolNodeModel PickTool() => Tool is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Tool' but the value was {ToString()}.");

        /// <summary>
        /// Applies updates to the conversation state.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? UpdateState { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? UpdateState { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateState))]
#endif
        public bool IsUpdateState => UpdateState != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateState(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? value)
        {
            value = UpdateState;
            return IsUpdateState;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel PickUpdateState() => UpdateState is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateState' but the value was {ToString()}.");

        /// <summary>
        /// Starts a procedure, then continues along its outgoing edges.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? StartProcedure { get; init; }
#else
        public global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? StartProcedure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StartProcedure))]
#endif
        public bool IsStartProcedure => StartProcedure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStartProcedure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? value)
        {
            value = StartProcedure;
            return IsStartProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel PickStartProcedure() => StartProcedure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StartProcedure' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowStartNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowStartNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowStartNodeModel?(NodesVariant1 @this) => @this.Start;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowStartNodeModel? value)
        {
            Start = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromStart(global::ElevenLabs.PermittedWorkflowStartNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowEndNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowEndNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowEndNodeModel?(NodesVariant1 @this) => @this.End;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowEndNodeModel? value)
        {
            End = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromEnd(global::ElevenLabs.PermittedWorkflowEndNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel?(NodesVariant1 @this) => @this.PhoneNumber;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? value)
        {
            PhoneNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromPhoneNumber(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel?(NodesVariant1 @this) => @this.OverrideAgent;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? value)
        {
            OverrideAgent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromOverrideAgent(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel?(NodesVariant1 @this) => @this.StandaloneAgent;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? value)
        {
            StandaloneAgent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromStandaloneAgent(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowSayNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowSayNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowSayNodeModel?(NodesVariant1 @this) => @this.Say;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowSayNodeModel? value)
        {
            Say = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromSay(global::ElevenLabs.PermittedWorkflowSayNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowToolNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowToolNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowToolNodeModel?(NodesVariant1 @this) => @this.Tool;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowToolNodeModel? value)
        {
            Tool = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromTool(global::ElevenLabs.PermittedWorkflowToolNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel?(NodesVariant1 @this) => @this.UpdateState;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? value)
        {
            UpdateState = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromUpdateState(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator NodesVariant1(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel value) => new NodesVariant1((global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel?(NodesVariant1 @this) => @this.StartProcedure;

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? value)
        {
            StartProcedure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static NodesVariant1 FromStartProcedure(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? value) => new NodesVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public NodesVariant1(
            global::ElevenLabs.PermittedAgentWorkflowResponseModelNodesDiscriminatorType? type,
            global::ElevenLabs.PermittedWorkflowStartNodeModel? start,
            global::ElevenLabs.PermittedWorkflowEndNodeModel? end,
            global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel? phoneNumber,
            global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel? overrideAgent,
            global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel? standaloneAgent,
            global::ElevenLabs.PermittedWorkflowSayNodeModel? say,
            global::ElevenLabs.PermittedWorkflowToolNodeModel? tool,
            global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel? updateState,
            global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel? startProcedure
            )
        {
            Type = type;

            Start = start;
            End = end;
            PhoneNumber = phoneNumber;
            OverrideAgent = overrideAgent;
            StandaloneAgent = standaloneAgent;
            Say = say;
            Tool = tool;
            UpdateState = updateState;
            StartProcedure = startProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            StartProcedure as object ??
            UpdateState as object ??
            Tool as object ??
            Say as object ??
            StandaloneAgent as object ??
            OverrideAgent as object ??
            PhoneNumber as object ??
            End as object ??
            Start as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Start?.ToString() ??
            End?.ToString() ??
            PhoneNumber?.ToString() ??
            OverrideAgent?.ToString() ??
            StandaloneAgent?.ToString() ??
            Say?.ToString() ??
            Tool?.ToString() ??
            UpdateState?.ToString() ??
            StartProcedure?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsStart && !IsEnd && !IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && !IsSay && !IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && IsEnd && !IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && !IsSay && !IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && !IsSay && !IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && !IsPhoneNumber && IsOverrideAgent && !IsStandaloneAgent && !IsSay && !IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && !IsPhoneNumber && !IsOverrideAgent && IsStandaloneAgent && !IsSay && !IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && !IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && IsSay && !IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && !IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && !IsSay && IsTool && !IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && !IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && !IsSay && !IsTool && IsUpdateState && !IsStartProcedure || !IsStart && !IsEnd && !IsPhoneNumber && !IsOverrideAgent && !IsStandaloneAgent && !IsSay && !IsTool && !IsUpdateState && IsStartProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.PermittedWorkflowStartNodeModel, TResult>? start = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowEndNodeModel, TResult>? end = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel, TResult>? phoneNumber = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel, TResult>? overrideAgent = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel, TResult>? standaloneAgent = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowSayNodeModel, TResult>? say = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowToolNodeModel, TResult>? tool = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel, TResult>? updateState = null,
            global::System.Func<global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel, TResult>? startProcedure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Start is { } __value0 && start != null)
            {
                return start(__value0);
            }
            else if (End is { } __value1 && end != null)
            {
                return end(__value1);
            }
            else if (PhoneNumber is { } __value2 && phoneNumber != null)
            {
                return phoneNumber(__value2);
            }
            else if (OverrideAgent is { } __value3 && overrideAgent != null)
            {
                return overrideAgent(__value3);
            }
            else if (StandaloneAgent is { } __value4 && standaloneAgent != null)
            {
                return standaloneAgent(__value4);
            }
            else if (Say is { } __value5 && say != null)
            {
                return say(__value5);
            }
            else if (Tool is { } __value6 && tool != null)
            {
                return tool(__value6);
            }
            else if (UpdateState is { } __value7 && updateState != null)
            {
                return updateState(__value7);
            }
            else if (StartProcedure is { } __value8 && startProcedure != null)
            {
                return startProcedure(__value8);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.PermittedWorkflowStartNodeModel>? start = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowEndNodeModel>? end = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel>? phoneNumber = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel>? overrideAgent = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel>? standaloneAgent = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowSayNodeModel>? say = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowToolNodeModel>? tool = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel>? updateState = null,

            global::System.Action<global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel>? startProcedure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Start is { } __value0)
            {
                start?.Invoke(__value0);
            }
            else if (End is { } __value1)
            {
                end?.Invoke(__value1);
            }
            else if (PhoneNumber is { } __value2)
            {
                phoneNumber?.Invoke(__value2);
            }
            else if (OverrideAgent is { } __value3)
            {
                overrideAgent?.Invoke(__value3);
            }
            else if (StandaloneAgent is { } __value4)
            {
                standaloneAgent?.Invoke(__value4);
            }
            else if (Say is { } __value5)
            {
                say?.Invoke(__value5);
            }
            else if (Tool is { } __value6)
            {
                tool?.Invoke(__value6);
            }
            else if (UpdateState is { } __value7)
            {
                updateState?.Invoke(__value7);
            }
            else if (StartProcedure is { } __value8)
            {
                startProcedure?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.PermittedWorkflowStartNodeModel>? start = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowEndNodeModel>? end = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel>? phoneNumber = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel>? overrideAgent = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel>? standaloneAgent = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowSayNodeModel>? say = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowToolNodeModel>? tool = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel>? updateState = null,
            global::System.Action<global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel>? startProcedure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Start is { } __value0)
            {
                start?.Invoke(__value0);
            }
            else if (End is { } __value1)
            {
                end?.Invoke(__value1);
            }
            else if (PhoneNumber is { } __value2)
            {
                phoneNumber?.Invoke(__value2);
            }
            else if (OverrideAgent is { } __value3)
            {
                overrideAgent?.Invoke(__value3);
            }
            else if (StandaloneAgent is { } __value4)
            {
                standaloneAgent?.Invoke(__value4);
            }
            else if (Say is { } __value5)
            {
                say?.Invoke(__value5);
            }
            else if (Tool is { } __value6)
            {
                tool?.Invoke(__value6);
            }
            else if (UpdateState is { } __value7)
            {
                updateState?.Invoke(__value7);
            }
            else if (StartProcedure is { } __value8)
            {
                startProcedure?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Start,
                typeof(global::ElevenLabs.PermittedWorkflowStartNodeModel),
                End,
                typeof(global::ElevenLabs.PermittedWorkflowEndNodeModel),
                PhoneNumber,
                typeof(global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel),
                OverrideAgent,
                typeof(global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel),
                StandaloneAgent,
                typeof(global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel),
                Say,
                typeof(global::ElevenLabs.PermittedWorkflowSayNodeModel),
                Tool,
                typeof(global::ElevenLabs.PermittedWorkflowToolNodeModel),
                UpdateState,
                typeof(global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel),
                StartProcedure,
                typeof(global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel),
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
        public bool Equals(NodesVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowStartNodeModel?>.Default.Equals(Start, other.Start) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowEndNodeModel?>.Default.Equals(End, other.End) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowPhoneNumberNodeModel?>.Default.Equals(PhoneNumber, other.PhoneNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowOverrideAgentNodeModel?>.Default.Equals(OverrideAgent, other.OverrideAgent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowStandaloneAgentNodeModel?>.Default.Equals(StandaloneAgent, other.StandaloneAgent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowSayNodeModel?>.Default.Equals(Say, other.Say) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowToolNodeModel?>.Default.Equals(Tool, other.Tool) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowUpdateStateNodeModel?>.Default.Equals(UpdateState, other.UpdateState) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PermittedWorkflowStartProcedureNodeModel?>.Default.Equals(StartProcedure, other.StartProcedure)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(NodesVariant1 obj1, NodesVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<NodesVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(NodesVariant1 obj1, NodesVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is NodesVariant1 o && Equals(o);
        }
    }
}
