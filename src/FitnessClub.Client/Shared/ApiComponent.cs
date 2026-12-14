using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace FitnessClub.Client.Shared;

/// <summary>Базовый класс страниц: показывает состояние загрузки и ошибки API.</summary>
public abstract class ApiComponent : ComponentBase
{
    [Inject] private protected ClubApi Api { get; set; } = null!;
    protected bool Busy { get; private set; }
    protected string? Error { get; set; }

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy)
        {
            return;
        }

        Busy = true;
        Error = null;
        try
        {
            await action();
        }
        catch (HttpRequestException exception)
        {
            Error = exception.StatusCode.HasValue ? exception.Message : "Нет соединения с сервером. Повторите запрос.";
        }
        catch (JsonException)
        {
            Error = "Не удалось прочитать ответ сервера.";
        }
        catch (TaskCanceledException)
        {
            Error = "Сервер не ответил вовремя. Повторите запрос.";
        }
        finally
        {
            Busy = false;
        }
    }
}
