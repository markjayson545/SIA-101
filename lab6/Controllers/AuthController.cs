using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ITSecBRestDemo.Authentication;
using ITSecBRestDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITSecBRestDemo.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(MovieContext database, IPasswordHasher<UserAccount> passwords) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResult>> Login(LoginRequest input, CancellationToken cancellationToken)
    {
        var username = input.Username.Trim();
        var user = await database.Users.AsNoTracking().SingleOrDefaultAsync(item => item.Username == username, cancellationToken);
        if (user is null || passwords.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
            return Unauthorized();

        var token = new ApiToken { TokenId = Guid.NewGuid(), UserId = user.UserId, CreatedAt = DateTime.UtcNow };
        database.Tokens.Add(token);
        await database.SaveChangesAsync(cancellationToken);
        return new LoginResult(token.TokenId, user.Username);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var tokenId = Guid.Parse(User.FindFirstValue(TokenAuthentication.TokenClaim)!);
        var now = DateTime.UtcNow;
        await database.Tokens.Where(token => token.TokenId == tokenId && token.Status == ApiToken.LoggedIn)
            .ExecuteUpdateAsync(update => update.SetProperty(token => token.Status, ApiToken.LoggedOut)
                .SetProperty(token => token.RevokedAt, (DateTime?)now), cancellationToken);
        return NoContent();
    }
}

public record LoginRequest(
    [Required, StringLength(50)] string Username,
    [Required, StringLength(256)] string Password);

public record LoginResult(Guid Token, string Username);
