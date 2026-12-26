namespace ElevenLabs;

/// <summary>
/// An <see cref="HttpContent"/> over caller-owned (borrowed) memory: the
/// bytes are written straight to the transport stream without the SDK
/// copying them into a <see cref="byte"/> array. The content length is
/// known up front and serialization can be repeated over the same memory
/// (for example by a fresh content instance on a retry attempt), so the
/// caller must keep the memory alive and unmodified until the whole
/// operation, including any retries, has completed. The SDK never retains
/// or copies the borrowed memory.
/// </summary>
internal sealed class BorrowedRawContent : HttpContent
{
    private readonly ReadOnlyMemory<byte> _data;

    public BorrowedRawContent(ReadOnlyMemory<byte> data, string contentType)
    {
        _data = data;
        Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _data.Length;
        return true;
    }

    protected override Task SerializeToStreamAsync(
        Stream stream, System.Net.TransportContext? context)
        => SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override async Task SerializeToStreamAsync(
        Stream stream,
        System.Net.TransportContext? context,
        CancellationToken cancellationToken)
        => await stream.WriteAsync(_data, cancellationToken).ConfigureAwait(false);
}
