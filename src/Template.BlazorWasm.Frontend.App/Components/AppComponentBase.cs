namespace Template.BlazorWasm.Frontend.App.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.FluentUI.AspNetCore.Components;

public abstract class AppComponentBase : ComponentBase, IDisposable
{
    private const string LoadFailedMessage = "読み込めませんでした";

    private const string WriteFailedMessage = "処理できませんでした";

    private List<IDisposable>? disposables;

    private CancellationTokenSource? cancellation;

    private bool gridFailed;

    [Inject]
    public required ILogger<AppComponentBase> Logger { get; set; }

    [Inject]
    public required INotificationService NotificationService { get; set; }

    protected ICollection<IDisposable> Disposables => disposables ??= [];

    protected bool Busy { get; private set; }

    protected bool IsLoading { get; private set; }

    protected bool IsRunning { get; private set; }

    protected bool IsBusy => IsLoading || IsRunning || Busy;

    protected string? ErrorMessage { get; set; }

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
        ErrorMessage = null;
        gridFailed = false;
        try
        {
            await load();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Logger.ErrorPageLoadFailed(ex);
            ErrorMessage = LoadFailedMessage;
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected async ValueTask<GridItemsProviderResult<T>> LoadGridAsync<T>(Func<Task<GridItemsProviderResult<T>>> load)
    {
        try
        {
            var result = await load();
            if (gridFailed)
            {
                gridFailed = false;
                ErrorMessage = null;
                StateHasChanged();
            }

            return result;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Logger.ErrorPageLoadFailed(ex);
            gridFailed = true;
            ErrorMessage = LoadFailedMessage;
            StateHasChanged();
            return GridItemsProviderResult.From<T>([], 0);
        }
    }

    protected async Task WriteAsync(Func<Task> operation, Func<Task>? reload = null)
    {
        IsRunning = true;
        ErrorMessage = null;
        gridFailed = false;
        try
        {
            await operation();
            if (reload is not null)
            {
                await reload();
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Logger.ErrorPageWriteFailed(ex);
            ErrorMessage = WriteFailedMessage;
            await NotificationService.ShowErrorToastAsync(WriteFailedMessage);
        }
        finally
        {
            IsRunning = false;
        }
    }
}
