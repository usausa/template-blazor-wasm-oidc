namespace Template.BlazorWasm.Frontend.App.Components;

using Microsoft.Extensions.Logging;

internal static partial class Log
{
    [LoggerMessage(Level = LogLevel.Error, Message = "Page load failed.")]
    public static partial void ErrorPageLoadFailed(this ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Error, Message = "Page write failed.")]
    public static partial void ErrorPageWriteFailed(this ILogger logger, Exception ex);
}
