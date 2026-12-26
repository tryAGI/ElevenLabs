
namespace ElevenLabs;

public sealed partial class SpeechToText2Client
{
    /// <summary>
    /// Speech to text, taking the audio as borrowed memory: it is
    /// streamed as the multipart <c>file</c> part without the SDK copying
    /// it into a <see cref="byte"/> array. <paramref name="request"/>
    /// carries the model and other fields with an empty <c>File</c>
    /// placeholder.
    /// </summary>
    /// <remarks>
    /// The generated overload takes the audio as a
    /// <see cref="byte"/> array inside <paramref name="request"/>, so a
    /// caller holding it in rented or segmented memory copies it once to
    /// call it. The multipart field construction mirrors the generated
    /// overload, with the file part backed by the borrowed memory instead
    /// of a <see cref="ByteArrayContent"/>.
    /// The audio memory is borrowed: the SDK only reads it while a request
    /// attempt is being sent, never retains or copies it, so it must stay alive
    /// and unmodified until the returned task completes, including any
    /// retries, where each attempt builds a fresh request and content over the
    /// same memory. Authorization, headers, query parameters, timeout, hooks
    /// and retry policy match the generated overload, which is unchanged.
    /// </remarks>
    /// <param name="request">The speech-to-text request with an empty <c>File</c> placeholder.</param>
    /// <param name="audio">The borrowed audio bytes.</param>
    /// <param name="token">Optional single-use authentication token.</param>
    /// <param name="enableLogging">Optional zero-retention flag.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout and retries.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <exception cref="ApiException">The server returned a non-success status code.</exception>
    public async Task<AnyOf<SpeechToTextChunkResponseModel, MultichannelSpeechToTextResponseModel, SpeechToTextWebhookResponseModel>> ConvertAsync(
        BodySpeechToTextV1SpeechToTextPost request,
        ReadOnlyMemory<byte> audio,
        string? token = default,
        bool? enableLogging = default,
        AutoSDKRequestOptions? requestOptions = default,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.File is { Length: > 0 })
        {
            throw new InvalidOperationException(
                "request.File must be empty when the audio is passed as " +
                "borrowed memory; the borrowed memory replaces it.");
        }
        var JsonSerializerContext = JsonSerializerContextProvider?.Value ??
            SourceGenerationContextOperation_5CD425F518C2E59A.Default;

        PrepareArguments(client: HttpClient);
        PrepareConvertArguments(
            httpClient: HttpClient,
            token: ref token,
            enableLogging: ref enableLogging,
            request: request);
        var authorizations = EndPointSecurityResolver.ResolveAuthorizations(
            availableAuthorizations: Authorizations,
            securityRequirements: s_ConvertSecurityRequirements,
            operationName: nameof(ConvertAsync));

        using var timeoutCancellationTokenSource =
            AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
        var effectiveCancellationToken =
            timeoutCancellationTokenSource?.Token ?? cancellationToken;
        var maxAttempts = AutoSDKRequestOptionsSupport.GetMaxAttempts(
            clientOptions: Options,
            requestOptions: requestOptions,
            supportsRetry: true);

        HttpRequestMessage CreateHttpRequest()
        {
            var pathBuilder = new PathBuilder(
                path: "/v1/speech-to-text",
                baseUri: HttpClient.BaseAddress);
            pathBuilder
                .AddOptionalParameter("token", token)
                .AddOptionalParameter(
                    "enable_logging",
                    enableLogging is null ? null : enableLogging.Value ? "true" : "false");
            var path = AutoSDKRequestOptionsSupport.AppendQueryParameters(
                path: pathBuilder.ToString(),
                clientParameters: Options.QueryParameters,
                requestParameters: requestOptions?.QueryParameters);

            var httpRequest = new HttpRequestMessage(
                method: HttpMethod.Post,
                requestUri: new Uri(path, UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
            httpRequest.Version = System.Net.HttpVersion.Version11;
            httpRequest.VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher;
#endif
            foreach (var authorization in authorizations)
            {
                if (authorization.Type == "Http" ||
                    authorization.Type == "OAuth2" ||
                    authorization.Type == "OpenIdConnect")
                {
                    httpRequest.Headers.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            scheme: authorization.Name,
                            parameter: authorization.Value);
                }
                else if (authorization.Type == "ApiKey" &&
                         authorization.Location == "Header")
                {
                    httpRequest.Headers.Add(authorization.Name, authorization.Value);
                }
            }

            httpRequest.Content = CreateContent();
            AutoSDKRequestOptionsSupport.ApplyHeaders(
                request: httpRequest,
                clientHeaders: Options.Headers,
                requestHeaders: requestOptions?.Headers);

            PrepareRequest(client: HttpClient, request: httpRequest);
            PrepareConvertRequest(
                httpClient: HttpClient,
                httpRequestMessage: httpRequest,
                token: token,
                enableLogging: enableLogging,
                request: request);
            return httpRequest;
        }

#pragma warning disable CA1308, CA2000, CS0618 // Mirrors the generated multipart construction; part ownership passes to the multipart content.
        HttpContent CreateContent()
        {
            // Multipart field construction mirrors the generated overload
            // (extracted from it when this overload was added; keep in sync
            // on regeneration), with the file part backed by the borrowed
            // memory instead of a ByteArrayContent.
            var content = new global::System.Net.Http.MultipartFormDataContent();
            content.Add(
                content: new global::System.Net.Http.StringContent(request.ModelId ?? string.Empty),
                name: "\"model_id\"");


                var __contentFile = new BorrowedRawContent(audio, "application/octet-stream");
                __contentFile.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                    request.Filename is null
                        ? "application/octet-stream"
                        : (global::System.IO.Path.GetExtension(request.Filename) ?? string.Empty).ToLowerInvariant() switch
                        {
                            ".aac" => "audio/aac",
                            ".flac" => "audio/flac",
                            ".gif" => "image/gif",
                            ".jpeg" => "image/jpeg",
                            ".jpg" => "image/jpeg",
                            ".json" => "application/json",
                            ".m4a" => "audio/mp4",
                            ".mp3" => "audio/mpeg",
                            ".mp4" => "video/mp4",
                            ".mpeg" => "audio/mpeg",
                            ".mpga" => "audio/mpeg",
                            ".oga" => "audio/ogg",
                            ".ogg" => "audio/ogg",
                            ".opus" => "audio/ogg",
                            ".pdf" => "application/pdf",
                            ".png" => "image/png",
                            ".txt" => "text/plain",
                            ".wav" => "audio/wav",
                            ".weba" => "audio/webm",
                            ".webm" => "video/webm",
                            ".webp" => "image/webp",
                            _ => "application/octet-stream",
                        });
                content.Add(
                    content: __contentFile,
                    name: "\"file\"",
                    fileName: request.Filename != null ? $"\"{request.Filename}\"" : string.Empty);
                if (__contentFile.Headers.ContentDisposition != null)
                {
                    __contentFile.Headers.ContentDisposition.FileNameStar = null;
                }

            if (request.LanguageCode != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.LanguageCode ?? string.Empty),
                    name: "\"language_code\"");

            }
            if (request.TranscriptEdit != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.TranscriptEdit ?? string.Empty),
                    name: "\"transcript_edit\"");

            }
            if (request.TagAudioEvents != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.TagAudioEvents, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"tag_audio_events\"");

            }
            if (request.NumSpeakers != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                    name: "\"num_speakers\"");

            }
            if (request.TimestampsGranularity != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((request.TimestampsGranularity).HasValue ? (request.TimestampsGranularity).GetValueOrDefault().ToValueString() : string.Empty),
                    name: "\"timestamps_granularity\"");

            }
            if (request.Diarize != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Diarize, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"diarize\"");

            }
            if (request.DiarizationThreshold != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.DiarizationThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                    name: "\"diarization_threshold\"");

            }
            if (request.AdditionalFormats != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.AdditionalFormats!, x => x.ToString() ?? string.Empty))}]"),
                    name: "\"additional_formats\"");

            }
            if (request.FileFormat != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((request.FileFormat).HasValue ? (request.FileFormat).GetValueOrDefault().ToValueString() : string.Empty),
                    name: "\"file_format\"");

            }
            if (request.CloudStorageUrl != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.CloudStorageUrl ?? string.Empty),
                    name: "\"cloud_storage_url\"");

            }
            if (request.SourceUrl != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.SourceUrl ?? string.Empty),
                    name: "\"source_url\"");

            }
            if (request.Webhook != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Webhook, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"webhook\"");

            }
            if (request.WebhookId != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.WebhookId ?? string.Empty),
                    name: "\"webhook_id\"");

            }
            if (request.Temperature != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.Temperature, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                    name: "\"temperature\"");

            }
            if (request.Seed != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.Seed, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                    name: "\"seed\"");

            }
            if (request.UseMultiChannel != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.UseMultiChannel, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"use_multi_channel\"");

            }
            if (request.MultichannelOutputStyle != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((request.MultichannelOutputStyle).HasValue ? (request.MultichannelOutputStyle).GetValueOrDefault().ToValueString() : string.Empty),
                    name: "\"multichannel_output_style\"");

            }
            if (request.WebhookMetadata != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.WebhookMetadata.ToString() ?? string.Empty),
                    name: "\"webhook_metadata\"");

            }
            if (request.EntityDetection != default)
            {
                if ((request.EntityDetection).GetValueOrDefault().TryPickValue1(out var __valueEntityDetection1))
                {

                    var __contentEntityDetection1 = new global::System.Net.Http.StringContent(__valueEntityDetection1 ?? string.Empty);
                    content.Add(
                        content: __contentEntityDetection1,
                        name: "\"entity_detection\"");
                }
                else if ((request.EntityDetection).GetValueOrDefault().TryPickValue2(out var __valueEntityDetection2))
                {

                    for (var __iEntityDetection2 = 0; __iEntityDetection2 < (__valueEntityDetection2!).Count; __iEntityDetection2++)
                    {

                        var __contentEntityDetection2Item = new global::System.Net.Http.StringContent((__valueEntityDetection2!)[__iEntityDetection2] ?? string.Empty);
                        content.Add(
                            content: __contentEntityDetection2Item,
                            name: "\"entity_detection\"");
                    }
                }
            }

            if (request.NoVerbatim != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.NoVerbatim, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"no_verbatim\"");

            }
            if (request.UseSpeakerLibrary != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.UseSpeakerLibrary, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"use_speaker_library\"");

            }
            if (request.DetectSpeakerRoles != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.DetectSpeakerRoles, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                    name: "\"detect_speaker_roles\"");

            }
            if (request.EntityRedaction != default)
            {
                if ((request.EntityRedaction).GetValueOrDefault().TryPickValue1(out var __valueEntityRedaction1))
                {

                    var __contentEntityRedaction1 = new global::System.Net.Http.StringContent(__valueEntityRedaction1 ?? string.Empty);
                    content.Add(
                        content: __contentEntityRedaction1,
                        name: "\"entity_redaction\"");
                }
                else if ((request.EntityRedaction).GetValueOrDefault().TryPickValue2(out var __valueEntityRedaction2))
                {

                    for (var __iEntityRedaction2 = 0; __iEntityRedaction2 < (__valueEntityRedaction2!).Count; __iEntityRedaction2++)
                    {

                        var __contentEntityRedaction2Item = new global::System.Net.Http.StringContent((__valueEntityRedaction2!)[__iEntityRedaction2] ?? string.Empty);
                        content.Add(
                            content: __contentEntityRedaction2Item,
                            name: "\"entity_redaction\"");
                    }
                }
            }

            if (request.EntityRedactionMode != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent(request.EntityRedactionMode ?? string.Empty),
                    name: "\"entity_redaction_mode\"");

            }
            if (request.Keyterms != default)
            {

                content.Add(
                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.Keyterms!, x => x))}]"),
                    name: "\"keyterms\"");

            }
            return content;
        }

#pragma warning restore CA1308, CA2000, CS0618

        AutoSDKHookContext HookContext(
            HttpRequestMessage httpRequest,
            HttpResponseMessage? response,
            Exception? exception,
            int attempt,
            bool willRetry,
            TimeSpan? retryDelay,
            string retryReason) =>
            AutoSDKRequestOptionsSupport.CreateHookContext(
                operationId: "Convert",
                methodName: nameof(ConvertAsync),
                pathTemplate: "/v1/speech-to-text",
                httpMethod: "POST",
                baseUri: BaseUri,
                request: httpRequest,
                response: response,
                exception: exception,
                clientOptions: Options,
                requestOptions: requestOptions,
                attempt: attempt,
                maxAttempts: maxAttempts,
                willRetry: willRetry,
                retryDelay: retryDelay,
                retryReason: retryReason,
                cancellationToken: effectiveCancellationToken);

        for (var attempt = 1; ; attempt++)
        {
            using var httpRequest = CreateHttpRequest();
            await AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                clientOptions: Options,
                context: HookContext(
                    httpRequest, null, null, attempt,
                    willRetry: false, retryDelay: null, retryReason: string.Empty))
                .ConfigureAwait(false);

            HttpResponseMessage httpResponse;
            try
            {
                httpResponse = await HttpClient.SendAsync(
                    request: httpRequest,
                    completionOption: HttpCompletionOption.ResponseContentRead,
                    cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
            }
#pragma warning disable CA1031 // The hook must observe every send failure; the original exception is rethrown or retried.
            catch (Exception exception)
#pragma warning restore CA1031
            {
                var willRetry = attempt < maxAttempts &&
                    exception is HttpRequestException &&
                    !effectiveCancellationToken.IsCancellationRequested;
                var retryDelay = willRetry
                    ? AutoSDKRequestOptionsSupport.GetRetryDelay(
                        clientOptions: Options,
                        requestOptions: requestOptions,
                        response: null,
                        attempt: attempt)
                    : (TimeSpan?)null;
                await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                    clientOptions: Options,
                    context: HookContext(
                        httpRequest, null, exception, attempt,
                        willRetry, retryDelay, retryReason: "exception"))
                    .ConfigureAwait(false);
                if (!willRetry)
                {
                    throw;
                }

                await AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                    retryDelay: retryDelay ?? TimeSpan.Zero,
                    cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
                continue;
            }

            using (httpResponse)
            {
                if (attempt < maxAttempts &&
                    AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(httpResponse.StatusCode))
                {
                    var retryDelay = AutoSDKRequestOptionsSupport.GetRetryDelay(
                        clientOptions: Options,
                        requestOptions: requestOptions,
                        response: httpResponse,
                        attempt: attempt);
                    await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                        clientOptions: Options,
                        context: HookContext(
                            httpRequest, httpResponse, null, attempt,
                            willRetry: true, retryDelay,
                            retryReason: "status:" + ((int)httpResponse.StatusCode)
                                .ToString(System.Globalization.CultureInfo.InvariantCulture)))
                        .ConfigureAwait(false);
                    await AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                        retryDelay: retryDelay,
                        cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
                    continue;
                }

                ProcessResponse(client: HttpClient, response: httpResponse);
                ProcessConvertResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: httpResponse);
                var content = httpResponse.Content is null
                    ? string.Empty
                    : await httpResponse.Content
                        .ReadAsStringAsync(effectiveCancellationToken)
                        .ConfigureAwait(false);
                ProcessResponseContent(
                    client: HttpClient,
                    response: httpResponse,
                    content: ref content);
                ProcessConvertResponseContent(
                    httpClient: HttpClient,
                    httpResponseMessage: httpResponse,
                    content: ref content);
                if (!httpResponse.IsSuccessStatusCode)
                {
                    await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                        clientOptions: Options,
                        context: HookContext(
                            httpRequest, httpResponse, null, attempt,
                            willRetry: false, retryDelay: null, retryReason: string.Empty))
                        .ConfigureAwait(false);
                    throw ApiException.Create(
                        statusCode: httpResponse.StatusCode,
                        message: content.Length > 0
                            ? content
                            : httpResponse.ReasonPhrase ?? string.Empty,
                        innerException: null,
                        responseBody: content,
                        responseHeaders: httpResponse.Headers.ToDictionary(
                            h => h.Key,
                            h => h.Value));
                }

                await AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                    clientOptions: Options,
                    context: HookContext(
                        httpRequest, httpResponse, null, attempt,
                        willRetry: false, retryDelay: null, retryReason: string.Empty))
                    .ConfigureAwait(false);

                return AnyOf<SpeechToTextChunkResponseModel, MultichannelSpeechToTextResponseModel, SpeechToTextWebhookResponseModel>.FromJson(content, JsonSerializerContext)
                    ?? throw new InvalidOperationException(
                        $"Response deserialization failed for \"{content}\"");
            }
        }
    }
}
