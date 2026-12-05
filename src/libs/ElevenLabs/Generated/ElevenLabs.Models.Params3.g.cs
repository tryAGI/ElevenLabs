#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Params3 : global::System.IEquatable<Params3>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SystemToolConfigOutputParamsDiscriminatorSystemToolType? SystemToolType { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.EndCallToolConfig? EndCall { get; init; }
#else
        public global::ElevenLabs.EndCallToolConfig? EndCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndCall))]
#endif
        public bool IsEndCall => EndCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.EndCallToolConfig? value)
        {
            value = EndCall;
            return IsEndCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.EndCallToolConfig PickEndCall() => EndCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.LanguageDetectionToolConfig? LanguageDetection { get; init; }
#else
        public global::ElevenLabs.LanguageDetectionToolConfig? LanguageDetection { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LanguageDetection))]
#endif
        public bool IsLanguageDetection => LanguageDetection != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLanguageDetection(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.LanguageDetectionToolConfig? value)
        {
            value = LanguageDetection;
            return IsLanguageDetection;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.LanguageDetectionToolConfig PickLanguageDetection() => LanguageDetection is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LanguageDetection' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToAgentToolConfigOutput? TransferToAgent { get; init; }
#else
        public global::ElevenLabs.TransferToAgentToolConfigOutput? TransferToAgent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToAgent))]
#endif
        public bool IsTransferToAgent => TransferToAgent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToAgentToolConfigOutput? value)
        {
            value = TransferToAgent;
            return IsTransferToAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToAgentToolConfigOutput PickTransferToAgent() => TransferToAgent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToAgent' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToNumberToolConfigOutput? TransferToNumber { get; init; }
#else
        public global::ElevenLabs.TransferToNumberToolConfigOutput? TransferToNumber { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToNumber))]
#endif
        public bool IsTransferToNumber => TransferToNumber != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToNumberToolConfigOutput? value)
        {
            value = TransferToNumber;
            return IsTransferToNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToNumberToolConfigOutput PickTransferToNumber() => TransferToNumber is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToNumber' but the value was {ToString()}.");

        /// <summary>
        /// Allows the agent to explicitly skip its turn.<br/>
        /// This tool should be invoked by the LLM when the user indicates they would like<br/>
        /// to think or take a short pause before continuing the conversation—e.g. when<br/>
        /// they say: "Give me a second", "Let me think", or "One moment please".  After<br/>
        /// calling this tool, the assistant should not speak until the user speaks<br/>
        /// again, or if wait_timeout_secs is set, until that wait elapses and the<br/>
        /// agent generates a check-in.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SkipTurnToolConfig? SkipTurn { get; init; }
#else
        public global::ElevenLabs.SkipTurnToolConfig? SkipTurn { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SkipTurn))]
#endif
        public bool IsSkipTurn => SkipTurn != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSkipTurn(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SkipTurnToolConfig? value)
        {
            value = SkipTurn;
            return IsSkipTurn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SkipTurnToolConfig PickSkipTurn() => SkipTurn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SkipTurn' but the value was {ToString()}.");

        /// <summary>
        /// Allows the agent to play DTMF tones during a phone call.<br/>
        /// This tool can be used to interact with automated phone systems, such as<br/>
        /// navigating phone menus, entering extensions, or inputting numeric codes.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PlayDTMFToolConfig? PlayKeypadTouchTone { get; init; }
#else
        public global::ElevenLabs.PlayDTMFToolConfig? PlayKeypadTouchTone { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PlayKeypadTouchTone))]
#endif
        public bool IsPlayKeypadTouchTone => PlayKeypadTouchTone != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlayKeypadTouchTone(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PlayDTMFToolConfig? value)
        {
            value = PlayKeypadTouchTone;
            return IsPlayKeypadTouchTone;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PlayDTMFToolConfig PickPlayKeypadTouchTone() => PlayKeypadTouchTone is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PlayKeypadTouchTone' but the value was {ToString()}.");

        /// <summary>
        /// Allows the agent to detect when a voicemail system is encountered.<br/>
        /// This tool should be invoked by the LLM when it detects that the call has been<br/>
        /// answered by a voicemail system rather than a human. If a voicemail message<br/>
        /// is configured, it will be played; otherwise the call will end immediately.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.VoicemailDetectionToolConfig? VoicemailDetection { get; init; }
#else
        public global::ElevenLabs.VoicemailDetectionToolConfig? VoicemailDetection { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VoicemailDetection))]
#endif
        public bool IsVoicemailDetection => VoicemailDetection != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVoicemailDetection(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.VoicemailDetectionToolConfig? value)
        {
            value = VoicemailDetection;
            return IsVoicemailDetection;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.VoicemailDetectionToolConfig PickVoicemailDetection() => VoicemailDetection is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VoicemailDetection' but the value was {ToString()}.");

        /// <summary>
        /// Allows the agent to update the conversation state (e.g. dynamic variables)<br/>
        /// using user-defined expressions.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateStateToolConfigOutput? UpdateState { get; init; }
#else
        public global::ElevenLabs.UpdateStateToolConfigOutput? UpdateState { get; }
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
            out global::ElevenLabs.UpdateStateToolConfigOutput? value)
        {
            value = UpdateState;
            return IsUpdateState;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateStateToolConfigOutput PickUpdateState() => UpdateState is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateState' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.KnowledgeBaseRagToolConfig? KnowledgeBaseRag { get; init; }
#else
        public global::ElevenLabs.KnowledgeBaseRagToolConfig? KnowledgeBaseRag { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KnowledgeBaseRag))]
#endif
        public bool IsKnowledgeBaseRag => KnowledgeBaseRag != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKnowledgeBaseRag(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.KnowledgeBaseRagToolConfig? value)
        {
            value = KnowledgeBaseRag;
            return IsKnowledgeBaseRag;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseRagToolConfig PickKnowledgeBaseRag() => KnowledgeBaseRag is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KnowledgeBaseRag' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.KnowledgeBaseToolConfig? KnowledgeBase { get; init; }
#else
        public global::ElevenLabs.KnowledgeBaseToolConfig? KnowledgeBase { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KnowledgeBase))]
#endif
        public bool IsKnowledgeBase => KnowledgeBase != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKnowledgeBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.KnowledgeBaseToolConfig? value)
        {
            value = KnowledgeBase;
            return IsKnowledgeBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseToolConfig PickKnowledgeBase() => KnowledgeBase is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KnowledgeBase' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.StartProcedureToolConfig? StartProcedure { get; init; }
#else
        public global::ElevenLabs.StartProcedureToolConfig? StartProcedure { get; }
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
            out global::ElevenLabs.StartProcedureToolConfig? value)
        {
            value = StartProcedure;
            return IsStartProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.StartProcedureToolConfig PickStartProcedure() => StartProcedure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StartProcedure' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.EndProcedureToolConfig? EndProcedure { get; init; }
#else
        public global::ElevenLabs.EndProcedureToolConfig? EndProcedure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndProcedure))]
#endif
        public bool IsEndProcedure => EndProcedure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndProcedure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.EndProcedureToolConfig? value)
        {
            value = EndProcedure;
            return IsEndProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.EndProcedureToolConfig PickEndProcedure() => EndProcedure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndProcedure' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.EndCallToolConfig value) => new Params3((global::ElevenLabs.EndCallToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.EndCallToolConfig?(Params3 @this) => @this.EndCall;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.EndCallToolConfig? value)
        {
            EndCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromEndCall(global::ElevenLabs.EndCallToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.LanguageDetectionToolConfig value) => new Params3((global::ElevenLabs.LanguageDetectionToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.LanguageDetectionToolConfig?(Params3 @this) => @this.LanguageDetection;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.LanguageDetectionToolConfig? value)
        {
            LanguageDetection = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromLanguageDetection(global::ElevenLabs.LanguageDetectionToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.TransferToAgentToolConfigOutput value) => new Params3((global::ElevenLabs.TransferToAgentToolConfigOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToAgentToolConfigOutput?(Params3 @this) => @this.TransferToAgent;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.TransferToAgentToolConfigOutput? value)
        {
            TransferToAgent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromTransferToAgent(global::ElevenLabs.TransferToAgentToolConfigOutput? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.TransferToNumberToolConfigOutput value) => new Params3((global::ElevenLabs.TransferToNumberToolConfigOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToNumberToolConfigOutput?(Params3 @this) => @this.TransferToNumber;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.TransferToNumberToolConfigOutput? value)
        {
            TransferToNumber = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromTransferToNumber(global::ElevenLabs.TransferToNumberToolConfigOutput? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.SkipTurnToolConfig value) => new Params3((global::ElevenLabs.SkipTurnToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SkipTurnToolConfig?(Params3 @this) => @this.SkipTurn;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.SkipTurnToolConfig? value)
        {
            SkipTurn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromSkipTurn(global::ElevenLabs.SkipTurnToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.PlayDTMFToolConfig value) => new Params3((global::ElevenLabs.PlayDTMFToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PlayDTMFToolConfig?(Params3 @this) => @this.PlayKeypadTouchTone;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.PlayDTMFToolConfig? value)
        {
            PlayKeypadTouchTone = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromPlayKeypadTouchTone(global::ElevenLabs.PlayDTMFToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.VoicemailDetectionToolConfig value) => new Params3((global::ElevenLabs.VoicemailDetectionToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.VoicemailDetectionToolConfig?(Params3 @this) => @this.VoicemailDetection;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.VoicemailDetectionToolConfig? value)
        {
            VoicemailDetection = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromVoicemailDetection(global::ElevenLabs.VoicemailDetectionToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.UpdateStateToolConfigOutput value) => new Params3((global::ElevenLabs.UpdateStateToolConfigOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateStateToolConfigOutput?(Params3 @this) => @this.UpdateState;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.UpdateStateToolConfigOutput? value)
        {
            UpdateState = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromUpdateState(global::ElevenLabs.UpdateStateToolConfigOutput? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.KnowledgeBaseRagToolConfig value) => new Params3((global::ElevenLabs.KnowledgeBaseRagToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.KnowledgeBaseRagToolConfig?(Params3 @this) => @this.KnowledgeBaseRag;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.KnowledgeBaseRagToolConfig? value)
        {
            KnowledgeBaseRag = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromKnowledgeBaseRag(global::ElevenLabs.KnowledgeBaseRagToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.KnowledgeBaseToolConfig value) => new Params3((global::ElevenLabs.KnowledgeBaseToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.KnowledgeBaseToolConfig?(Params3 @this) => @this.KnowledgeBase;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.KnowledgeBaseToolConfig? value)
        {
            KnowledgeBase = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromKnowledgeBase(global::ElevenLabs.KnowledgeBaseToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.StartProcedureToolConfig value) => new Params3((global::ElevenLabs.StartProcedureToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.StartProcedureToolConfig?(Params3 @this) => @this.StartProcedure;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.StartProcedureToolConfig? value)
        {
            StartProcedure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromStartProcedure(global::ElevenLabs.StartProcedureToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Params3(global::ElevenLabs.EndProcedureToolConfig value) => new Params3((global::ElevenLabs.EndProcedureToolConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.EndProcedureToolConfig?(Params3 @this) => @this.EndProcedure;

        /// <summary>
        ///
        /// </summary>
        public Params3(global::ElevenLabs.EndProcedureToolConfig? value)
        {
            EndProcedure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Params3 FromEndProcedure(global::ElevenLabs.EndProcedureToolConfig? value) => new Params3(value);

        /// <summary>
        ///
        /// </summary>
        public Params3(
            global::ElevenLabs.SystemToolConfigOutputParamsDiscriminatorSystemToolType? systemToolType,
            global::ElevenLabs.EndCallToolConfig? endCall,
            global::ElevenLabs.LanguageDetectionToolConfig? languageDetection,
            global::ElevenLabs.TransferToAgentToolConfigOutput? transferToAgent,
            global::ElevenLabs.TransferToNumberToolConfigOutput? transferToNumber,
            global::ElevenLabs.SkipTurnToolConfig? skipTurn,
            global::ElevenLabs.PlayDTMFToolConfig? playKeypadTouchTone,
            global::ElevenLabs.VoicemailDetectionToolConfig? voicemailDetection,
            global::ElevenLabs.UpdateStateToolConfigOutput? updateState,
            global::ElevenLabs.KnowledgeBaseRagToolConfig? knowledgeBaseRag,
            global::ElevenLabs.KnowledgeBaseToolConfig? knowledgeBase,
            global::ElevenLabs.StartProcedureToolConfig? startProcedure,
            global::ElevenLabs.EndProcedureToolConfig? endProcedure
            )
        {
            SystemToolType = systemToolType;

            EndCall = endCall;
            LanguageDetection = languageDetection;
            TransferToAgent = transferToAgent;
            TransferToNumber = transferToNumber;
            SkipTurn = skipTurn;
            PlayKeypadTouchTone = playKeypadTouchTone;
            VoicemailDetection = voicemailDetection;
            UpdateState = updateState;
            KnowledgeBaseRag = knowledgeBaseRag;
            KnowledgeBase = knowledgeBase;
            StartProcedure = startProcedure;
            EndProcedure = endProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EndProcedure as object ??
            StartProcedure as object ??
            KnowledgeBase as object ??
            KnowledgeBaseRag as object ??
            UpdateState as object ??
            VoicemailDetection as object ??
            PlayKeypadTouchTone as object ??
            SkipTurn as object ??
            TransferToNumber as object ??
            TransferToAgent as object ??
            LanguageDetection as object ??
            EndCall as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            EndCall?.ToString() ??
            LanguageDetection?.ToString() ??
            TransferToAgent?.ToString() ??
            TransferToNumber?.ToString() ??
            SkipTurn?.ToString() ??
            PlayKeypadTouchTone?.ToString() ??
            VoicemailDetection?.ToString() ??
            UpdateState?.ToString() ??
            KnowledgeBaseRag?.ToString() ??
            KnowledgeBase?.ToString() ??
            StartProcedure?.ToString() ??
            EndProcedure?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && IsKnowledgeBase && !IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && IsStartProcedure && !IsEndProcedure || !IsEndCall && !IsLanguageDetection && !IsTransferToAgent && !IsTransferToNumber && !IsSkipTurn && !IsPlayKeypadTouchTone && !IsVoicemailDetection && !IsUpdateState && !IsKnowledgeBaseRag && !IsKnowledgeBase && !IsStartProcedure && IsEndProcedure;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.EndCallToolConfig, TResult>? endCall = null,
            global::System.Func<global::ElevenLabs.LanguageDetectionToolConfig, TResult>? languageDetection = null,
            global::System.Func<global::ElevenLabs.TransferToAgentToolConfigOutput, TResult>? transferToAgent = null,
            global::System.Func<global::ElevenLabs.TransferToNumberToolConfigOutput, TResult>? transferToNumber = null,
            global::System.Func<global::ElevenLabs.SkipTurnToolConfig, TResult>? skipTurn = null,
            global::System.Func<global::ElevenLabs.PlayDTMFToolConfig, TResult>? playKeypadTouchTone = null,
            global::System.Func<global::ElevenLabs.VoicemailDetectionToolConfig, TResult>? voicemailDetection = null,
            global::System.Func<global::ElevenLabs.UpdateStateToolConfigOutput, TResult>? updateState = null,
            global::System.Func<global::ElevenLabs.KnowledgeBaseRagToolConfig, TResult>? knowledgeBaseRag = null,
            global::System.Func<global::ElevenLabs.KnowledgeBaseToolConfig, TResult>? knowledgeBase = null,
            global::System.Func<global::ElevenLabs.StartProcedureToolConfig, TResult>? startProcedure = null,
            global::System.Func<global::ElevenLabs.EndProcedureToolConfig, TResult>? endProcedure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndCall is { } __value0 && endCall != null)
            {
                return endCall(__value0);
            }
            else if (LanguageDetection is { } __value1 && languageDetection != null)
            {
                return languageDetection(__value1);
            }
            else if (TransferToAgent is { } __value2 && transferToAgent != null)
            {
                return transferToAgent(__value2);
            }
            else if (TransferToNumber is { } __value3 && transferToNumber != null)
            {
                return transferToNumber(__value3);
            }
            else if (SkipTurn is { } __value4 && skipTurn != null)
            {
                return skipTurn(__value4);
            }
            else if (PlayKeypadTouchTone is { } __value5 && playKeypadTouchTone != null)
            {
                return playKeypadTouchTone(__value5);
            }
            else if (VoicemailDetection is { } __value6 && voicemailDetection != null)
            {
                return voicemailDetection(__value6);
            }
            else if (UpdateState is { } __value7 && updateState != null)
            {
                return updateState(__value7);
            }
            else if (KnowledgeBaseRag is { } __value8 && knowledgeBaseRag != null)
            {
                return knowledgeBaseRag(__value8);
            }
            else if (KnowledgeBase is { } __value9 && knowledgeBase != null)
            {
                return knowledgeBase(__value9);
            }
            else if (StartProcedure is { } __value10 && startProcedure != null)
            {
                return startProcedure(__value10);
            }
            else if (EndProcedure is { } __value11 && endProcedure != null)
            {
                return endProcedure(__value11);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.EndCallToolConfig>? endCall = null,

            global::System.Action<global::ElevenLabs.LanguageDetectionToolConfig>? languageDetection = null,

            global::System.Action<global::ElevenLabs.TransferToAgentToolConfigOutput>? transferToAgent = null,

            global::System.Action<global::ElevenLabs.TransferToNumberToolConfigOutput>? transferToNumber = null,

            global::System.Action<global::ElevenLabs.SkipTurnToolConfig>? skipTurn = null,

            global::System.Action<global::ElevenLabs.PlayDTMFToolConfig>? playKeypadTouchTone = null,

            global::System.Action<global::ElevenLabs.VoicemailDetectionToolConfig>? voicemailDetection = null,

            global::System.Action<global::ElevenLabs.UpdateStateToolConfigOutput>? updateState = null,

            global::System.Action<global::ElevenLabs.KnowledgeBaseRagToolConfig>? knowledgeBaseRag = null,

            global::System.Action<global::ElevenLabs.KnowledgeBaseToolConfig>? knowledgeBase = null,

            global::System.Action<global::ElevenLabs.StartProcedureToolConfig>? startProcedure = null,

            global::System.Action<global::ElevenLabs.EndProcedureToolConfig>? endProcedure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndCall is { } __value0)
            {
                endCall?.Invoke(__value0);
            }
            else if (LanguageDetection is { } __value1)
            {
                languageDetection?.Invoke(__value1);
            }
            else if (TransferToAgent is { } __value2)
            {
                transferToAgent?.Invoke(__value2);
            }
            else if (TransferToNumber is { } __value3)
            {
                transferToNumber?.Invoke(__value3);
            }
            else if (SkipTurn is { } __value4)
            {
                skipTurn?.Invoke(__value4);
            }
            else if (PlayKeypadTouchTone is { } __value5)
            {
                playKeypadTouchTone?.Invoke(__value5);
            }
            else if (VoicemailDetection is { } __value6)
            {
                voicemailDetection?.Invoke(__value6);
            }
            else if (UpdateState is { } __value7)
            {
                updateState?.Invoke(__value7);
            }
            else if (KnowledgeBaseRag is { } __value8)
            {
                knowledgeBaseRag?.Invoke(__value8);
            }
            else if (KnowledgeBase is { } __value9)
            {
                knowledgeBase?.Invoke(__value9);
            }
            else if (StartProcedure is { } __value10)
            {
                startProcedure?.Invoke(__value10);
            }
            else if (EndProcedure is { } __value11)
            {
                endProcedure?.Invoke(__value11);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.EndCallToolConfig>? endCall = null,
            global::System.Action<global::ElevenLabs.LanguageDetectionToolConfig>? languageDetection = null,
            global::System.Action<global::ElevenLabs.TransferToAgentToolConfigOutput>? transferToAgent = null,
            global::System.Action<global::ElevenLabs.TransferToNumberToolConfigOutput>? transferToNumber = null,
            global::System.Action<global::ElevenLabs.SkipTurnToolConfig>? skipTurn = null,
            global::System.Action<global::ElevenLabs.PlayDTMFToolConfig>? playKeypadTouchTone = null,
            global::System.Action<global::ElevenLabs.VoicemailDetectionToolConfig>? voicemailDetection = null,
            global::System.Action<global::ElevenLabs.UpdateStateToolConfigOutput>? updateState = null,
            global::System.Action<global::ElevenLabs.KnowledgeBaseRagToolConfig>? knowledgeBaseRag = null,
            global::System.Action<global::ElevenLabs.KnowledgeBaseToolConfig>? knowledgeBase = null,
            global::System.Action<global::ElevenLabs.StartProcedureToolConfig>? startProcedure = null,
            global::System.Action<global::ElevenLabs.EndProcedureToolConfig>? endProcedure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndCall is { } __value0)
            {
                endCall?.Invoke(__value0);
            }
            else if (LanguageDetection is { } __value1)
            {
                languageDetection?.Invoke(__value1);
            }
            else if (TransferToAgent is { } __value2)
            {
                transferToAgent?.Invoke(__value2);
            }
            else if (TransferToNumber is { } __value3)
            {
                transferToNumber?.Invoke(__value3);
            }
            else if (SkipTurn is { } __value4)
            {
                skipTurn?.Invoke(__value4);
            }
            else if (PlayKeypadTouchTone is { } __value5)
            {
                playKeypadTouchTone?.Invoke(__value5);
            }
            else if (VoicemailDetection is { } __value6)
            {
                voicemailDetection?.Invoke(__value6);
            }
            else if (UpdateState is { } __value7)
            {
                updateState?.Invoke(__value7);
            }
            else if (KnowledgeBaseRag is { } __value8)
            {
                knowledgeBaseRag?.Invoke(__value8);
            }
            else if (KnowledgeBase is { } __value9)
            {
                knowledgeBase?.Invoke(__value9);
            }
            else if (StartProcedure is { } __value10)
            {
                startProcedure?.Invoke(__value10);
            }
            else if (EndProcedure is { } __value11)
            {
                endProcedure?.Invoke(__value11);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                EndCall,
                typeof(global::ElevenLabs.EndCallToolConfig),
                LanguageDetection,
                typeof(global::ElevenLabs.LanguageDetectionToolConfig),
                TransferToAgent,
                typeof(global::ElevenLabs.TransferToAgentToolConfigOutput),
                TransferToNumber,
                typeof(global::ElevenLabs.TransferToNumberToolConfigOutput),
                SkipTurn,
                typeof(global::ElevenLabs.SkipTurnToolConfig),
                PlayKeypadTouchTone,
                typeof(global::ElevenLabs.PlayDTMFToolConfig),
                VoicemailDetection,
                typeof(global::ElevenLabs.VoicemailDetectionToolConfig),
                UpdateState,
                typeof(global::ElevenLabs.UpdateStateToolConfigOutput),
                KnowledgeBaseRag,
                typeof(global::ElevenLabs.KnowledgeBaseRagToolConfig),
                KnowledgeBase,
                typeof(global::ElevenLabs.KnowledgeBaseToolConfig),
                StartProcedure,
                typeof(global::ElevenLabs.StartProcedureToolConfig),
                EndProcedure,
                typeof(global::ElevenLabs.EndProcedureToolConfig),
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
        public bool Equals(Params3 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.EndCallToolConfig?>.Default.Equals(EndCall, other.EndCall) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.LanguageDetectionToolConfig?>.Default.Equals(LanguageDetection, other.LanguageDetection) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToAgentToolConfigOutput?>.Default.Equals(TransferToAgent, other.TransferToAgent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToNumberToolConfigOutput?>.Default.Equals(TransferToNumber, other.TransferToNumber) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SkipTurnToolConfig?>.Default.Equals(SkipTurn, other.SkipTurn) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PlayDTMFToolConfig?>.Default.Equals(PlayKeypadTouchTone, other.PlayKeypadTouchTone) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.VoicemailDetectionToolConfig?>.Default.Equals(VoicemailDetection, other.VoicemailDetection) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateStateToolConfigOutput?>.Default.Equals(UpdateState, other.UpdateState) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.KnowledgeBaseRagToolConfig?>.Default.Equals(KnowledgeBaseRag, other.KnowledgeBaseRag) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.KnowledgeBaseToolConfig?>.Default.Equals(KnowledgeBase, other.KnowledgeBase) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.StartProcedureToolConfig?>.Default.Equals(StartProcedure, other.StartProcedure) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.EndProcedureToolConfig?>.Default.Equals(EndProcedure, other.EndProcedure)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Params3 obj1, Params3 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Params3>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Params3 obj1, Params3 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Params3 o && Equals(o);
        }
    }
}
