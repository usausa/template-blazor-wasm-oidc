namespace Template.BlazorWasm.Frontend.App.Components;

using Microsoft.AspNetCore.Components;

public abstract class AppComponentBase : ComponentBase, IDisposable
{
    private List<IDisposable>? disposables;

    private CancellationTokenSource? cancellation;

    protected ICollection<IDisposable> Disposables => disposables ??= [];

    protected bool Busy { get; private set; }

    protected bool IsLoading { get; private set; }

    protected bool IsRunning { get; private set; }

    protected bool IsBusy => IsLoading || IsRunning || Busy;

    protected CancellationToken CancellationToken => (cancellation ??= new CancellationTokenSource()).Token;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        if (cancellation is not null)
        {
            cancellation.Cancel();
            cancellation.Dispose();
            cancellation = null;
        }

        if (disposables is not null)
        {
            foreach (var disposable in disposables)
            {
                disposable.Dispose();
            }

            disposables = null;
        }
    }

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy)
        {
            return;
        }

        Busy = true;
        try
        {
            await action();
        }
        finally
        {
            Busy = false;
        }
    }

    protected async Task LoadAsync(Func<Task> load)
    {
        IsLoading = true;
        try
        {
            await load();
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected async Task WriteAsync(Func<Task> operation, Func<Task>? reload = null)
    {
        IsRunning = true;
        try
        {
            await operation();
            if (reload is not null)
            {
                await reload();
            }
        }
        finally
        {
            IsRunning = false;
        }
    }
}
