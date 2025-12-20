using System.Collections.Concurrent;

namespace OpenSale.Services;

public class FileProcessingRequest
{
    public string FileName { get; set; } = string.Empty;
    public string FileContent { get; set; } = string.Empty;
}

public class FileProcessingQueue
{
    private readonly ConcurrentQueue<FileProcessingRequest> _queue = new();
    private readonly SemaphoreSlim _signal = new (0);
    public void Enqueue(FileProcessingRequest request)
    {
        _queue.Enqueue(request);
        _signal.Release();
    }

    public async Task<FileProcessingRequest?> DequeueAsync(CancellationToken cancellationToken)
    {
        await _signal.WaitAsync(cancellationToken);
        _queue.TryDequeue(out var request);
        return request;
    }
}