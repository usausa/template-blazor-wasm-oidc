namespace Template.BlazorWasm.Frontend.App.Infrastructure.Authentication;

using Microsoft.AspNetCore.Components.WebAssembly.Authentication.Internal;

public sealed class KeycloakClaimsPrincipalFactory : AccountClaimsPrincipalFactory<RemoteUserAccount>
{
    public KeycloakClaimsPrincipalFactory(IAccessTokenProviderAccessor accessor)
        : base(accessor)
    {
    }

    public override async ValueTask<ClaimsPrincipal> CreateUserAsync(RemoteUserAccount? account, RemoteAuthenticationUserOptions options)
    {
        var user = await base.CreateUserAsync(account!, options);

        if ((user.Identity is ClaimsIdentity identity) &&
            (account is not null) &&
            account.AdditionalProperties.TryGetValue("realm_access", out var value) &&
            (value is JsonElement element))
        {
            foreach (var role in KeycloakRealmRoles.Parse(element))
            {
                identity.AddClaim(new Claim(options.RoleClaim ?? "role", role));
            }
        }

        return user;
    }
}
