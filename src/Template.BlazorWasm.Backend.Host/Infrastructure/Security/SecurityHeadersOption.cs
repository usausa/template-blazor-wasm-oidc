namespace Template.BlazorWasm.Backend.Host.Infrastructure.Security;

public sealed class SecurityHeadersOption
{
    public bool ReportOnly { get; set; }

    public string? ContentSecurityPolicy { get; set; }
}
