namespace Template.BlazorWasm.Frontend.App.Components;

public sealed class RedirectToLogin : ComponentBase
{
    [Inject]
    public required NavigationManager Navigation { get; set; }

    protected override void OnInitialized() =>
        Navigation.NavigateToLogin("authentication/login");
}
