using System.Security.Cryptography;
using System.Text;
using CardGenerator.Application.Commands.Login;
using CardGenerator.Application.Commands.Logout;
using CardGenerator.Application.Commands.RegisterUser;
using CardGenerator.Application.Commands.RotateRefreshToken;
using CardGenerator.Application.Commands.Signup;
using CardGenerator.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    public record RegisterRequest(string Email);

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var expectedKey = _configuration["Auth:RegistrationKey"] ?? _configuration["Auth__RegistrationKey"];
        if (string.IsNullOrWhiteSpace(expectedKey))
        {
            return NotFound(new { error = "Rota de cadastro desabilitada ou chave não configurada." });
        }

        if (!Request.Headers.TryGetValue("X-Registration-Key", out var providedKeyValues) ||
            string.IsNullOrEmpty(providedKeyValues.ToString()))
        {
            return Unauthorized(new { error = "Chave de cadastro não informada." });
        }

        var providedKey = providedKeyValues.ToString();
        var expectedBytes = Encoding.UTF8.GetBytes(expectedKey);
        var providedBytes = Encoding.UTF8.GetBytes(providedKey);

        var expectedHash = SHA256.HashData(expectedBytes);
        var providedHash = SHA256.HashData(providedBytes);

        if (!CryptographicOperations.FixedTimeEquals(expectedHash, providedHash))
        {
            return Unauthorized(new { error = "Chave de cadastro inválida." });
        }

        try
        {
            var result = await _mediator.Send(new RegisterUserCommand(request?.Email ?? string.Empty));
            return StatusCode(StatusCodes.Status201Created, new
            {
                email = result.Email,
                password = result.Password
            });
        }
        catch (UserAlreadyExistsException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { error = ex.Message, errors = ex.Errors });
        }
    }

    public record SignupRequest(string Email, string Password);

    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] SignupRequest request)
    {
        try
        {
            var result = await _mediator.Send(new SignupCommand(request?.Email ?? string.Empty, request?.Password ?? string.Empty));
            return StatusCode(StatusCodes.Status201Created, new
            {
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken
            });
        }
        catch (RegistrationClosedException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { error = ex.Message });
        }
        catch (UserAlreadyExistsException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { error = ex.Message, errors = ex.Errors });
        }
    }

    public record LoginRequest(string Email, string Password);

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _mediator.Send(new LoginCommand(request?.Email ?? string.Empty, request?.Password ?? string.Empty));
            return Ok(new
            {
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken
            });
        }
        catch (InvalidCredentialsException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    public record RefreshRequest(string RefreshToken);

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        try
        {
            var result = await _mediator.Send(new RefreshTokenCommand(request?.RefreshToken ?? string.Empty));
            return Ok(new
            {
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken
            });
        }
        catch (InvalidTokenException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    public record LogoutRequest(string? RefreshToken);

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? request)
    {
        await _mediator.Send(new LogoutCommand(request?.RefreshToken));
        return NoContent();
    }
}

