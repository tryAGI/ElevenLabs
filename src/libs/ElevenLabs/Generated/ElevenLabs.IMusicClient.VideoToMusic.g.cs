#nullable enable

namespace ElevenLabs
{
    public partial interface IMusicClient
    {
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> VideoToMusicAsync(

            global::ElevenLabs.BodyVideoToMusicV1MusicVideoToMusicPost request,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> VideoToMusicAsStreamAsync(

            global::ElevenLabs.BodyVideoToMusicV1MusicVideoToMusicPost request,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::System.IO.Stream>> VideoToMusicAsStreamAsResponseAsync(

            global::ElevenLabs.BodyVideoToMusicV1MusicVideoToMusicPost request,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> VideoToMusicWriteToAsync(

            global::ElevenLabs.BodyVideoToMusicV1MusicVideoToMusicPost request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<byte[]>> VideoToMusicAsResponseAsync(

            global::ElevenLabs.BodyVideoToMusicV1MusicVideoToMusicPost request,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        ///             One or more video files sent via FormData array (multipart/form-data). They will be combined into one codec in order.<br/>
        ///             A maximum of 10 videos is allowed, where the total size of the combined video is limited to 200MB.<br/>
        ///             In total, the video can be up to 600 seconds long. Note that combining multiple videos may increase the request duration significantly. If possible, combine the videos beforehand.<br/>
        ///
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> VideoToMusicAsync(
            global::System.Collections.Generic.IList<byte[]> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// One or more video files sent via FormData array (multipart/form-data). They will be combined into one codec in order.<br/>
        /// A maximum of 10 videos is allowed, where the total size of the combined video is limited to 200MB.<br/>
        /// In total, the video can be up to 600 seconds long. Note that combining multiple videos may increase the request duration significantly. If possible, combine the videos beforehand.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> VideoToMusicAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// One or more video files sent via FormData array (multipart/form-data). They will be combined into one codec in order.<br/>
        /// A maximum of 10 videos is allowed, where the total size of the combined video is limited to 200MB.<br/>
        /// In total, the video can be up to 600 seconds long. Note that combining multiple videos may increase the request duration significantly. If possible, combine the videos beforehand.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> VideoToMusicAsStreamAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// One or more video files sent via FormData array (multipart/form-data). They will be combined into one codec in order.<br/>
        /// A maximum of 10 videos is allowed, where the total size of the combined video is limited to 200MB.<br/>
        /// In total, the video can be up to 600 seconds long. Note that combining multiple videos may increase the request duration significantly. If possible, combine the videos beforehand.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<global::System.IO.Stream>> VideoToMusicAsStreamAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// One or more video files sent via FormData array (multipart/form-data). They will be combined into one codec in order.<br/>
        /// A maximum of 10 videos is allowed, where the total size of the combined video is limited to 200MB.<br/>
        /// In total, the video can be up to 600 seconds long. Note that combining multiple videos may increase the request duration significantly. If possible, combine the videos beforehand.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ElevenLabs.AutoSDKHttpResponse<byte[]>> VideoToMusicAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// The memory parts to send as multipart 'videos' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> VideoToMusicAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// The memory parts to send as multipart 'videos' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> VideoToMusicWriteToAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> videos,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// The sequence parts to send as multipart 'videos' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> VideoToMusicAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> videos,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Video To Music<br/>
        /// Generate background music from one or more video files. Videos are combined in order. Optional description and style tags influence the generated music.
        /// </summary>
        /// <param name="outputFormat">
        /// Output format of the generated audio. Formatted as codec_sample_rate_bitrate. So an mp3 with 22.05kHz sample rate at 32kbs is represented as mp3_22050_32. MP3 with 192kbps bitrate requires you to be subscribed to Creator tier or above. PCM with 44.1kHz sample rate requires you to be subscribed to Pro tier or above. Note that the μ-law format (sometimes written mu-law, often approximated as u-law) is commonly used for Twilio audio inputs.<br/>
        /// Default Value: mp3_44100_128
        /// </param>
        /// <param name="enableLogging">
        /// When enable_logging is set to false zero retention mode will be used for the request. Zero retention mode may only be used by enterprise customers.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="videos">
        /// The sequence parts to send as multipart 'videos' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="videosFileNames">
        /// Optional file names to use for the multipart 'videos' file parts.
        /// </param>
        /// <param name="description">
        /// Optional text description of the music you want. A maximum of 4100 characters is allowed.
        /// </param>
        /// <param name="tags">
        /// Optional list of style tags (e.g. ['upbeat', 'cinematic']). A maximum of 10 tags is allowed.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="modelId">
        /// The model to use for the generation.<br/>
        /// Default Value: music_v1
        /// </param>
        /// <param name="addSfx">
        /// When true, incorporate SFX cues from the video.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="separateTracks">
        /// When true, return a ZIP with separate music and SFX audio tracks instead of a single mixed file. Use this for more flexibility to layer the tracks.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="useAudioAsReference">
        /// When true, analyze the video's audio track and use its genres, BPM, instrumentation, mood, and arc as reference characteristics for music generation.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finetuneId">
        /// The ID of the finetune to use for the generation
        /// </param>
        /// <param name="finetuneStrength">
        /// How strongly the finetune influences the generation, where 1 is the strongest..<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="signWithC2pa">
        /// Whether to sign the generated song with C2PA. Applicable only for mp3 files.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ElevenLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> VideoToMusicWriteToAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> videos,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::ElevenLabs.AllowedOutputFormats? outputFormat = default,
            bool? enableLogging = default,
            global::System.Collections.Generic.IReadOnlyList<string>? videosFileNames = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::ElevenLabs.MusicModelID? modelId = default,
            bool? addSfx = default,
            bool? separateTracks = default,
            bool? useAudioAsReference = default,
            string? finetuneId = default,
            double? finetuneStrength = default,
            bool? signWithC2pa = default,
            global::ElevenLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}