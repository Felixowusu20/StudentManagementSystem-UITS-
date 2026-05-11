using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPortalApi.Models;
using StudentPortalApi.Models.Dtos;
using StudentPortalApi.Services.Interface;

namespace StudentPortalApi.Controllers;

[ApiVersion("1.0")]
[ApiVersion("1.1")]
[ApiController]
[Route("api/v{version:apiVersion}/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user and returns an access token.
    /// </summary>
    /// <response code="200">User registered successfully.</response>
    /// <response code="400">Validation failed or user could not be created.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponseData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<RegisterResponseData>>> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await _authService.RegisterAsync(request, ct);
        if (!result.Success)
            return BadRequest(new ApiResponse<object> { Success = false, Message = result.Message, Errors = result.Errors });

        return Ok(new ApiResponse<RegisterResponseData>
        {
            Success = true,
            Message = result.Message,
            Data = result.Data,
        });
    }

    /// <summary>
    /// Logs in an existing user and returns an access token.
    /// </summary>
    /// <response code="200">Login successful.</response>
    /// <response code="401">Invalid credentials.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<LoginResponseData>>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);
        if (!result.Success)
            return Unauthorized(new ApiResponse<object> { Success = false, Message = result.Message });

        return Ok(new ApiResponse<LoginResponseData>
        {
            Success = true,
            Message = result.Message,
            Data = result.Data,
        });
    }
}
