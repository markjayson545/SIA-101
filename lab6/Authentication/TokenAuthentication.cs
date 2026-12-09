using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using ITSecBRestDemo.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ITSecBRestDemo.Authentication;

public class TokenAuthentication(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    MovieContext database) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public new const string Scheme = "Bearer";
    public const string TokenClaim = "token_id";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (string.IsNullOrEmpty(header))
            return AuthenticateResult.NoResult();

        if (!AuthenticationHeaderValue.TryParse(header, out var credential) ||
            !string.Equals(credential.Scheme, Scheme, StringComparison.OrdinalIgnoreCase) ||
            !Guid.TryParseExact(credential.Parameter, "D", out var tokenId))
            return AuthenticateResult.Fail("Invalid bearer token.");

        var active = await database.Tokens.AnyAsync(token => token.TokenId == tokenId && token.Status == ApiToken.LoggedIn,
            Context.RequestAborted);
        if (!active)
            return AuthenticateResult.Fail("Inactive bearer token.");

        var identity = new ClaimsIdentity([new Claim(TokenClaim, tokenId.ToString())], Scheme);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = Scheme;
        return base.HandleChallengeAsync(properties);
    }
}
