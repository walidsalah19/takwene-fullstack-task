using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Takwene.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Takwene.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IConfiguration configuration,
    IJwtTokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        var configuredUsername = configuration["DemoUser:Username"];
        var passwordHash = configuration["DemoUser:PasswordHash"];
        if (string.IsNullOrWhiteSpace(configuredUsername) || string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new InvalidOperationException("Demo login credentials are not configured.");
        }

        var usernameMatches = FixedTimeEquals(request.Username, configuredUsername);
        var passwordMatches = VerifyPassword(request.Password, passwordHash);
        if (!(usernameMatches & passwordMatches))
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid username or password."
            });
        }

        return Ok(new LoginResponse(tokenService.CreateToken(configuredUsername), "Bearer", 3600));
    }

    private static bool VerifyPassword(string password, string encodedHash)
    {
        var parts = encodedHash.Split('$');
        if (parts.Length != 4
            || parts[0] != "PBKDF2-SHA256"
            || !int.TryParse(parts[1], out var iterations)
            || iterations is < 100_000 or > 2_000_000)
        {
            throw new InvalidOperationException("The configured demo password hash is invalid.");
        }

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expectedHash = Convert.FromBase64String(parts[3]);
            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("The configured demo password hash is invalid.", exception);
        }
    }

    private static bool FixedTimeEquals(string first, string second)
    {
        var firstBytes = Encoding.UTF8.GetBytes(first);
        var secondBytes = Encoding.UTF8.GetBytes(second);
        return firstBytes.Length == secondBytes.Length
            && CryptographicOperations.FixedTimeEquals(firstBytes, secondBytes);
    }
}

public sealed class LoginRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Username { get; init; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}

public sealed record LoginResponse(string AccessToken, string TokenType, int ExpiresIn);
