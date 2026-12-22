using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace BeautySalon.Client.Components;

public abstract class ApiComponent : ComponentBase
{
    [Inject] protected SalonApi Api { get; set; } = null!;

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
            Error = exception.StatusCode.HasValue ? exception.Message : "Не удалось подключиться к серверу";
        }
        catch (TaskCanceledException)
        {
            Error = "Сервер не ответил вовремя";
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException)
        {
            Error = "Не удалось прочитать ответ сервера";
        }
        finally
        {
            Busy = false;
        }
    }
}
