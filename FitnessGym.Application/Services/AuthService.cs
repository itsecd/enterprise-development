using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitnessGym.Application.Authentication;
using FitnessGym.Application.Exceptions;
using FitnessGym.Contracts.Auth;
using FitnessGym.Contracts.Interfaces;
using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FitnessGym.Application.Services;

/// <summary>
/// Сервис аутентификации пользователей
/// </summary>
public class AuthService(
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher,
    IOptions<JwtSettings> jwtSettings) : IAuthService
{
    /// <summary>
    /// Проверить учётные данные и получить JWT-токен
    /// </summary>
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username);

        if (user is null || !IsPasswordValid(user, request.Password))
        {
            throw new UnauthorizedException("Неверный логин или пароль");
        }

        return new LoginResponse(CreateToken(user));
    }

    private bool IsPasswordValid(User user, string password) =>
        passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
            != PasswordVerificationResult.Failed;

    private string CreateToken(User user)
    {
        var settings = jwtSettings.Value;
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, user.Username)]),
            Expires = DateTime.UtcNow.AddHours(1),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(tokenDescriptor));
    }
}
