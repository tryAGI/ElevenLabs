#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace ElevenLabs
{
    public partial interface ISpeechToSpeechClient
    {
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ConvertAsync(
            string voiceId,

            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPost request,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ConvertAsStreamAsync(
            string voiceId,

            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPost request,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::System.IO.Stream>> ConvertAsStreamAsResponseAsync(
            string voiceId,

            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPost request,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ConvertWriteToAsync(
            string voiceId,

            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPost request,
            global::System.Buffers.IBufferWriter<byte> destination,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<byte[]>> ConvertAsResponseAsync(
            string voiceId,

            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPost request,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ConvertAsync(
            string voiceId,
            byte[] audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ConvertAsync(
            string voiceId,
            global::System.IO.Stream audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ConvertAsStreamAsync(
            string voiceId,
            global::System.IO.Stream audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::System.IO.Stream>> ConvertAsStreamAsResponseAsync(
            string voiceId,
            global::System.IO.Stream audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<byte[]>> ConvertAsResponseAsync(
            string voiceId,
            global::System.IO.Stream audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ConvertAsync(
            string voiceId,
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ConvertWriteToAsync(
            string voiceId,
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            global::System.Buffers.IBufferWriter<byte> destination,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ConvertAsync(
            string voiceId,
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Voice Changer<br/>
        /// Transform audio from one voice to another. Maintain full control over emotion, timing and delivery.
        /// </summary>
        /// <param name="voiceId">
        /// Voice ID to be used, you can use https://api.elevenlabs.io/v1/voices to list all the available voices.
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. This will mean history features are unavailable for this request, including request stitching. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="optimizeStreamingLatency">
        /// You can turn on latency optimizations at some cost of quality. The best possible final latency varies by model. Possible values:<br/>
        /// 0 - default mode (no latency optimizations)<br/>
        /// 1 - normal latency optimizations (about 50% of possible latency improvement of option 3)<br/>
        /// 2 - strong latency optimizations (about 75% of possible latency improvement of option 3)<br/>
        /// 3 - max latency optimizations<br/>
        /// 4 - max latency optimizations, but also with text normalizer turned off for even more latency savings (best latency, but can mispronounce eg numbers and dates).<br/>
        /// Defaults to None.
        /// </param>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM and WAV formats with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The audio file which holds the content and emotion that will control the generated speech.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.<br/>
        /// Default Value: eleven_english_sts_v2
        /// </param>
        /// <param name="voiceSettings">
        /// Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.
        /// </param>
        /// <param name="seed">
        /// If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.
        /// </param>
        /// <param name="removeBackgroundNoise">
        /// If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="fileFormat">
        /// The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.<br/>
        /// Default Value: other
        /// </param>
        /// <param name="voiceChangerMode">
        /// Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.<br/>
        /// Default Value: speech
        /// </param>
        /// <param name="pitchShiftSemitones">
        /// Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="accentStrength">
        /// Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="melodyStrength">
        /// Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.
        /// </param>
        /// <param name="cadenceStrength">
        /// Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.<br/>
        /// Default Value: 0F
        /// </param>
        /// <param name="targetAccent">
        /// Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ConvertWriteToAsync(
            string voiceId,
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            global::System.Buffers.IBufferWriter<byte> destination,
            bool? enableLogging = default,
            int? optimizeStreamingLatency = default,
            global::ElevenLabs.SpeechToSpeechFullOutputFormat? outputFormat = default,
            string? modelId = default,
            string? voiceSettings = default,
            int? seed = default,
            bool? removeBackgroundNoise = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostFileFormat? fileFormat = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostVoiceChangerMode? voiceChangerMode = default,
            double? pitchShiftSemitones = default,
            double? accentStrength = default,
            double? melodyStrength = default,
            double? cadenceStrength = default,
            global::ElevenLabs.BodyVoiceChangerV1VoiceChangerVoiceIdPostTargetAccent? targetAccent = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}