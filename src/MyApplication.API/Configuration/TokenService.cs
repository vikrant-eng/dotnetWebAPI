using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace MyApplication.API.Configuration;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) Create(string username);
    bool ValidateBootstrapCredentials(string username, string password);
}

public sealed class TokenService(IOptions<JwtOptions> jwt, IOptions<BootstrapAuthOptions> auth) : ITokenService
{
    public (string Token, DateTime ExpiresAtUtc) Create(string username)
    {
        var settings = jwt.Value;
        var expiry = DateTime.UtcNow.AddMinutes(settings.ExpirationMinutes);
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(settings.Issuer, settings.Audience,
            [new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, "Admin")],
            expires: expiry, signingCredentials: credentials);
        return (new JwtSecurityTokenHandler().WriteToken(token), expiry);
    }

    public bool ValidateBootstrapCredentials(string username, string password)
    {
        var configured = auth.Value;
        if (string.IsNullOrEmpty(configured.Username) || string.IsNullOrEmpty(configured.Password)) return false;
        return FixedTimeEquals(configured.Username, username) && FixedTimeEquals(configured.Password, password);
    }

    private static bool FixedTimeEquals(string expected, string actual) =>
        CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(expected)), SHA256.HashData(Encoding.UTF8.GetBytes(actual)));
}
