using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using DryCleaner.Client.Models;
using DryCleaner.Contracts.Dtos.Auth;

namespace DryCleaner.Client.Services;

/// <summary>
/// Сервис аутентификации и регистрации пользователей
/// </summary>
/// <param name="http">HTTP-клиент для взаимодействия с API</param>
public class AuthService(HttpClient http)
    : AuthenticationStateProvider
{
    private ClaimsPrincipal _user = new(new ClaimsIdentity());

    /// <inheritdoc />
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_user));
    }

    /// <summary>
    /// Регистрация нового пользователя
    /// </summary>
    public async Task RegisterAsync(RegisterRequest request)
    {
        using var response = await http.PostAsJsonAsync(
            "api/auth/register", request);

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Вход в систему и получение JWT-токена
    /// </summary>
    public async Task LoginAsync(LoginRequest request)
    {
        using var response = await http.PostAsJsonAsync(
            "api/auth/login", request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        if (string.IsNullOrWhiteSpace(result?.Token))
        {
            throw new InvalidOperationException(
                "Сервер не вернул JWT-токен");
        }

        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.Token);

        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.Name, request.Username)
            },
            "jwt");

        _user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(
            GetAuthenticationStateAsync());
    }

    /// <summary>
    /// Выход из системы
    /// </summary>
    public void Logout()
    {
        http.DefaultRequestHeaders.Authorization = null;

        _user = new ClaimsPrincipal(new ClaimsIdentity());

        NotifyAuthenticationStateChanged(
            GetAuthenticationStateAsync());
    }
}