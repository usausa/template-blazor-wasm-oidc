namespace Template.BlazorWasm.Backend.Host.Application.Authentication;

public sealed class AuthSetting
{
    [Required]
    public string Authority { get; set; } = default!;

    [Required]
    public string Audience { get; set; } = default!;

    public bool RequireHttpsMetadata { get; set; } = true;
}
