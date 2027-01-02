namespace Template.BlazorWasm;

using System.Text.RegularExpressions;

using Microsoft.Playwright;

public sealed class DataCrudTests : E2ETestBase
{
    private const int ServerPort = 8080;

    private static void SkipUnlessOidcEnabled() =>
        Assert.SkipUnless(Environment.GetEnvironmentVariable("E2E_OIDC") == "1", "Keycloakが必要なため、E2E_OIDC=1のときのみ実行する");

    private async Task LoginAsync(string address)
    {
        await Page.GotoAsync(address + "/");

        // Login
        await Expect(Page.Locator("#username")).ToBeVisibleAsync();
        await Page.Locator("#username").FillAsync("admin");
        await Page.Locator("#password").FillAsync("admin");
        await Page.Locator("#kc-login").ClickAsync();

        await Expect(Page).ToHaveTitleAsync(new Regex("ホーム.*"));
    }

    [Fact]
    public async Task LoginShowsHomePage()
    {
        SkipUnlessOidcEnabled();

        // Given
        await using var factory = new E2EApplicationFactory();
        factory.UseKestrel(ServerPort);
        factory.StartServer();

        // When & Then
        await LoginAsync(factory.ServerAddress);
    }

    [Fact]
    public async Task CreateDataShowsInGrid()
    {
        SkipUnlessOidcEnabled();

        // Given
        await using var factory = new E2EApplicationFactory();
        factory.UseKestrel(ServerPort);
        factory.StartServer();

        await LoginAsync(factory.ServerAddress);

        // When
        await Page.GotoAsync(factory.ServerAddress + "/data");
        await Page.Locator("fluent-button", new PageLocatorOptions { HasTextString = "新規作成" }).ClickAsync();
        await Expect(Page.Locator("fluent-dialog fluent-text-input input").Nth(0)).ToBeVisibleAsync();
        await Page.Locator("fluent-dialog fluent-text-input input").Nth(0).FillAsync("E2EItem");
        await Page.Locator("fluent-dialog fluent-text-input input").Nth(1).FillAsync("123");
        await Page.Locator("fluent-dialog fluent-button", new PageLocatorOptions { HasTextString = "保存" }).ClickAsync();

        // Then
        await Expect(Page.GetByText("データを作成しました")).ToBeVisibleAsync();
        await Expect(Page.Locator("table")).ToContainTextAsync("E2EItem");
    }
}
