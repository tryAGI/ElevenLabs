#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ResultVariant12 : global::System.IEquatable<ResultVariant12>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ConversationHistoryTranscriptSystemToolResultCommonModelOutputResultVariant1DiscriminatorResultType? ResultType { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.EndCallToolResultModel? EndCallSuccess { get; init; }
#else
        public global::ElevenLabs.EndCallToolResultModel? EndCallSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndCallSuccess))]
#endif
        public bool IsEndCallSuccess => EndCallSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndCallSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.EndCallToolResultModel? value)
        {
            value = EndCallSuccess;
            return IsEndCallSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.EndCallToolResultModel PickEndCallSuccess() => EndCallSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndCallSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.LanguageDetectionToolResultModel? LanguageDetectionSuccess { get; init; }
#else
        public global::ElevenLabs.LanguageDetectionToolResultModel? LanguageDetectionSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LanguageDetectionSuccess))]
#endif
        public bool IsLanguageDetectionSuccess => LanguageDetectionSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLanguageDetectionSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.LanguageDetectionToolResultModel? value)
        {
            value = LanguageDetectionSuccess;
            return IsLanguageDetectionSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.LanguageDetectionToolResultModel PickLanguageDetectionSuccess() => LanguageDetectionSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LanguageDetectionSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput? TransferToAgentSuccess { get; init; }
#else
        public global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput? TransferToAgentSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToAgentSuccess))]
#endif
        public bool IsTransferToAgentSuccess => TransferToAgentSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToAgentSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput? value)
        {
            value = TransferToAgentSuccess;
            return IsTransferToAgentSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput PickTransferToAgentSuccess() => TransferToAgentSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToAgentSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToAgentToolResultErrorModel? TransferToAgentError { get; init; }
#else
        public global::ElevenLabs.TransferToAgentToolResultErrorModel? TransferToAgentError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToAgentError))]
#endif
        public bool IsTransferToAgentError => TransferToAgentError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToAgentError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToAgentToolResultErrorModel? value)
        {
            value = TransferToAgentError;
            return IsTransferToAgentError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToAgentToolResultErrorModel PickTransferToAgentError() => TransferToAgentError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToAgentError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToNumberResultTwilioSuccessModel? TransferToNumberTwilioSuccess { get; init; }
#else
        public global::ElevenLabs.TransferToNumberResultTwilioSuccessModel? TransferToNumberTwilioSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToNumberTwilioSuccess))]
#endif
        public bool IsTransferToNumberTwilioSuccess => TransferToNumberTwilioSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToNumberTwilioSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToNumberResultTwilioSuccessModel? value)
        {
            value = TransferToNumberTwilioSuccess;
            return IsTransferToNumberTwilioSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToNumberResultTwilioSuccessModel PickTransferToNumberTwilioSuccess() => TransferToNumberTwilioSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToNumberTwilioSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToNumberResultSipSuccessModel? TransferToNumberSipSuccess { get; init; }
#else
        public global::ElevenLabs.TransferToNumberResultSipSuccessModel? TransferToNumberSipSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToNumberSipSuccess))]
#endif
        public bool IsTransferToNumberSipSuccess => TransferToNumberSipSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToNumberSipSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToNumberResultSipSuccessModel? value)
        {
            value = TransferToNumberSipSuccess;
            return IsTransferToNumberSipSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToNumberResultSipSuccessModel PickTransferToNumberSipSuccess() => TransferToNumberSipSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToNumberSipSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToNumberResultExotelSuccessModel? TransferToNumberExotelSuccess { get; init; }
#else
        public global::ElevenLabs.TransferToNumberResultExotelSuccessModel? TransferToNumberExotelSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToNumberExotelSuccess))]
#endif
        public bool IsTransferToNumberExotelSuccess => TransferToNumberExotelSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToNumberExotelSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToNumberResultExotelSuccessModel? value)
        {
            value = TransferToNumberExotelSuccess;
            return IsTransferToNumberExotelSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToNumberResultExotelSuccessModel PickTransferToNumberExotelSuccess() => TransferToNumberExotelSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToNumberExotelSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel? TransferToNumberAmazonConnectSuccess { get; init; }
#else
        public global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel? TransferToNumberAmazonConnectSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToNumberAmazonConnectSuccess))]
#endif
        public bool IsTransferToNumberAmazonConnectSuccess => TransferToNumberAmazonConnectSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToNumberAmazonConnectSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel? value)
        {
            value = TransferToNumberAmazonConnectSuccess;
            return IsTransferToNumberAmazonConnectSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel PickTransferToNumberAmazonConnectSuccess() => TransferToNumberAmazonConnectSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToNumberAmazonConnectSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TransferToNumberResultErrorModel? TransferToNumberError { get; init; }
#else
        public global::ElevenLabs.TransferToNumberResultErrorModel? TransferToNumberError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TransferToNumberError))]
#endif
        public bool IsTransferToNumberError => TransferToNumberError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTransferToNumberError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TransferToNumberResultErrorModel? value)
        {
            value = TransferToNumberError;
            return IsTransferToNumberError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TransferToNumberResultErrorModel PickTransferToNumberError() => TransferToNumberError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TransferToNumberError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.SkipTurnToolResponseModel? SkipTurnSuccess { get; init; }
#else
        public global::ElevenLabs.SkipTurnToolResponseModel? SkipTurnSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SkipTurnSuccess))]
#endif
        public bool IsSkipTurnSuccess => SkipTurnSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSkipTurnSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.SkipTurnToolResponseModel? value)
        {
            value = SkipTurnSuccess;
            return IsSkipTurnSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.SkipTurnToolResponseModel PickSkipTurnSuccess() => SkipTurnSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SkipTurnSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PlayDTMFResultSuccessModel? PlayDtmfSuccess { get; init; }
#else
        public global::ElevenLabs.PlayDTMFResultSuccessModel? PlayDtmfSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PlayDtmfSuccess))]
#endif
        public bool IsPlayDtmfSuccess => PlayDtmfSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlayDtmfSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PlayDTMFResultSuccessModel? value)
        {
            value = PlayDtmfSuccess;
            return IsPlayDtmfSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PlayDTMFResultSuccessModel PickPlayDtmfSuccess() => PlayDtmfSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PlayDtmfSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.PlayDTMFResultErrorModel? PlayDtmfError { get; init; }
#else
        public global::ElevenLabs.PlayDTMFResultErrorModel? PlayDtmfError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PlayDtmfError))]
#endif
        public bool IsPlayDtmfError => PlayDtmfError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlayDtmfError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.PlayDTMFResultErrorModel? value)
        {
            value = PlayDtmfError;
            return IsPlayDtmfError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.PlayDTMFResultErrorModel PickPlayDtmfError() => PlayDtmfError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PlayDtmfError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.VoiceMailDetectionResultSuccessModel? VoicemailDetectionSuccess { get; init; }
#else
        public global::ElevenLabs.VoiceMailDetectionResultSuccessModel? VoicemailDetectionSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VoicemailDetectionSuccess))]
#endif
        public bool IsVoicemailDetectionSuccess => VoicemailDetectionSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVoicemailDetectionSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.VoiceMailDetectionResultSuccessModel? value)
        {
            value = VoicemailDetectionSuccess;
            return IsVoicemailDetectionSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.VoiceMailDetectionResultSuccessModel PickVoicemailDetectionSuccess() => VoicemailDetectionSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VoicemailDetectionSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TestToolResultModel? TestingToolResult { get; init; }
#else
        public global::ElevenLabs.TestToolResultModel? TestingToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TestingToolResult))]
#endif
        public bool IsTestingToolResult => TestingToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTestingToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TestToolResultModel? value)
        {
            value = TestingToolResult;
            return IsTestingToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TestToolResultModel PickTestingToolResult() => TestingToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TestingToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateStateToolSuccessModelOutput? UpdateStateSuccess { get; init; }
#else
        public global::ElevenLabs.UpdateStateToolSuccessModelOutput? UpdateStateSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateStateSuccess))]
#endif
        public bool IsUpdateStateSuccess => UpdateStateSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateStateSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateStateToolSuccessModelOutput? value)
        {
            value = UpdateStateSuccess;
            return IsUpdateStateSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateStateToolSuccessModelOutput PickUpdateStateSuccess() => UpdateStateSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateStateSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.UpdateStateToolErrorModelOutput? UpdateStateError { get; init; }
#else
        public global::ElevenLabs.UpdateStateToolErrorModelOutput? UpdateStateError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateStateError))]
#endif
        public bool IsUpdateStateError => UpdateStateError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateStateError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.UpdateStateToolErrorModelOutput? value)
        {
            value = UpdateStateError;
            return IsUpdateStateError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.UpdateStateToolErrorModelOutput PickUpdateStateError() => UpdateStateError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateStateError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.KnowledgeBaseRagToolResultModel? KnowledgeBaseRagSuccess { get; init; }
#else
        public global::ElevenLabs.KnowledgeBaseRagToolResultModel? KnowledgeBaseRagSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KnowledgeBaseRagSuccess))]
#endif
        public bool IsKnowledgeBaseRagSuccess => KnowledgeBaseRagSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKnowledgeBaseRagSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.KnowledgeBaseRagToolResultModel? value)
        {
            value = KnowledgeBaseRagSuccess;
            return IsKnowledgeBaseRagSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseRagToolResultModel PickKnowledgeBaseRagSuccess() => KnowledgeBaseRagSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KnowledgeBaseRagSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.KnowledgeBaseToolResultModel? KnowledgeBaseSuccess { get; init; }
#else
        public global::ElevenLabs.KnowledgeBaseToolResultModel? KnowledgeBaseSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KnowledgeBaseSuccess))]
#endif
        public bool IsKnowledgeBaseSuccess => KnowledgeBaseSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKnowledgeBaseSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.KnowledgeBaseToolResultModel? value)
        {
            value = KnowledgeBaseSuccess;
            return IsKnowledgeBaseSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseToolResultModel PickKnowledgeBaseSuccess() => KnowledgeBaseSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KnowledgeBaseSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.StartProcedureToolResultSuccessModel? StartProcedureSuccess { get; init; }
#else
        public global::ElevenLabs.StartProcedureToolResultSuccessModel? StartProcedureSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StartProcedureSuccess))]
#endif
        public bool IsStartProcedureSuccess => StartProcedureSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStartProcedureSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.StartProcedureToolResultSuccessModel? value)
        {
            value = StartProcedureSuccess;
            return IsStartProcedureSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.StartProcedureToolResultSuccessModel PickStartProcedureSuccess() => StartProcedureSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StartProcedureSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.StartProcedureToolResultErrorModel? StartProcedureError { get; init; }
#else
        public global::ElevenLabs.StartProcedureToolResultErrorModel? StartProcedureError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StartProcedureError))]
#endif
        public bool IsStartProcedureError => StartProcedureError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStartProcedureError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.StartProcedureToolResultErrorModel? value)
        {
            value = StartProcedureError;
            return IsStartProcedureError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.StartProcedureToolResultErrorModel PickStartProcedureError() => StartProcedureError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StartProcedureError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.EndProcedureToolResultSuccessModel? EndProcedureSuccess { get; init; }
#else
        public global::ElevenLabs.EndProcedureToolResultSuccessModel? EndProcedureSuccess { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndProcedureSuccess))]
#endif
        public bool IsEndProcedureSuccess => EndProcedureSuccess != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndProcedureSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.EndProcedureToolResultSuccessModel? value)
        {
            value = EndProcedureSuccess;
            return IsEndProcedureSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.EndProcedureToolResultSuccessModel PickEndProcedureSuccess() => EndProcedureSuccess is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndProcedureSuccess' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.EndProcedureToolResultErrorModel? EndProcedureError { get; init; }
#else
        public global::ElevenLabs.EndProcedureToolResultErrorModel? EndProcedureError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndProcedureError))]
#endif
        public bool IsEndProcedureError => EndProcedureError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndProcedureError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.EndProcedureToolResultErrorModel? value)
        {
            value = EndProcedureError;
            return IsEndProcedureError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.EndProcedureToolResultErrorModel PickEndProcedureError() => EndProcedureError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndProcedureError' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.DummyToolResultModel? Dummy { get; init; }
#else
        public global::ElevenLabs.DummyToolResultModel? Dummy { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Dummy))]
#endif
        public bool IsDummy => Dummy != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDummy(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.DummyToolResultModel? value)
        {
            value = Dummy;
            return IsDummy;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.DummyToolResultModel PickDummy() => Dummy is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Dummy' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.EndCallToolResultModel value) => new ResultVariant12((global::ElevenLabs.EndCallToolResultModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.EndCallToolResultModel?(ResultVariant12 @this) => @this.EndCallSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.EndCallToolResultModel? value)
        {
            EndCallSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromEndCallSuccess(global::ElevenLabs.EndCallToolResultModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.LanguageDetectionToolResultModel value) => new ResultVariant12((global::ElevenLabs.LanguageDetectionToolResultModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.LanguageDetectionToolResultModel?(ResultVariant12 @this) => @this.LanguageDetectionSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.LanguageDetectionToolResultModel? value)
        {
            LanguageDetectionSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromLanguageDetectionSuccess(global::ElevenLabs.LanguageDetectionToolResultModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput value) => new ResultVariant12((global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput?(ResultVariant12 @this) => @this.TransferToAgentSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput? value)
        {
            TransferToAgentSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToAgentSuccess(global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToAgentToolResultErrorModel value) => new ResultVariant12((global::ElevenLabs.TransferToAgentToolResultErrorModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToAgentToolResultErrorModel?(ResultVariant12 @this) => @this.TransferToAgentError;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToAgentToolResultErrorModel? value)
        {
            TransferToAgentError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToAgentError(global::ElevenLabs.TransferToAgentToolResultErrorModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToNumberResultTwilioSuccessModel value) => new ResultVariant12((global::ElevenLabs.TransferToNumberResultTwilioSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToNumberResultTwilioSuccessModel?(ResultVariant12 @this) => @this.TransferToNumberTwilioSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToNumberResultTwilioSuccessModel? value)
        {
            TransferToNumberTwilioSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToNumberTwilioSuccess(global::ElevenLabs.TransferToNumberResultTwilioSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToNumberResultSipSuccessModel value) => new ResultVariant12((global::ElevenLabs.TransferToNumberResultSipSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToNumberResultSipSuccessModel?(ResultVariant12 @this) => @this.TransferToNumberSipSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToNumberResultSipSuccessModel? value)
        {
            TransferToNumberSipSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToNumberSipSuccess(global::ElevenLabs.TransferToNumberResultSipSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToNumberResultExotelSuccessModel value) => new ResultVariant12((global::ElevenLabs.TransferToNumberResultExotelSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToNumberResultExotelSuccessModel?(ResultVariant12 @this) => @this.TransferToNumberExotelSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToNumberResultExotelSuccessModel? value)
        {
            TransferToNumberExotelSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToNumberExotelSuccess(global::ElevenLabs.TransferToNumberResultExotelSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel value) => new ResultVariant12((global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel?(ResultVariant12 @this) => @this.TransferToNumberAmazonConnectSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel? value)
        {
            TransferToNumberAmazonConnectSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToNumberAmazonConnectSuccess(global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TransferToNumberResultErrorModel value) => new ResultVariant12((global::ElevenLabs.TransferToNumberResultErrorModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TransferToNumberResultErrorModel?(ResultVariant12 @this) => @this.TransferToNumberError;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TransferToNumberResultErrorModel? value)
        {
            TransferToNumberError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTransferToNumberError(global::ElevenLabs.TransferToNumberResultErrorModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.SkipTurnToolResponseModel value) => new ResultVariant12((global::ElevenLabs.SkipTurnToolResponseModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.SkipTurnToolResponseModel?(ResultVariant12 @this) => @this.SkipTurnSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.SkipTurnToolResponseModel? value)
        {
            SkipTurnSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromSkipTurnSuccess(global::ElevenLabs.SkipTurnToolResponseModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.PlayDTMFResultSuccessModel value) => new ResultVariant12((global::ElevenLabs.PlayDTMFResultSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PlayDTMFResultSuccessModel?(ResultVariant12 @this) => @this.PlayDtmfSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.PlayDTMFResultSuccessModel? value)
        {
            PlayDtmfSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromPlayDtmfSuccess(global::ElevenLabs.PlayDTMFResultSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.PlayDTMFResultErrorModel value) => new ResultVariant12((global::ElevenLabs.PlayDTMFResultErrorModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.PlayDTMFResultErrorModel?(ResultVariant12 @this) => @this.PlayDtmfError;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.PlayDTMFResultErrorModel? value)
        {
            PlayDtmfError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromPlayDtmfError(global::ElevenLabs.PlayDTMFResultErrorModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.VoiceMailDetectionResultSuccessModel value) => new ResultVariant12((global::ElevenLabs.VoiceMailDetectionResultSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.VoiceMailDetectionResultSuccessModel?(ResultVariant12 @this) => @this.VoicemailDetectionSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.VoiceMailDetectionResultSuccessModel? value)
        {
            VoicemailDetectionSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromVoicemailDetectionSuccess(global::ElevenLabs.VoiceMailDetectionResultSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.TestToolResultModel value) => new ResultVariant12((global::ElevenLabs.TestToolResultModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TestToolResultModel?(ResultVariant12 @this) => @this.TestingToolResult;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.TestToolResultModel? value)
        {
            TestingToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromTestingToolResult(global::ElevenLabs.TestToolResultModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.UpdateStateToolSuccessModelOutput value) => new ResultVariant12((global::ElevenLabs.UpdateStateToolSuccessModelOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateStateToolSuccessModelOutput?(ResultVariant12 @this) => @this.UpdateStateSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.UpdateStateToolSuccessModelOutput? value)
        {
            UpdateStateSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromUpdateStateSuccess(global::ElevenLabs.UpdateStateToolSuccessModelOutput? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.UpdateStateToolErrorModelOutput value) => new ResultVariant12((global::ElevenLabs.UpdateStateToolErrorModelOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.UpdateStateToolErrorModelOutput?(ResultVariant12 @this) => @this.UpdateStateError;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.UpdateStateToolErrorModelOutput? value)
        {
            UpdateStateError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromUpdateStateError(global::ElevenLabs.UpdateStateToolErrorModelOutput? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.KnowledgeBaseRagToolResultModel value) => new ResultVariant12((global::ElevenLabs.KnowledgeBaseRagToolResultModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.KnowledgeBaseRagToolResultModel?(ResultVariant12 @this) => @this.KnowledgeBaseRagSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.KnowledgeBaseRagToolResultModel? value)
        {
            KnowledgeBaseRagSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromKnowledgeBaseRagSuccess(global::ElevenLabs.KnowledgeBaseRagToolResultModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.KnowledgeBaseToolResultModel value) => new ResultVariant12((global::ElevenLabs.KnowledgeBaseToolResultModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.KnowledgeBaseToolResultModel?(ResultVariant12 @this) => @this.KnowledgeBaseSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.KnowledgeBaseToolResultModel? value)
        {
            KnowledgeBaseSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromKnowledgeBaseSuccess(global::ElevenLabs.KnowledgeBaseToolResultModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.StartProcedureToolResultSuccessModel value) => new ResultVariant12((global::ElevenLabs.StartProcedureToolResultSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.StartProcedureToolResultSuccessModel?(ResultVariant12 @this) => @this.StartProcedureSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.StartProcedureToolResultSuccessModel? value)
        {
            StartProcedureSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromStartProcedureSuccess(global::ElevenLabs.StartProcedureToolResultSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.StartProcedureToolResultErrorModel value) => new ResultVariant12((global::ElevenLabs.StartProcedureToolResultErrorModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.StartProcedureToolResultErrorModel?(ResultVariant12 @this) => @this.StartProcedureError;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.StartProcedureToolResultErrorModel? value)
        {
            StartProcedureError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromStartProcedureError(global::ElevenLabs.StartProcedureToolResultErrorModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.EndProcedureToolResultSuccessModel value) => new ResultVariant12((global::ElevenLabs.EndProcedureToolResultSuccessModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.EndProcedureToolResultSuccessModel?(ResultVariant12 @this) => @this.EndProcedureSuccess;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.EndProcedureToolResultSuccessModel? value)
        {
            EndProcedureSuccess = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromEndProcedureSuccess(global::ElevenLabs.EndProcedureToolResultSuccessModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.EndProcedureToolResultErrorModel value) => new ResultVariant12((global::ElevenLabs.EndProcedureToolResultErrorModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.EndProcedureToolResultErrorModel?(ResultVariant12 @this) => @this.EndProcedureError;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.EndProcedureToolResultErrorModel? value)
        {
            EndProcedureError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromEndProcedureError(global::ElevenLabs.EndProcedureToolResultErrorModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResultVariant12(global::ElevenLabs.DummyToolResultModel value) => new ResultVariant12((global::ElevenLabs.DummyToolResultModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.DummyToolResultModel?(ResultVariant12 @this) => @this.Dummy;

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(global::ElevenLabs.DummyToolResultModel? value)
        {
            Dummy = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResultVariant12 FromDummy(global::ElevenLabs.DummyToolResultModel? value) => new ResultVariant12(value);

        /// <summary>
        ///
        /// </summary>
        public ResultVariant12(
            global::ElevenLabs.ConversationHistoryTranscriptSystemToolResultCommonModelOutputResultVariant1DiscriminatorResultType? resultType,
            global::ElevenLabs.EndCallToolResultModel? endCallSuccess,
            global::ElevenLabs.LanguageDetectionToolResultModel? languageDetectionSuccess,
            global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput? transferToAgentSuccess,
            global::ElevenLabs.TransferToAgentToolResultErrorModel? transferToAgentError,
            global::ElevenLabs.TransferToNumberResultTwilioSuccessModel? transferToNumberTwilioSuccess,
            global::ElevenLabs.TransferToNumberResultSipSuccessModel? transferToNumberSipSuccess,
            global::ElevenLabs.TransferToNumberResultExotelSuccessModel? transferToNumberExotelSuccess,
            global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel? transferToNumberAmazonConnectSuccess,
            global::ElevenLabs.TransferToNumberResultErrorModel? transferToNumberError,
            global::ElevenLabs.SkipTurnToolResponseModel? skipTurnSuccess,
            global::ElevenLabs.PlayDTMFResultSuccessModel? playDtmfSuccess,
            global::ElevenLabs.PlayDTMFResultErrorModel? playDtmfError,
            global::ElevenLabs.VoiceMailDetectionResultSuccessModel? voicemailDetectionSuccess,
            global::ElevenLabs.TestToolResultModel? testingToolResult,
            global::ElevenLabs.UpdateStateToolSuccessModelOutput? updateStateSuccess,
            global::ElevenLabs.UpdateStateToolErrorModelOutput? updateStateError,
            global::ElevenLabs.KnowledgeBaseRagToolResultModel? knowledgeBaseRagSuccess,
            global::ElevenLabs.KnowledgeBaseToolResultModel? knowledgeBaseSuccess,
            global::ElevenLabs.StartProcedureToolResultSuccessModel? startProcedureSuccess,
            global::ElevenLabs.StartProcedureToolResultErrorModel? startProcedureError,
            global::ElevenLabs.EndProcedureToolResultSuccessModel? endProcedureSuccess,
            global::ElevenLabs.EndProcedureToolResultErrorModel? endProcedureError,
            global::ElevenLabs.DummyToolResultModel? dummy
            )
        {
            ResultType = resultType;

            EndCallSuccess = endCallSuccess;
            LanguageDetectionSuccess = languageDetectionSuccess;
            TransferToAgentSuccess = transferToAgentSuccess;
            TransferToAgentError = transferToAgentError;
            TransferToNumberTwilioSuccess = transferToNumberTwilioSuccess;
            TransferToNumberSipSuccess = transferToNumberSipSuccess;
            TransferToNumberExotelSuccess = transferToNumberExotelSuccess;
            TransferToNumberAmazonConnectSuccess = transferToNumberAmazonConnectSuccess;
            TransferToNumberError = transferToNumberError;
            SkipTurnSuccess = skipTurnSuccess;
            PlayDtmfSuccess = playDtmfSuccess;
            PlayDtmfError = playDtmfError;
            VoicemailDetectionSuccess = voicemailDetectionSuccess;
            TestingToolResult = testingToolResult;
            UpdateStateSuccess = updateStateSuccess;
            UpdateStateError = updateStateError;
            KnowledgeBaseRagSuccess = knowledgeBaseRagSuccess;
            KnowledgeBaseSuccess = knowledgeBaseSuccess;
            StartProcedureSuccess = startProcedureSuccess;
            StartProcedureError = startProcedureError;
            EndProcedureSuccess = endProcedureSuccess;
            EndProcedureError = endProcedureError;
            Dummy = dummy;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Dummy as object ??
            EndProcedureError as object ??
            EndProcedureSuccess as object ??
            StartProcedureError as object ??
            StartProcedureSuccess as object ??
            KnowledgeBaseSuccess as object ??
            KnowledgeBaseRagSuccess as object ??
            UpdateStateError as object ??
            UpdateStateSuccess as object ??
            TestingToolResult as object ??
            VoicemailDetectionSuccess as object ??
            PlayDtmfError as object ??
            PlayDtmfSuccess as object ??
            SkipTurnSuccess as object ??
            TransferToNumberError as object ??
            TransferToNumberAmazonConnectSuccess as object ??
            TransferToNumberExotelSuccess as object ??
            TransferToNumberSipSuccess as object ??
            TransferToNumberTwilioSuccess as object ??
            TransferToAgentError as object ??
            TransferToAgentSuccess as object ??
            LanguageDetectionSuccess as object ??
            EndCallSuccess as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            EndCallSuccess?.ToString() ??
            LanguageDetectionSuccess?.ToString() ??
            TransferToAgentSuccess?.ToString() ??
            TransferToAgentError?.ToString() ??
            TransferToNumberTwilioSuccess?.ToString() ??
            TransferToNumberSipSuccess?.ToString() ??
            TransferToNumberExotelSuccess?.ToString() ??
            TransferToNumberAmazonConnectSuccess?.ToString() ??
            TransferToNumberError?.ToString() ??
            SkipTurnSuccess?.ToString() ??
            PlayDtmfSuccess?.ToString() ??
            PlayDtmfError?.ToString() ??
            VoicemailDetectionSuccess?.ToString() ??
            TestingToolResult?.ToString() ??
            UpdateStateSuccess?.ToString() ??
            UpdateStateError?.ToString() ??
            KnowledgeBaseRagSuccess?.ToString() ??
            KnowledgeBaseSuccess?.ToString() ??
            StartProcedureSuccess?.ToString() ??
            StartProcedureError?.ToString() ??
            EndProcedureSuccess?.ToString() ??
            EndProcedureError?.ToString() ??
            Dummy?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && IsEndProcedureSuccess && !IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && IsEndProcedureError && !IsDummy || !IsEndCallSuccess && !IsLanguageDetectionSuccess && !IsTransferToAgentSuccess && !IsTransferToAgentError && !IsTransferToNumberTwilioSuccess && !IsTransferToNumberSipSuccess && !IsTransferToNumberExotelSuccess && !IsTransferToNumberAmazonConnectSuccess && !IsTransferToNumberError && !IsSkipTurnSuccess && !IsPlayDtmfSuccess && !IsPlayDtmfError && !IsVoicemailDetectionSuccess && !IsTestingToolResult && !IsUpdateStateSuccess && !IsUpdateStateError && !IsKnowledgeBaseRagSuccess && !IsKnowledgeBaseSuccess && !IsStartProcedureSuccess && !IsStartProcedureError && !IsEndProcedureSuccess && !IsEndProcedureError && IsDummy;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.EndCallToolResultModel, TResult>? endCallSuccess = null,
            global::System.Func<global::ElevenLabs.LanguageDetectionToolResultModel, TResult>? languageDetectionSuccess = null,
            global::System.Func<global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput, TResult>? transferToAgentSuccess = null,
            global::System.Func<global::ElevenLabs.TransferToAgentToolResultErrorModel, TResult>? transferToAgentError = null,
            global::System.Func<global::ElevenLabs.TransferToNumberResultTwilioSuccessModel, TResult>? transferToNumberTwilioSuccess = null,
            global::System.Func<global::ElevenLabs.TransferToNumberResultSipSuccessModel, TResult>? transferToNumberSipSuccess = null,
            global::System.Func<global::ElevenLabs.TransferToNumberResultExotelSuccessModel, TResult>? transferToNumberExotelSuccess = null,
            global::System.Func<global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel, TResult>? transferToNumberAmazonConnectSuccess = null,
            global::System.Func<global::ElevenLabs.TransferToNumberResultErrorModel, TResult>? transferToNumberError = null,
            global::System.Func<global::ElevenLabs.SkipTurnToolResponseModel, TResult>? skipTurnSuccess = null,
            global::System.Func<global::ElevenLabs.PlayDTMFResultSuccessModel, TResult>? playDtmfSuccess = null,
            global::System.Func<global::ElevenLabs.PlayDTMFResultErrorModel, TResult>? playDtmfError = null,
            global::System.Func<global::ElevenLabs.VoiceMailDetectionResultSuccessModel, TResult>? voicemailDetectionSuccess = null,
            global::System.Func<global::ElevenLabs.TestToolResultModel, TResult>? testingToolResult = null,
            global::System.Func<global::ElevenLabs.UpdateStateToolSuccessModelOutput, TResult>? updateStateSuccess = null,
            global::System.Func<global::ElevenLabs.UpdateStateToolErrorModelOutput, TResult>? updateStateError = null,
            global::System.Func<global::ElevenLabs.KnowledgeBaseRagToolResultModel, TResult>? knowledgeBaseRagSuccess = null,
            global::System.Func<global::ElevenLabs.KnowledgeBaseToolResultModel, TResult>? knowledgeBaseSuccess = null,
            global::System.Func<global::ElevenLabs.StartProcedureToolResultSuccessModel, TResult>? startProcedureSuccess = null,
            global::System.Func<global::ElevenLabs.StartProcedureToolResultErrorModel, TResult>? startProcedureError = null,
            global::System.Func<global::ElevenLabs.EndProcedureToolResultSuccessModel, TResult>? endProcedureSuccess = null,
            global::System.Func<global::ElevenLabs.EndProcedureToolResultErrorModel, TResult>? endProcedureError = null,
            global::System.Func<global::ElevenLabs.DummyToolResultModel, TResult>? dummy = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndCallSuccess is { } __value0 && endCallSuccess != null)
            {
                return endCallSuccess(__value0);
            }
            else if (LanguageDetectionSuccess is { } __value1 && languageDetectionSuccess != null)
            {
                return languageDetectionSuccess(__value1);
            }
            else if (TransferToAgentSuccess is { } __value2 && transferToAgentSuccess != null)
            {
                return transferToAgentSuccess(__value2);
            }
            else if (TransferToAgentError is { } __value3 && transferToAgentError != null)
            {
                return transferToAgentError(__value3);
            }
            else if (TransferToNumberTwilioSuccess is { } __value4 && transferToNumberTwilioSuccess != null)
            {
                return transferToNumberTwilioSuccess(__value4);
            }
            else if (TransferToNumberSipSuccess is { } __value5 && transferToNumberSipSuccess != null)
            {
                return transferToNumberSipSuccess(__value5);
            }
            else if (TransferToNumberExotelSuccess is { } __value6 && transferToNumberExotelSuccess != null)
            {
                return transferToNumberExotelSuccess(__value6);
            }
            else if (TransferToNumberAmazonConnectSuccess is { } __value7 && transferToNumberAmazonConnectSuccess != null)
            {
                return transferToNumberAmazonConnectSuccess(__value7);
            }
            else if (TransferToNumberError is { } __value8 && transferToNumberError != null)
            {
                return transferToNumberError(__value8);
            }
            else if (SkipTurnSuccess is { } __value9 && skipTurnSuccess != null)
            {
                return skipTurnSuccess(__value9);
            }
            else if (PlayDtmfSuccess is { } __value10 && playDtmfSuccess != null)
            {
                return playDtmfSuccess(__value10);
            }
            else if (PlayDtmfError is { } __value11 && playDtmfError != null)
            {
                return playDtmfError(__value11);
            }
            else if (VoicemailDetectionSuccess is { } __value12 && voicemailDetectionSuccess != null)
            {
                return voicemailDetectionSuccess(__value12);
            }
            else if (TestingToolResult is { } __value13 && testingToolResult != null)
            {
                return testingToolResult(__value13);
            }
            else if (UpdateStateSuccess is { } __value14 && updateStateSuccess != null)
            {
                return updateStateSuccess(__value14);
            }
            else if (UpdateStateError is { } __value15 && updateStateError != null)
            {
                return updateStateError(__value15);
            }
            else if (KnowledgeBaseRagSuccess is { } __value16 && knowledgeBaseRagSuccess != null)
            {
                return knowledgeBaseRagSuccess(__value16);
            }
            else if (KnowledgeBaseSuccess is { } __value17 && knowledgeBaseSuccess != null)
            {
                return knowledgeBaseSuccess(__value17);
            }
            else if (StartProcedureSuccess is { } __value18 && startProcedureSuccess != null)
            {
                return startProcedureSuccess(__value18);
            }
            else if (StartProcedureError is { } __value19 && startProcedureError != null)
            {
                return startProcedureError(__value19);
            }
            else if (EndProcedureSuccess is { } __value20 && endProcedureSuccess != null)
            {
                return endProcedureSuccess(__value20);
            }
            else if (EndProcedureError is { } __value21 && endProcedureError != null)
            {
                return endProcedureError(__value21);
            }
            else if (Dummy is { } __value22 && dummy != null)
            {
                return dummy(__value22);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.EndCallToolResultModel>? endCallSuccess = null,

            global::System.Action<global::ElevenLabs.LanguageDetectionToolResultModel>? languageDetectionSuccess = null,

            global::System.Action<global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput>? transferToAgentSuccess = null,

            global::System.Action<global::ElevenLabs.TransferToAgentToolResultErrorModel>? transferToAgentError = null,

            global::System.Action<global::ElevenLabs.TransferToNumberResultTwilioSuccessModel>? transferToNumberTwilioSuccess = null,

            global::System.Action<global::ElevenLabs.TransferToNumberResultSipSuccessModel>? transferToNumberSipSuccess = null,

            global::System.Action<global::ElevenLabs.TransferToNumberResultExotelSuccessModel>? transferToNumberExotelSuccess = null,

            global::System.Action<global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel>? transferToNumberAmazonConnectSuccess = null,

            global::System.Action<global::ElevenLabs.TransferToNumberResultErrorModel>? transferToNumberError = null,

            global::System.Action<global::ElevenLabs.SkipTurnToolResponseModel>? skipTurnSuccess = null,

            global::System.Action<global::ElevenLabs.PlayDTMFResultSuccessModel>? playDtmfSuccess = null,

            global::System.Action<global::ElevenLabs.PlayDTMFResultErrorModel>? playDtmfError = null,

            global::System.Action<global::ElevenLabs.VoiceMailDetectionResultSuccessModel>? voicemailDetectionSuccess = null,

            global::System.Action<global::ElevenLabs.TestToolResultModel>? testingToolResult = null,

            global::System.Action<global::ElevenLabs.UpdateStateToolSuccessModelOutput>? updateStateSuccess = null,

            global::System.Action<global::ElevenLabs.UpdateStateToolErrorModelOutput>? updateStateError = null,

            global::System.Action<global::ElevenLabs.KnowledgeBaseRagToolResultModel>? knowledgeBaseRagSuccess = null,

            global::System.Action<global::ElevenLabs.KnowledgeBaseToolResultModel>? knowledgeBaseSuccess = null,

            global::System.Action<global::ElevenLabs.StartProcedureToolResultSuccessModel>? startProcedureSuccess = null,

            global::System.Action<global::ElevenLabs.StartProcedureToolResultErrorModel>? startProcedureError = null,

            global::System.Action<global::ElevenLabs.EndProcedureToolResultSuccessModel>? endProcedureSuccess = null,

            global::System.Action<global::ElevenLabs.EndProcedureToolResultErrorModel>? endProcedureError = null,

            global::System.Action<global::ElevenLabs.DummyToolResultModel>? dummy = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndCallSuccess is { } __value0)
            {
                endCallSuccess?.Invoke(__value0);
            }
            else if (LanguageDetectionSuccess is { } __value1)
            {
                languageDetectionSuccess?.Invoke(__value1);
            }
            else if (TransferToAgentSuccess is { } __value2)
            {
                transferToAgentSuccess?.Invoke(__value2);
            }
            else if (TransferToAgentError is { } __value3)
            {
                transferToAgentError?.Invoke(__value3);
            }
            else if (TransferToNumberTwilioSuccess is { } __value4)
            {
                transferToNumberTwilioSuccess?.Invoke(__value4);
            }
            else if (TransferToNumberSipSuccess is { } __value5)
            {
                transferToNumberSipSuccess?.Invoke(__value5);
            }
            else if (TransferToNumberExotelSuccess is { } __value6)
            {
                transferToNumberExotelSuccess?.Invoke(__value6);
            }
            else if (TransferToNumberAmazonConnectSuccess is { } __value7)
            {
                transferToNumberAmazonConnectSuccess?.Invoke(__value7);
            }
            else if (TransferToNumberError is { } __value8)
            {
                transferToNumberError?.Invoke(__value8);
            }
            else if (SkipTurnSuccess is { } __value9)
            {
                skipTurnSuccess?.Invoke(__value9);
            }
            else if (PlayDtmfSuccess is { } __value10)
            {
                playDtmfSuccess?.Invoke(__value10);
            }
            else if (PlayDtmfError is { } __value11)
            {
                playDtmfError?.Invoke(__value11);
            }
            else if (VoicemailDetectionSuccess is { } __value12)
            {
                voicemailDetectionSuccess?.Invoke(__value12);
            }
            else if (TestingToolResult is { } __value13)
            {
                testingToolResult?.Invoke(__value13);
            }
            else if (UpdateStateSuccess is { } __value14)
            {
                updateStateSuccess?.Invoke(__value14);
            }
            else if (UpdateStateError is { } __value15)
            {
                updateStateError?.Invoke(__value15);
            }
            else if (KnowledgeBaseRagSuccess is { } __value16)
            {
                knowledgeBaseRagSuccess?.Invoke(__value16);
            }
            else if (KnowledgeBaseSuccess is { } __value17)
            {
                knowledgeBaseSuccess?.Invoke(__value17);
            }
            else if (StartProcedureSuccess is { } __value18)
            {
                startProcedureSuccess?.Invoke(__value18);
            }
            else if (StartProcedureError is { } __value19)
            {
                startProcedureError?.Invoke(__value19);
            }
            else if (EndProcedureSuccess is { } __value20)
            {
                endProcedureSuccess?.Invoke(__value20);
            }
            else if (EndProcedureError is { } __value21)
            {
                endProcedureError?.Invoke(__value21);
            }
            else if (Dummy is { } __value22)
            {
                dummy?.Invoke(__value22);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.EndCallToolResultModel>? endCallSuccess = null,
            global::System.Action<global::ElevenLabs.LanguageDetectionToolResultModel>? languageDetectionSuccess = null,
            global::System.Action<global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput>? transferToAgentSuccess = null,
            global::System.Action<global::ElevenLabs.TransferToAgentToolResultErrorModel>? transferToAgentError = null,
            global::System.Action<global::ElevenLabs.TransferToNumberResultTwilioSuccessModel>? transferToNumberTwilioSuccess = null,
            global::System.Action<global::ElevenLabs.TransferToNumberResultSipSuccessModel>? transferToNumberSipSuccess = null,
            global::System.Action<global::ElevenLabs.TransferToNumberResultExotelSuccessModel>? transferToNumberExotelSuccess = null,
            global::System.Action<global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel>? transferToNumberAmazonConnectSuccess = null,
            global::System.Action<global::ElevenLabs.TransferToNumberResultErrorModel>? transferToNumberError = null,
            global::System.Action<global::ElevenLabs.SkipTurnToolResponseModel>? skipTurnSuccess = null,
            global::System.Action<global::ElevenLabs.PlayDTMFResultSuccessModel>? playDtmfSuccess = null,
            global::System.Action<global::ElevenLabs.PlayDTMFResultErrorModel>? playDtmfError = null,
            global::System.Action<global::ElevenLabs.VoiceMailDetectionResultSuccessModel>? voicemailDetectionSuccess = null,
            global::System.Action<global::ElevenLabs.TestToolResultModel>? testingToolResult = null,
            global::System.Action<global::ElevenLabs.UpdateStateToolSuccessModelOutput>? updateStateSuccess = null,
            global::System.Action<global::ElevenLabs.UpdateStateToolErrorModelOutput>? updateStateError = null,
            global::System.Action<global::ElevenLabs.KnowledgeBaseRagToolResultModel>? knowledgeBaseRagSuccess = null,
            global::System.Action<global::ElevenLabs.KnowledgeBaseToolResultModel>? knowledgeBaseSuccess = null,
            global::System.Action<global::ElevenLabs.StartProcedureToolResultSuccessModel>? startProcedureSuccess = null,
            global::System.Action<global::ElevenLabs.StartProcedureToolResultErrorModel>? startProcedureError = null,
            global::System.Action<global::ElevenLabs.EndProcedureToolResultSuccessModel>? endProcedureSuccess = null,
            global::System.Action<global::ElevenLabs.EndProcedureToolResultErrorModel>? endProcedureError = null,
            global::System.Action<global::ElevenLabs.DummyToolResultModel>? dummy = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndCallSuccess is { } __value0)
            {
                endCallSuccess?.Invoke(__value0);
            }
            else if (LanguageDetectionSuccess is { } __value1)
            {
                languageDetectionSuccess?.Invoke(__value1);
            }
            else if (TransferToAgentSuccess is { } __value2)
            {
                transferToAgentSuccess?.Invoke(__value2);
            }
            else if (TransferToAgentError is { } __value3)
            {
                transferToAgentError?.Invoke(__value3);
            }
            else if (TransferToNumberTwilioSuccess is { } __value4)
            {
                transferToNumberTwilioSuccess?.Invoke(__value4);
            }
            else if (TransferToNumberSipSuccess is { } __value5)
            {
                transferToNumberSipSuccess?.Invoke(__value5);
            }
            else if (TransferToNumberExotelSuccess is { } __value6)
            {
                transferToNumberExotelSuccess?.Invoke(__value6);
            }
            else if (TransferToNumberAmazonConnectSuccess is { } __value7)
            {
                transferToNumberAmazonConnectSuccess?.Invoke(__value7);
            }
            else if (TransferToNumberError is { } __value8)
            {
                transferToNumberError?.Invoke(__value8);
            }
            else if (SkipTurnSuccess is { } __value9)
            {
                skipTurnSuccess?.Invoke(__value9);
            }
            else if (PlayDtmfSuccess is { } __value10)
            {
                playDtmfSuccess?.Invoke(__value10);
            }
            else if (PlayDtmfError is { } __value11)
            {
                playDtmfError?.Invoke(__value11);
            }
            else if (VoicemailDetectionSuccess is { } __value12)
            {
                voicemailDetectionSuccess?.Invoke(__value12);
            }
            else if (TestingToolResult is { } __value13)
            {
                testingToolResult?.Invoke(__value13);
            }
            else if (UpdateStateSuccess is { } __value14)
            {
                updateStateSuccess?.Invoke(__value14);
            }
            else if (UpdateStateError is { } __value15)
            {
                updateStateError?.Invoke(__value15);
            }
            else if (KnowledgeBaseRagSuccess is { } __value16)
            {
                knowledgeBaseRagSuccess?.Invoke(__value16);
            }
            else if (KnowledgeBaseSuccess is { } __value17)
            {
                knowledgeBaseSuccess?.Invoke(__value17);
            }
            else if (StartProcedureSuccess is { } __value18)
            {
                startProcedureSuccess?.Invoke(__value18);
            }
            else if (StartProcedureError is { } __value19)
            {
                startProcedureError?.Invoke(__value19);
            }
            else if (EndProcedureSuccess is { } __value20)
            {
                endProcedureSuccess?.Invoke(__value20);
            }
            else if (EndProcedureError is { } __value21)
            {
                endProcedureError?.Invoke(__value21);
            }
            else if (Dummy is { } __value22)
            {
                dummy?.Invoke(__value22);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                EndCallSuccess,
                typeof(global::ElevenLabs.EndCallToolResultModel),
                LanguageDetectionSuccess,
                typeof(global::ElevenLabs.LanguageDetectionToolResultModel),
                TransferToAgentSuccess,
                typeof(global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput),
                TransferToAgentError,
                typeof(global::ElevenLabs.TransferToAgentToolResultErrorModel),
                TransferToNumberTwilioSuccess,
                typeof(global::ElevenLabs.TransferToNumberResultTwilioSuccessModel),
                TransferToNumberSipSuccess,
                typeof(global::ElevenLabs.TransferToNumberResultSipSuccessModel),
                TransferToNumberExotelSuccess,
                typeof(global::ElevenLabs.TransferToNumberResultExotelSuccessModel),
                TransferToNumberAmazonConnectSuccess,
                typeof(global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel),
                TransferToNumberError,
                typeof(global::ElevenLabs.TransferToNumberResultErrorModel),
                SkipTurnSuccess,
                typeof(global::ElevenLabs.SkipTurnToolResponseModel),
                PlayDtmfSuccess,
                typeof(global::ElevenLabs.PlayDTMFResultSuccessModel),
                PlayDtmfError,
                typeof(global::ElevenLabs.PlayDTMFResultErrorModel),
                VoicemailDetectionSuccess,
                typeof(global::ElevenLabs.VoiceMailDetectionResultSuccessModel),
                TestingToolResult,
                typeof(global::ElevenLabs.TestToolResultModel),
                UpdateStateSuccess,
                typeof(global::ElevenLabs.UpdateStateToolSuccessModelOutput),
                UpdateStateError,
                typeof(global::ElevenLabs.UpdateStateToolErrorModelOutput),
                KnowledgeBaseRagSuccess,
                typeof(global::ElevenLabs.KnowledgeBaseRagToolResultModel),
                KnowledgeBaseSuccess,
                typeof(global::ElevenLabs.KnowledgeBaseToolResultModel),
                StartProcedureSuccess,
                typeof(global::ElevenLabs.StartProcedureToolResultSuccessModel),
                StartProcedureError,
                typeof(global::ElevenLabs.StartProcedureToolResultErrorModel),
                EndProcedureSuccess,
                typeof(global::ElevenLabs.EndProcedureToolResultSuccessModel),
                EndProcedureError,
                typeof(global::ElevenLabs.EndProcedureToolResultErrorModel),
                Dummy,
                typeof(global::ElevenLabs.DummyToolResultModel),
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
        public bool Equals(ResultVariant12 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.EndCallToolResultModel?>.Default.Equals(EndCallSuccess, other.EndCallSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.LanguageDetectionToolResultModel?>.Default.Equals(LanguageDetectionSuccess, other.LanguageDetectionSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToAgentToolResultSuccessModelOutput?>.Default.Equals(TransferToAgentSuccess, other.TransferToAgentSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToAgentToolResultErrorModel?>.Default.Equals(TransferToAgentError, other.TransferToAgentError) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToNumberResultTwilioSuccessModel?>.Default.Equals(TransferToNumberTwilioSuccess, other.TransferToNumberTwilioSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToNumberResultSipSuccessModel?>.Default.Equals(TransferToNumberSipSuccess, other.TransferToNumberSipSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToNumberResultExotelSuccessModel?>.Default.Equals(TransferToNumberExotelSuccess, other.TransferToNumberExotelSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToNumberResultAmazonConnectSuccessModel?>.Default.Equals(TransferToNumberAmazonConnectSuccess, other.TransferToNumberAmazonConnectSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TransferToNumberResultErrorModel?>.Default.Equals(TransferToNumberError, other.TransferToNumberError) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.SkipTurnToolResponseModel?>.Default.Equals(SkipTurnSuccess, other.SkipTurnSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PlayDTMFResultSuccessModel?>.Default.Equals(PlayDtmfSuccess, other.PlayDtmfSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.PlayDTMFResultErrorModel?>.Default.Equals(PlayDtmfError, other.PlayDtmfError) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.VoiceMailDetectionResultSuccessModel?>.Default.Equals(VoicemailDetectionSuccess, other.VoicemailDetectionSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TestToolResultModel?>.Default.Equals(TestingToolResult, other.TestingToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateStateToolSuccessModelOutput?>.Default.Equals(UpdateStateSuccess, other.UpdateStateSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.UpdateStateToolErrorModelOutput?>.Default.Equals(UpdateStateError, other.UpdateStateError) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.KnowledgeBaseRagToolResultModel?>.Default.Equals(KnowledgeBaseRagSuccess, other.KnowledgeBaseRagSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.KnowledgeBaseToolResultModel?>.Default.Equals(KnowledgeBaseSuccess, other.KnowledgeBaseSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.StartProcedureToolResultSuccessModel?>.Default.Equals(StartProcedureSuccess, other.StartProcedureSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.StartProcedureToolResultErrorModel?>.Default.Equals(StartProcedureError, other.StartProcedureError) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.EndProcedureToolResultSuccessModel?>.Default.Equals(EndProcedureSuccess, other.EndProcedureSuccess) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.EndProcedureToolResultErrorModel?>.Default.Equals(EndProcedureError, other.EndProcedureError) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.DummyToolResultModel?>.Default.Equals(Dummy, other.Dummy)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResultVariant12 obj1, ResultVariant12 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResultVariant12>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResultVariant12 obj1, ResultVariant12 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResultVariant12 o && Equals(o);
        }
    }
}
