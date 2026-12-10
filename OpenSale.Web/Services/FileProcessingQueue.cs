using System.Collections.Concurrent;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OpenSale.Web.Services;

public class FileProcessingRequest
{   
    public string FileName { get; set; } = string.Empty;
    public string FileContent { get; set; } = string.Empty;
}

public class FileProcessingQueue : INotifyPropertyChanged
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


    public int RecordsProcessed
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(RecordsProcessed));
        }
    }

    public bool ProcessFinished
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(ProcessFinished));
        }
    }

    public bool ProcessedFailed
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(ProcessedFailed));
        }
    }

    public int AddedField
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(AddedField));
        }
    }
    public int RemovedFields
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(RemovedFields));
        }
    }
    
    public int UpdatedFields
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(UpdatedFields));
        }
    }

    public string ErrorMessage
    {
        get => field;
        set {
            field = value;
            OnPropertyChanged(nameof(ErrorMessage));
        }
    } = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}