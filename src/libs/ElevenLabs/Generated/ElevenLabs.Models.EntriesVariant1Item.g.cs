#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct EntriesVariant1Item : global::System.IEquatable<EntriesVariant1Item>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.KnowledgeBaseDocumentEntry? Document { get; init; }
#else
        public global::ElevenLabs.KnowledgeBaseDocumentEntry? Document { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Document))]
#endif
        public bool IsDocument => Document != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDocument(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.KnowledgeBaseDocumentEntry? value)
        {
            value = Document;
            return IsDocument;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseDocumentEntry PickDocument() => Document is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Document' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ElevenLabs.KnowledgeBaseChunkEntry? Chunk { get; init; }
#else
        public global::ElevenLabs.KnowledgeBaseChunkEntry? Chunk { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Chunk))]
#endif
        public bool IsChunk => Chunk != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChunk(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ElevenLabs.KnowledgeBaseChunkEntry? value)
        {
            value = Chunk;
            return IsChunk;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ElevenLabs.KnowledgeBaseChunkEntry PickChunk() => Chunk is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Chunk' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator EntriesVariant1Item(global::ElevenLabs.KnowledgeBaseDocumentEntry value) => new EntriesVariant1Item((global::ElevenLabs.KnowledgeBaseDocumentEntry?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.KnowledgeBaseDocumentEntry?(EntriesVariant1Item @this) => @this.Document;

        /// <summary>
        ///
        /// </summary>
        public EntriesVariant1Item(global::ElevenLabs.KnowledgeBaseDocumentEntry? value)
        {
            Document = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EntriesVariant1Item FromDocument(global::ElevenLabs.KnowledgeBaseDocumentEntry? value) => new EntriesVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EntriesVariant1Item(global::ElevenLabs.KnowledgeBaseChunkEntry value) => new EntriesVariant1Item((global::ElevenLabs.KnowledgeBaseChunkEntry?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ElevenLabs.KnowledgeBaseChunkEntry?(EntriesVariant1Item @this) => @this.Chunk;

        /// <summary>
        ///
        /// </summary>
        public EntriesVariant1Item(global::ElevenLabs.KnowledgeBaseChunkEntry? value)
        {
            Chunk = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EntriesVariant1Item FromChunk(global::ElevenLabs.KnowledgeBaseChunkEntry? value) => new EntriesVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public EntriesVariant1Item(
            global::ElevenLabs.KnowledgeBaseToolResultModelEntriesVariant1ItemDiscriminatorType? type,
            global::ElevenLabs.KnowledgeBaseDocumentEntry? document,
            global::ElevenLabs.KnowledgeBaseChunkEntry? chunk
            )
        {
            Type = type;

            Document = document;
            Chunk = chunk;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Chunk as object ??
            Document as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Document?.ToString() ??
            Chunk?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsDocument && !IsChunk || !IsDocument && IsChunk;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ElevenLabs.KnowledgeBaseDocumentEntry, TResult>? document = null,
            global::System.Func<global::ElevenLabs.KnowledgeBaseChunkEntry, TResult>? chunk = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Document is { } __value0 && document != null)
            {
                return document(__value0);
            }
            else if (Chunk is { } __value1 && chunk != null)
            {
                return chunk(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ElevenLabs.KnowledgeBaseDocumentEntry>? document = null,

            global::System.Action<global::ElevenLabs.KnowledgeBaseChunkEntry>? chunk = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Document is { } __value0)
            {
                document?.Invoke(__value0);
            }
            else if (Chunk is { } __value1)
            {
                chunk?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ElevenLabs.KnowledgeBaseDocumentEntry>? document = null,
            global::System.Action<global::ElevenLabs.KnowledgeBaseChunkEntry>? chunk = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Document is { } __value0)
            {
                document?.Invoke(__value0);
            }
            else if (Chunk is { } __value1)
            {
                chunk?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Document,
                typeof(global::ElevenLabs.KnowledgeBaseDocumentEntry),
                Chunk,
                typeof(global::ElevenLabs.KnowledgeBaseChunkEntry),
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
        public bool Equals(EntriesVariant1Item other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.KnowledgeBaseDocumentEntry?>.Default.Equals(Document, other.Document) &&
                global::System.Collections.Generic.EqualityComparer<global::ElevenLabs.KnowledgeBaseChunkEntry?>.Default.Equals(Chunk, other.Chunk)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(EntriesVariant1Item obj1, EntriesVariant1Item obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<EntriesVariant1Item>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(EntriesVariant1Item obj1, EntriesVariant1Item obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is EntriesVariant1Item o && Equals(o);
        }
    }
}
