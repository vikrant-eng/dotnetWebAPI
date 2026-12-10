using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApplication.API.Configuration;
using MyApplication.API.DTOs;

namespace MyApplication.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(ITokenService tokens) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    public IActionResult CreateToken([FromBody] TokenRequest request)
    {
        if (!tokens.ValidateBootstrapCredentials(request.Username, request.Password))
            return Unauthorized(ApiResponse<object>.Fail("Invalid credentials."));
        var (token, expiresAtUtc) = tokens.Create(request.Username);
        return Ok(ApiResponse<TokenResponse>.Ok(new TokenResponse(token, expiresAtUtc)));
    }
}
