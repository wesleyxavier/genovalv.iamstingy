using MaoDeVaca.Application.Abstractions;

namespace MaoDeVaca.Infrastructure.Timers;

/// <summary>
/// Implementação de temporizador baseada em <see cref="CancellationTokenSource"/> e <see cref="Task.Delay(TimeSpan, CancellationToken)"/>.
/// </summary>
public sealed class SystemUndoTimer : IUndoTimer, IDisposable
{
    private readonly object _sync = new();
    private CancellationTokenSource? _cts;
    private bool _disposed;

    public void Schedule(TimeSpan delay, Action onElapsed)
    {
        ArgumentNullException.ThrowIfNull(onElapsed);
        ArgumentOutOfRangeException.ThrowIfLessThan(delay, TimeSpan.Zero);

        CancellationTokenSource cts;
        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            CancelLocked();
            cts = new CancellationTokenSource();
            _cts = cts;
        }

        _ = RunAsync(cts, delay, onElapsed);
    }

    public void Cancel()
    {
        lock (_sync)
        {
            CancelLocked();
        }
    }

    public void Dispose()
    {
        lock (_sync)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            CancelLocked();
        }
    }

    private void CancelLocked()
    {
        if (_cts is null)
        {
            return;
        }

        var existing = _cts;
        _cts = null;
        existing.Cancel();
        existing.Dispose();
    }

    private async Task RunAsync(CancellationTokenSource cts, TimeSpan delay, Action onElapsed)
    {
        try
        {
            await Task.Delay(delay, cts.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        lock (_sync)
        {
            if (_disposed || !ReferenceEquals(_cts, cts))
            {
                return;
            }

            _cts = null;
        }

        cts.Dispose();
        onElapsed();
    }
}
