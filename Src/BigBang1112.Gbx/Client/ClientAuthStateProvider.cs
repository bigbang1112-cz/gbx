using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BigBang1112.Gbx.Client;

public class ClientAuthStateProvider : AuthenticationStateProvider
{
    // There is no login, so every visitor is anonymous.
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }

    internal static IEnumerable<Claim> ClaimStringsToClaims(IDictionary<string, List<string>> claimStrings)
    {
        foreach (var (type, values) in claimStrings)
        {
            foreach (var value in values)
            {
                yield return new Claim(type, value);
            }
        }
    }
}
