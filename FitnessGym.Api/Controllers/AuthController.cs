using FitnessGym.Contracts.Auth;
using FitnessGym.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessGym.Api.Controllers;

/// <summary>
/// Аутентификация пользователей
/// </summary>
[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService service) : ControllerBase
{
    /// <summary>
    /// Авторизация и получение JWT токена
    /// </summary>
    /// <param name="request">Логин и пароль</param>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await service.LoginAsync(request);
        return Ok(response);
    }
}
