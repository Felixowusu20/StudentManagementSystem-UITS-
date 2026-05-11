using StudentPortalApi.Models;

namespace StudentPortalApi.Services;

public interface ITokenService
{
    TokenResult CreateToken(ApplicationUser user, IList<string> roles);
}

public sealed record TokenResult(string AccessToken, DateTimeOffset ExpiresAtUtc);

