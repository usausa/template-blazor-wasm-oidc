namespace Template.BlazorWasm.Frontend.App.Services;

public static class ValidationProblem
{
    private static readonly Dictionary<string, string[]> Empty = [];

    public static IReadOnlyDictionary<string, string[]> ParseErrors(string? response)
    {
        if (String.IsNullOrEmpty(response))
        {
            return Empty;
        }

        try
        {
            using var document = JsonDocument.Parse(response);
            return document.RootElement.TryGetProperty("errors", out var errors)
                ? errors.Deserialize<Dictionary<string, string[]>>() ?? Empty
                : Empty;
        }
        catch (JsonException)
        {
            return Empty;
        }
    }
}
