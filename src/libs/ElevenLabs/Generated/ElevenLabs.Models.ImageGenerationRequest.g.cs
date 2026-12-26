#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ImageGenerationRequest : global::System.IEquatable<ImageGenerationRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.ImageGenerationRequestDiscriminatorModelId? ModelId { get; }

        /// <summary>
        /// Request body for the OpenAI GPT Image 1 model. This model was retired on<br/>
        /// October 23, 2026, and requests that name it are refused. Use<br/>
        /// `gpt-image-2.5-sunburst` instead.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage1Request? GptImage1 { get; init; }
#else
        public global::ElevenLabs.GPTImage1Request? GptImage1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage1))]
#endif
        public bool IsGptImage1 => GptImage1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage1Request? value)
        {
            value = GptImage1;
            return IsGptImage1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage1Request PickGptImage1() => GptImage1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage1' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the OpenAI GPT Image 1.5 model. This model was retired on<br/>
        /// December 1, 2026, and requests that name it fail with a `410`<br/>
        /// `model_retired` error. Use `gpt-image-2.5-sunburst` instead.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage15Request? GptImage15 { get; init; }
#else
        public global::ElevenLabs.GPTImage15Request? GptImage15 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage15))]
#endif
        public bool IsGptImage15 => GptImage15 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage15(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage15Request? value)
        {
            value = GptImage15;
            return IsGptImage15;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage15Request PickGptImage15() => GptImage15 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage15' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the OpenAI GPT Image 2 model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage2Request? GptImage2 { get; init; }
#else
        public global::ElevenLabs.GPTImage2Request? GptImage2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage2))]
#endif
        public bool IsGptImage2 => GptImage2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage2Request? value)
        {
            value = GptImage2;
            return IsGptImage2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage2Request PickGptImage2() => GptImage2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage2' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the OpenAI GPT Image 2.5 Sunburst model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage25SunburstRequest? GptImage25Sunburst { get; init; }
#else
        public global::ElevenLabs.GPTImage25SunburstRequest? GptImage25Sunburst { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage25Sunburst))]
#endif
        public bool IsGptImage25Sunburst => GptImage25Sunburst != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage25Sunburst(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage25SunburstRequest? value)
        {
            value = GptImage25Sunburst;
            return IsGptImage25Sunburst;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage25SunburstRequest PickGptImage25Sunburst() => GptImage25Sunburst is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage25Sunburst' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the OpenAI GPT Image 2.5 Flare model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage25FlareRequest? GptImage25Flare { get; init; }
#else
        public global::ElevenLabs.GPTImage25FlareRequest? GptImage25Flare { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage25Flare))]
#endif
        public bool IsGptImage25Flare => GptImage25Flare != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage25Flare(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage25FlareRequest? value)
        {
            value = GptImage25Flare;
            return IsGptImage25Flare;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage25FlareRequest PickGptImage25Flare() => GptImage25Flare is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage25Flare' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the OpenAI GPT Image 2.6 Sunburst model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage26SunburstRequest? GptImage26Sunburst { get; init; }
#else
        public global::ElevenLabs.GPTImage26SunburstRequest? GptImage26Sunburst { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage26Sunburst))]
#endif
        public bool IsGptImage26Sunburst => GptImage26Sunburst != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage26Sunburst(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage26SunburstRequest? value)
        {
            value = GptImage26Sunburst;
            return IsGptImage26Sunburst;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage26SunburstRequest PickGptImage26Sunburst() => GptImage26Sunburst is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage26Sunburst' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the OpenAI GPT Image 2.6 Flare model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.GPTImage26FlareRequest? GptImage26Flare { get; init; }
#else
        public global::ElevenLabs.GPTImage26FlareRequest? GptImage26Flare { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GptImage26Flare))]
#endif
        public bool IsGptImage26Flare => GptImage26Flare != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGptImage26Flare(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.GPTImage26FlareRequest? value)
        {
            value = GptImage26Flare;
            return IsGptImage26Flare;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.GPTImage26FlareRequest PickGptImage26Flare() => GptImage26Flare is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GptImage26Flare' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the Google Gemini 2.5 Flash image model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.Gemini25FlashImageRequest? Gemini25FlashImage { get; init; }
#else
        public global::ElevenLabs.Gemini25FlashImageRequest? Gemini25FlashImage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Gemini25FlashImage))]
#endif
        public bool IsGemini25FlashImage => Gemini25FlashImage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGemini25FlashImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.Gemini25FlashImageRequest? value)
        {
            value = Gemini25FlashImage;
            return IsGemini25FlashImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.Gemini25FlashImageRequest PickGemini25FlashImage() => Gemini25FlashImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Gemini25FlashImage' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the Google Gemini 3 Pro image model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.Gemini3ProImageRequest? Gemini3ProImage { get; init; }
#else
        public global::ElevenLabs.Gemini3ProImageRequest? Gemini3ProImage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Gemini3ProImage))]
#endif
        public bool IsGemini3ProImage => Gemini3ProImage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGemini3ProImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.Gemini3ProImageRequest? value)
        {
            value = Gemini3ProImage;
            return IsGemini3ProImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.Gemini3ProImageRequest PickGemini3ProImage() => Gemini3ProImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Gemini3ProImage' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the Google Gemini 3.1 Flash image model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.Gemini31FlashImageRequest? Gemini31FlashImage { get; init; }
#else
        public global::ElevenLabs.Gemini31FlashImageRequest? Gemini31FlashImage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Gemini31FlashImage))]
#endif
        public bool IsGemini31FlashImage => Gemini31FlashImage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGemini31FlashImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.Gemini31FlashImageRequest? value)
        {
            value = Gemini31FlashImage;
            return IsGemini31FlashImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.Gemini31FlashImageRequest PickGemini31FlashImage() => Gemini31FlashImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Gemini31FlashImage' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the Google Gemini 3.1 Flash Lite image model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.Gemini31FlashLiteImageRequest? Gemini31FlashLiteImage { get; init; }
#else
        public global::ElevenLabs.Gemini31FlashLiteImageRequest? Gemini31FlashLiteImage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Gemini31FlashLiteImage))]
#endif
        public bool IsGemini31FlashLiteImage => Gemini31FlashLiteImage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGemini31FlashLiteImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.Gemini31FlashLiteImageRequest? value)
        {
            value = Gemini31FlashLiteImage;
            return IsGemini31FlashLiteImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.Gemini31FlashLiteImageRequest PickGemini31FlashLiteImage() => Gemini31FlashLiteImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Gemini31FlashLiteImage' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the ByteDance Seedream 5.0 Lite image model.<br/>
        /// ByteDance models are disabled by default and require explicit approval<br/>
        /// before use. Contact support to request access.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BytedanceSeedream5LiteRequest? BytedanceSeedream5Lite { get; init; }
#else
        public global::ElevenLabs.BytedanceSeedream5LiteRequest? BytedanceSeedream5Lite { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BytedanceSeedream5Lite))]
#endif
        public bool IsBytedanceSeedream5Lite => BytedanceSeedream5Lite != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBytedanceSeedream5Lite(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BytedanceSeedream5LiteRequest? value)
        {
            value = BytedanceSeedream5Lite;
            return IsBytedanceSeedream5Lite;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BytedanceSeedream5LiteRequest PickBytedanceSeedream5Lite() => BytedanceSeedream5Lite is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BytedanceSeedream5Lite' but the value was {ToString()}.");

        /// <summary>
        /// Request body for the ByteDance Seedream 5.0 Pro image model.<br/>
        /// ByteDance models are disabled by default and require explicit approval<br/>
        /// before use. Contact support to request access.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.BytedanceSeedream5ProRequest? BytedanceSeedream5Pro { get; init; }
#else
        public global::ElevenLabs.BytedanceSeedream5ProRequest? BytedanceSeedream5Pro { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BytedanceSeedream5Pro))]
#endif
        public bool IsBytedanceSeedream5Pro => BytedanceSeedream5Pro != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBytedanceSeedream5Pro(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.BytedanceSeedream5ProRequest? value)
        {
            value = BytedanceSeedream5Pro;
            return IsBytedanceSeedream5Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.BytedanceSeedream5ProRequest PickBytedanceSeedream5Pro() => BytedanceSeedream5Pro is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BytedanceSeedream5Pro' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage1Request value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage1Request?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage1Request?(ImageGenerationRequest @this) => @this.GptImage1;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage1Request? value)
        {
            GptImage1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage1(global::ElevenLabs.GPTImage1Request? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage15Request value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage15Request?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage15Request?(ImageGenerationRequest @this) => @this.GptImage15;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage15Request? value)
        {
            GptImage15 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage15(global::ElevenLabs.GPTImage15Request? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage2Request value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage2Request?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage2Request?(ImageGenerationRequest @this) => @this.GptImage2;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage2Request? value)
        {
            GptImage2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage2(global::ElevenLabs.GPTImage2Request? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage25SunburstRequest value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage25SunburstRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage25SunburstRequest?(ImageGenerationRequest @this) => @this.GptImage25Sunburst;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage25SunburstRequest? value)
        {
            GptImage25Sunburst = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage25Sunburst(global::ElevenLabs.GPTImage25SunburstRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage25FlareRequest value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage25FlareRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage25FlareRequest?(ImageGenerationRequest @this) => @this.GptImage25Flare;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage25FlareRequest? value)
        {
            GptImage25Flare = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage25Flare(global::ElevenLabs.GPTImage25FlareRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage26SunburstRequest value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage26SunburstRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage26SunburstRequest?(ImageGenerationRequest @this) => @this.GptImage26Sunburst;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage26SunburstRequest? value)
        {
            GptImage26Sunburst = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage26Sunburst(global::ElevenLabs.GPTImage26SunburstRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.GPTImage26FlareRequest value) => new ImageGenerationRequest((global::ElevenLabs.GPTImage26FlareRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.GPTImage26FlareRequest?(ImageGenerationRequest @this) => @this.GptImage26Flare;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.GPTImage26FlareRequest? value)
        {
            GptImage26Flare = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGptImage26Flare(global::ElevenLabs.GPTImage26FlareRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.Gemini25FlashImageRequest value) => new ImageGenerationRequest((global::ElevenLabs.Gemini25FlashImageRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.Gemini25FlashImageRequest?(ImageGenerationRequest @this) => @this.Gemini25FlashImage;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.Gemini25FlashImageRequest? value)
        {
            Gemini25FlashImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGemini25FlashImage(global::ElevenLabs.Gemini25FlashImageRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.Gemini3ProImageRequest value) => new ImageGenerationRequest((global::ElevenLabs.Gemini3ProImageRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.Gemini3ProImageRequest?(ImageGenerationRequest @this) => @this.Gemini3ProImage;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.Gemini3ProImageRequest? value)
        {
            Gemini3ProImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGemini3ProImage(global::ElevenLabs.Gemini3ProImageRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.Gemini31FlashImageRequest value) => new ImageGenerationRequest((global::ElevenLabs.Gemini31FlashImageRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.Gemini31FlashImageRequest?(ImageGenerationRequest @this) => @this.Gemini31FlashImage;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.Gemini31FlashImageRequest? value)
        {
            Gemini31FlashImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGemini31FlashImage(global::ElevenLabs.Gemini31FlashImageRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.Gemini31FlashLiteImageRequest value) => new ImageGenerationRequest((global::ElevenLabs.Gemini31FlashLiteImageRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.Gemini31FlashLiteImageRequest?(ImageGenerationRequest @this) => @this.Gemini31FlashLiteImage;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.Gemini31FlashLiteImageRequest? value)
        {
            Gemini31FlashLiteImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromGemini31FlashLiteImage(global::ElevenLabs.Gemini31FlashLiteImageRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.BytedanceSeedream5LiteRequest value) => new ImageGenerationRequest((global::ElevenLabs.BytedanceSeedream5LiteRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BytedanceSeedream5LiteRequest?(ImageGenerationRequest @this) => @this.BytedanceSeedream5Lite;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.BytedanceSeedream5LiteRequest? value)
        {
            BytedanceSeedream5Lite = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromBytedanceSeedream5Lite(global::ElevenLabs.BytedanceSeedream5LiteRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageGenerationRequest(global::ElevenLabs.BytedanceSeedream5ProRequest value) => new ImageGenerationRequest((global::ElevenLabs.BytedanceSeedream5ProRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.BytedanceSeedream5ProRequest?(ImageGenerationRequest @this) => @this.BytedanceSeedream5Pro;

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(global::ElevenLabs.BytedanceSeedream5ProRequest? value)
        {
            BytedanceSeedream5Pro = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageGenerationRequest FromBytedanceSeedream5Pro(global::ElevenLabs.BytedanceSeedream5ProRequest? value) => new ImageGenerationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public ImageGenerationRequest(
            global::ElevenLabs.ImageGenerationRequestDiscriminatorModelId? modelId,
            global::ElevenLabs.GPTImage1Request? gptImage1,
            global::ElevenLabs.GPTImage15Request? gptImage15,
            global::ElevenLabs.GPTImage2Request? gptImage2,
            global::ElevenLabs.GPTImage25SunburstRequest? gptImage25Sunburst,
            global::ElevenLabs.GPTImage25FlareRequest? gptImage25Flare,
            global::ElevenLabs.GPTImage26SunburstRequest? gptImage26Sunburst,
            global::ElevenLabs.GPTImage26FlareRequest? gptImage26Flare,
            global::ElevenLabs.Gemini25FlashImageRequest? gemini25FlashImage,
            global::ElevenLabs.Gemini3ProImageRequest? gemini3ProImage,
            global::ElevenLabs.Gemini31FlashImageRequest? gemini31FlashImage,
            global::ElevenLabs.Gemini31FlashLiteImageRequest? gemini31FlashLiteImage,
            global::ElevenLabs.BytedanceSeedream5LiteRequest? bytedanceSeedream5Lite,
            global::ElevenLabs.BytedanceSeedream5ProRequest? bytedanceSeedream5Pro
            )
        {
            ModelId = modelId;

            GptImage1 = gptImage1;
            GptImage15 = gptImage15;
            GptImage2 = gptImage2;
            GptImage25Sunburst = gptImage25Sunburst;
            GptImage25Flare = gptImage25Flare;
            GptImage26Sunburst = gptImage26Sunburst;
            GptImage26Flare = gptImage26Flare;
            Gemini25FlashImage = gemini25FlashImage;
            Gemini3ProImage = gemini3ProImage;
            Gemini31FlashImage = gemini31FlashImage;
            Gemini31FlashLiteImage = gemini31FlashLiteImage;
            BytedanceSeedream5Lite = bytedanceSeedream5Lite;
            BytedanceSeedream5Pro = bytedanceSeedream5Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            BytedanceSeedream5Pro as object ??
            BytedanceSeedream5Lite as object ??
            Gemini31FlashLiteImage as object ??
            Gemini31FlashImage as object ??
            Gemini3ProImage as object ??
            Gemini25FlashImage as object ??
            GptImage26Flare as object ??
            GptImage26Sunburst as object ??
            GptImage25Flare as object ??
            GptImage25Sunburst as object ??
            GptImage2 as object ??
            GptImage15 as object ??
            GptImage1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            GptImage1?.ToString() ??
            GptImage15?.ToString() ??
            GptImage2?.ToString() ??
            GptImage25Sunburst?.ToString() ??
            GptImage25Flare?.ToString() ??
            GptImage26Sunburst?.ToString() ??
            GptImage26Flare?.ToString() ??
            Gemini25FlashImage?.ToString() ??
            Gemini3ProImage?.ToString() ??
            Gemini31FlashImage?.ToString() ??
            Gemini31FlashLiteImage?.ToString() ??
            BytedanceSeedream5Lite?.ToString() ??
            BytedanceSeedream5Pro?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && IsBytedanceSeedream5Lite && !IsBytedanceSeedream5Pro || !IsGptImage1 && !IsGptImage15 && !IsGptImage2 && !IsGptImage25Sunburst && !IsGptImage25Flare && !IsGptImage26Sunburst && !IsGptImage26Flare && !IsGemini25FlashImage && !IsGemini3ProImage && !IsGemini31FlashImage && !IsGemini31FlashLiteImage && !IsBytedanceSeedream5Lite && IsBytedanceSeedream5Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.GPTImage1Request, TResult>? gptImage1 = null,
            global::System.Func<global::ElevenLabs.GPTImage15Request, TResult>? gptImage15 = null,
            global::System.Func<global::ElevenLabs.GPTImage2Request, TResult>? gptImage2 = null,
            global::System.Func<global::ElevenLabs.GPTImage25SunburstRequest, TResult>? gptImage25Sunburst = null,
            global::System.Func<global::ElevenLabs.GPTImage25FlareRequest, TResult>? gptImage25Flare = null,
            global::System.Func<global::ElevenLabs.GPTImage26SunburstRequest, TResult>? gptImage26Sunburst = null,
            global::System.Func<global::ElevenLabs.GPTImage26FlareRequest, TResult>? gptImage26Flare = null,
            global::System.Func<global::ElevenLabs.Gemini25FlashImageRequest, TResult>? gemini25FlashImage = null,
            global::System.Func<global::ElevenLabs.Gemini3ProImageRequest, TResult>? gemini3ProImage = null,
            global::System.Func<global::ElevenLabs.Gemini31FlashImageRequest, TResult>? gemini31FlashImage = null,
            global::System.Func<global::ElevenLabs.Gemini31FlashLiteImageRequest, TResult>? gemini31FlashLiteImage = null,
            global::System.Func<global::ElevenLabs.BytedanceSeedream5LiteRequest, TResult>? bytedanceSeedream5Lite = null,
            global::System.Func<global::ElevenLabs.BytedanceSeedream5ProRequest, TResult>? bytedanceSeedream5Pro = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (GptImage1 is { } __value0 && gptImage1 != null)
            {
                return gptImage1(__value0);
            }
            else if (GptImage15 is { } __value1 && gptImage15 != null)
            {
                return gptImage15(__value1);
            }
            else if (GptImage2 is { } __value2 && gptImage2 != null)
            {
                return gptImage2(__value2);
            }
            else if (GptImage25Sunburst is { } __value3 && gptImage25Sunburst != null)
            {
                return gptImage25Sunburst(__value3);
            }
            else if (GptImage25Flare is { } __value4 && gptImage25Flare != null)
            {
                return gptImage25Flare(__value4);
            }
            else if (GptImage26Sunburst is { } __value5 && gptImage26Sunburst != null)
            {
                return gptImage26Sunburst(__value5);
            }
            else if (GptImage26Flare is { } __value6 && gptImage26Flare != null)
            {
                return gptImage26Flare(__value6);
            }
            else if (Gemini25FlashImage is { } __value7 && gemini25FlashImage != null)
            {
                return gemini25FlashImage(__value7);
            }
            else if (Gemini3ProImage is { } __value8 && gemini3ProImage != null)
            {
                return gemini3ProImage(__value8);
            }
            else if (Gemini31FlashImage is { } __value9 && gemini31FlashImage != null)
            {
                return gemini31FlashImage(__value9);
            }
            else if (Gemini31FlashLiteImage is { } __value10 && gemini31FlashLiteImage != null)
            {
                return gemini31FlashLiteImage(__value10);
            }
            else if (BytedanceSeedream5Lite is { } __value11 && bytedanceSeedream5Lite != null)
            {
                return bytedanceSeedream5Lite(__value11);
            }
            else if (BytedanceSeedream5Pro is { } __value12 && bytedanceSeedream5Pro != null)
            {
                return bytedanceSeedream5Pro(__value12);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.GPTImage1Request>? gptImage1 = null,

            global::System.Action<global::ElevenLabs.GPTImage15Request>? gptImage15 = null,

            global::System.Action<global::ElevenLabs.GPTImage2Request>? gptImage2 = null,

            global::System.Action<global::ElevenLabs.GPTImage25SunburstRequest>? gptImage25Sunburst = null,

            global::System.Action<global::ElevenLabs.GPTImage25FlareRequest>? gptImage25Flare = null,

            global::System.Action<global::ElevenLabs.GPTImage26SunburstRequest>? gptImage26Sunburst = null,

            global::System.Action<global::ElevenLabs.GPTImage26FlareRequest>? gptImage26Flare = null,

            global::System.Action<global::ElevenLabs.Gemini25FlashImageRequest>? gemini25FlashImage = null,

            global::System.Action<global::ElevenLabs.Gemini3ProImageRequest>? gemini3ProImage = null,

            global::System.Action<global::ElevenLabs.Gemini31FlashImageRequest>? gemini31FlashImage = null,

            global::System.Action<global::ElevenLabs.Gemini31FlashLiteImageRequest>? gemini31FlashLiteImage = null,

            global::System.Action<global::ElevenLabs.BytedanceSeedream5LiteRequest>? bytedanceSeedream5Lite = null,

            global::System.Action<global::ElevenLabs.BytedanceSeedream5ProRequest>? bytedanceSeedream5Pro = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (GptImage1 is { } __value0)
            {
                gptImage1?.Invoke(__value0);
            }
            else if (GptImage15 is { } __value1)
            {
                gptImage15?.Invoke(__value1);
            }
            else if (GptImage2 is { } __value2)
            {
                gptImage2?.Invoke(__value2);
            }
            else if (GptImage25Sunburst is { } __value3)
            {
                gptImage25Sunburst?.Invoke(__value3);
            }
            else if (GptImage25Flare is { } __value4)
            {
                gptImage25Flare?.Invoke(__value4);
            }
            else if (GptImage26Sunburst is { } __value5)
            {
                gptImage26Sunburst?.Invoke(__value5);
            }
            else if (GptImage26Flare is { } __value6)
            {
                gptImage26Flare?.Invoke(__value6);
            }
            else if (Gemini25FlashImage is { } __value7)
            {
                gemini25FlashImage?.Invoke(__value7);
            }
            else if (Gemini3ProImage is { } __value8)
            {
                gemini3ProImage?.Invoke(__value8);
            }
            else if (Gemini31FlashImage is { } __value9)
            {
                gemini31FlashImage?.Invoke(__value9);
            }
            else if (Gemini31FlashLiteImage is { } __value10)
            {
                gemini31FlashLiteImage?.Invoke(__value10);
            }
            else if (BytedanceSeedream5Lite is { } __value11)
            {
                bytedanceSeedream5Lite?.Invoke(__value11);
            }
            else if (BytedanceSeedream5Pro is { } __value12)
            {
                bytedanceSeedream5Pro?.Invoke(__value12);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.GPTImage1Request>? gptImage1 = null,
            global::System.Action<global::ElevenLabs.GPTImage15Request>? gptImage15 = null,
            global::System.Action<global::ElevenLabs.GPTImage2Request>? gptImage2 = null,
            global::System.Action<global::ElevenLabs.GPTImage25SunburstRequest>? gptImage25Sunburst = null,
            global::System.Action<global::ElevenLabs.GPTImage25FlareRequest>? gptImage25Flare = null,
            global::System.Action<global::ElevenLabs.GPTImage26SunburstRequest>? gptImage26Sunburst = null,
            global::System.Action<global::ElevenLabs.GPTImage26FlareRequest>? gptImage26Flare = null,
            global::System.Action<global::ElevenLabs.Gemini25FlashImageRequest>? gemini25FlashImage = null,
            global::System.Action<global::ElevenLabs.Gemini3ProImageRequest>? gemini3ProImage = null,
            global::System.Action<global::ElevenLabs.Gemini31FlashImageRequest>? gemini31FlashImage = null,
            global::System.Action<global::ElevenLabs.Gemini31FlashLiteImageRequest>? gemini31FlashLiteImage = null,
            global::System.Action<global::ElevenLabs.BytedanceSeedream5LiteRequest>? bytedanceSeedream5Lite = null,
            global::System.Action<global::ElevenLabs.BytedanceSeedream5ProRequest>? bytedanceSeedream5Pro = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (GptImage1 is { } __value0)
            {
                gptImage1?.Invoke(__value0);
            }
            else if (GptImage15 is { } __value1)
            {
                gptImage15?.Invoke(__value1);
            }
            else if (GptImage2 is { } __value2)
            {
                gptImage2?.Invoke(__value2);
            }
            else if (GptImage25Sunburst is { } __value3)
            {
                gptImage25Sunburst?.Invoke(__value3);
            }
            else if (GptImage25Flare is { } __value4)
            {
                gptImage25Flare?.Invoke(__value4);
            }
            else if (GptImage26Sunburst is { } __value5)
            {
                gptImage26Sunburst?.Invoke(__value5);
            }
            else if (GptImage26Flare is { } __value6)
            {
                gptImage26Flare?.Invoke(__value6);
            }
            else if (Gemini25FlashImage is { } __value7)
            {
                gemini25FlashImage?.Invoke(__value7);
            }
            else if (Gemini3ProImage is { } __value8)
            {
                gemini3ProImage?.Invoke(__value8);
            }
            else if (Gemini31FlashImage is { } __value9)
            {
                gemini31FlashImage?.Invoke(__value9);
            }
            else if (Gemini31FlashLiteImage is { } __value10)
            {
                gemini31FlashLiteImage?.Invoke(__value10);
            }
            else if (BytedanceSeedream5Lite is { } __value11)
            {
                bytedanceSeedream5Lite?.Invoke(__value11);
            }
            else if (BytedanceSeedream5Pro is { } __value12)
            {
                bytedanceSeedream5Pro?.Invoke(__value12);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                GptImage1,
                typeof(global::ElevenLabs.GPTImage1Request),
                GptImage15,
                typeof(global::ElevenLabs.GPTImage15Request),
                GptImage2,
                typeof(global::ElevenLabs.GPTImage2Request),
                GptImage25Sunburst,
                typeof(global::ElevenLabs.GPTImage25SunburstRequest),
                GptImage25Flare,
                typeof(global::ElevenLabs.GPTImage25FlareRequest),
                GptImage26Sunburst,
                typeof(global::ElevenLabs.GPTImage26SunburstRequest),
                GptImage26Flare,
                typeof(global::ElevenLabs.GPTImage26FlareRequest),
                Gemini25FlashImage,
                typeof(global::ElevenLabs.Gemini25FlashImageRequest),
                Gemini3ProImage,
                typeof(global::ElevenLabs.Gemini3ProImageRequest),
                Gemini31FlashImage,
                typeof(global::ElevenLabs.Gemini31FlashImageRequest),
                Gemini31FlashLiteImage,
                typeof(global::ElevenLabs.Gemini31FlashLiteImageRequest),
                BytedanceSeedream5Lite,
                typeof(global::ElevenLabs.BytedanceSeedream5LiteRequest),
                BytedanceSeedream5Pro,
                typeof(global::ElevenLabs.BytedanceSeedream5ProRequest),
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
        public bool Equals(ImageGenerationRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage1Request?>.Default.Equals(GptImage1, other.GptImage1) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage15Request?>.Default.Equals(GptImage15, other.GptImage15) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage2Request?>.Default.Equals(GptImage2, other.GptImage2) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage25SunburstRequest?>.Default.Equals(GptImage25Sunburst, other.GptImage25Sunburst) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage25FlareRequest?>.Default.Equals(GptImage25Flare, other.GptImage25Flare) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage26SunburstRequest?>.Default.Equals(GptImage26Sunburst, other.GptImage26Sunburst) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.GPTImage26FlareRequest?>.Default.Equals(GptImage26Flare, other.GptImage26Flare) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.Gemini25FlashImageRequest?>.Default.Equals(Gemini25FlashImage, other.Gemini25FlashImage) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.Gemini3ProImageRequest?>.Default.Equals(Gemini3ProImage, other.Gemini3ProImage) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.Gemini31FlashImageRequest?>.Default.Equals(Gemini31FlashImage, other.Gemini31FlashImage) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.Gemini31FlashLiteImageRequest?>.Default.Equals(Gemini31FlashLiteImage, other.Gemini31FlashLiteImage) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BytedanceSeedream5LiteRequest?>.Default.Equals(BytedanceSeedream5Lite, other.BytedanceSeedream5Lite) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.BytedanceSeedream5ProRequest?>.Default.Equals(BytedanceSeedream5Pro, other.BytedanceSeedream5Pro)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ImageGenerationRequest obj1, ImageGenerationRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ImageGenerationRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ImageGenerationRequest obj1, ImageGenerationRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ImageGenerationRequest o && Equals(o);
        }
    }
}
