#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Author15 : global::System.IEquatable<Author15>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TicketSecondaryAssigneeChangedEventResponseAuthorDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TicketEventRequesterAuthorResponse? Requester { get; init; }
#else
        public global::ElevenLabs.TicketEventRequesterAuthorResponse? Requester { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Requester))]
#endif
        public bool IsRequester => Requester != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRequester(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TicketEventRequesterAuthorResponse? value)
        {
            value = Requester;
            return IsRequester;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TicketEventRequesterAuthorResponse PickRequester() => Requester is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Requester' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TicketEventThirdPartyAuthorResponse? ThirdParty { get; init; }
#else
        public global::ElevenLabs.TicketEventThirdPartyAuthorResponse? ThirdParty { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ThirdParty))]
#endif
        public bool IsThirdParty => ThirdParty != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickThirdParty(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TicketEventThirdPartyAuthorResponse? value)
        {
            value = ThirdParty;
            return IsThirdParty;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TicketEventThirdPartyAuthorResponse PickThirdParty() => ThirdParty is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ThirdParty' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TicketEventAIAgentAuthorResponse? AiAgent { get; init; }
#else
        public global::ElevenLabs.TicketEventAIAgentAuthorResponse? AiAgent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AiAgent))]
#endif
        public bool IsAiAgent => AiAgent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAiAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TicketEventAIAgentAuthorResponse? value)
        {
            value = AiAgent;
            return IsAiAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TicketEventAIAgentAuthorResponse PickAiAgent() => AiAgent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AiAgent' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.TicketEventHumanAgentAuthorResponse? HumanAgent { get; init; }
#else
        public global::ElevenLabs.TicketEventHumanAgentAuthorResponse? HumanAgent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(HumanAgent))]
#endif
        public bool IsHumanAgent => HumanAgent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickHumanAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.TicketEventHumanAgentAuthorResponse? value)
        {
            value = HumanAgent;
            return IsHumanAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.TicketEventHumanAgentAuthorResponse PickHumanAgent() => HumanAgent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'HumanAgent' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Author15(global::ElevenLabs.TicketEventRequesterAuthorResponse value) => new Author15((global::ElevenLabs.TicketEventRequesterAuthorResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TicketEventRequesterAuthorResponse?(Author15 @this) => @this.Requester;

        /// <summary>
        ///
        /// </summary>
        public Author15(global::ElevenLabs.TicketEventRequesterAuthorResponse? value)
        {
            Requester = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Author15 FromRequester(global::ElevenLabs.TicketEventRequesterAuthorResponse? value) => new Author15(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Author15(global::ElevenLabs.TicketEventThirdPartyAuthorResponse value) => new Author15((global::ElevenLabs.TicketEventThirdPartyAuthorResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TicketEventThirdPartyAuthorResponse?(Author15 @this) => @this.ThirdParty;

        /// <summary>
        ///
        /// </summary>
        public Author15(global::ElevenLabs.TicketEventThirdPartyAuthorResponse? value)
        {
            ThirdParty = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Author15 FromThirdParty(global::ElevenLabs.TicketEventThirdPartyAuthorResponse? value) => new Author15(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Author15(global::ElevenLabs.TicketEventAIAgentAuthorResponse value) => new Author15((global::ElevenLabs.TicketEventAIAgentAuthorResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TicketEventAIAgentAuthorResponse?(Author15 @this) => @this.AiAgent;

        /// <summary>
        ///
        /// </summary>
        public Author15(global::ElevenLabs.TicketEventAIAgentAuthorResponse? value)
        {
            AiAgent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Author15 FromAiAgent(global::ElevenLabs.TicketEventAIAgentAuthorResponse? value) => new Author15(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Author15(global::ElevenLabs.TicketEventHumanAgentAuthorResponse value) => new Author15((global::ElevenLabs.TicketEventHumanAgentAuthorResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.TicketEventHumanAgentAuthorResponse?(Author15 @this) => @this.HumanAgent;

        /// <summary>
        ///
        /// </summary>
        public Author15(global::ElevenLabs.TicketEventHumanAgentAuthorResponse? value)
        {
            HumanAgent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Author15 FromHumanAgent(global::ElevenLabs.TicketEventHumanAgentAuthorResponse? value) => new Author15(value);

        /// <summary>
        ///
        /// </summary>
        public Author15(
            global::ElevenLabs.TicketSecondaryAssigneeChangedEventResponseAuthorDiscriminatorType? type,
            global::ElevenLabs.TicketEventRequesterAuthorResponse? requester,
            global::ElevenLabs.TicketEventThirdPartyAuthorResponse? thirdParty,
            global::ElevenLabs.TicketEventAIAgentAuthorResponse? aiAgent,
            global::ElevenLabs.TicketEventHumanAgentAuthorResponse? humanAgent
            )
        {
            Type = type;

            Requester = requester;
            ThirdParty = thirdParty;
            AiAgent = aiAgent;
            HumanAgent = humanAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            HumanAgent as object ??
            AiAgent as object ??
            ThirdParty as object ??
            Requester as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Requester?.ToString() ??
            ThirdParty?.ToString() ??
            AiAgent?.ToString() ??
            HumanAgent?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsRequester && !IsThirdParty && !IsAiAgent && !IsHumanAgent || !IsRequester && IsThirdParty && !IsAiAgent && !IsHumanAgent || !IsRequester && !IsThirdParty && IsAiAgent && !IsHumanAgent || !IsRequester && !IsThirdParty && !IsAiAgent && IsHumanAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.TicketEventRequesterAuthorResponse, TResult>? requester = null,
            global::System.Func<global::ElevenLabs.TicketEventThirdPartyAuthorResponse, TResult>? thirdParty = null,
            global::System.Func<global::ElevenLabs.TicketEventAIAgentAuthorResponse, TResult>? aiAgent = null,
            global::System.Func<global::ElevenLabs.TicketEventHumanAgentAuthorResponse, TResult>? humanAgent = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Requester is { } __value0 && requester != null)
            {
                return requester(__value0);
            }
            else if (ThirdParty is { } __value1 && thirdParty != null)
            {
                return thirdParty(__value1);
            }
            else if (AiAgent is { } __value2 && aiAgent != null)
            {
                return aiAgent(__value2);
            }
            else if (HumanAgent is { } __value3 && humanAgent != null)
            {
                return humanAgent(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.TicketEventRequesterAuthorResponse>? requester = null,

            global::System.Action<global::ElevenLabs.TicketEventThirdPartyAuthorResponse>? thirdParty = null,

            global::System.Action<global::ElevenLabs.TicketEventAIAgentAuthorResponse>? aiAgent = null,

            global::System.Action<global::ElevenLabs.TicketEventHumanAgentAuthorResponse>? humanAgent = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Requester is { } __value0)
            {
                requester?.Invoke(__value0);
            }
            else if (ThirdParty is { } __value1)
            {
                thirdParty?.Invoke(__value1);
            }
            else if (AiAgent is { } __value2)
            {
                aiAgent?.Invoke(__value2);
            }
            else if (HumanAgent is { } __value3)
            {
                humanAgent?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.TicketEventRequesterAuthorResponse>? requester = null,
            global::System.Action<global::ElevenLabs.TicketEventThirdPartyAuthorResponse>? thirdParty = null,
            global::System.Action<global::ElevenLabs.TicketEventAIAgentAuthorResponse>? aiAgent = null,
            global::System.Action<global::ElevenLabs.TicketEventHumanAgentAuthorResponse>? humanAgent = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Requester is { } __value0)
            {
                requester?.Invoke(__value0);
            }
            else if (ThirdParty is { } __value1)
            {
                thirdParty?.Invoke(__value1);
            }
            else if (AiAgent is { } __value2)
            {
                aiAgent?.Invoke(__value2);
            }
            else if (HumanAgent is { } __value3)
            {
                humanAgent?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Requester,
                typeof(global::ElevenLabs.TicketEventRequesterAuthorResponse),
                ThirdParty,
                typeof(global::ElevenLabs.TicketEventThirdPartyAuthorResponse),
                AiAgent,
                typeof(global::ElevenLabs.TicketEventAIAgentAuthorResponse),
                HumanAgent,
                typeof(global::ElevenLabs.TicketEventHumanAgentAuthorResponse),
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
        public bool Equals(Author15 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TicketEventRequesterAuthorResponse?>.Default.Equals(Requester, other.Requester) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TicketEventThirdPartyAuthorResponse?>.Default.Equals(ThirdParty, other.ThirdParty) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TicketEventAIAgentAuthorResponse?>.Default.Equals(AiAgent, other.AiAgent) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.TicketEventHumanAgentAuthorResponse?>.Default.Equals(HumanAgent, other.HumanAgent)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Author15 obj1, Author15 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Author15>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Author15 obj1, Author15 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Author15 o && Equals(o);
        }
    }
}
