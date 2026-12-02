using System.ComponentModel.DataAnnotations;
using System.Globalization;
using FitnessClub.Contracts.Grpc;
using FitnessClub.Contracts.Dtos;
using FitnessClub.Contracts.Services;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Api.Grpc;

/// <summary>Принимает поток клиентов от генератора.</summary>
public sealed class ClientGeneratorGrpcService(
    IClientService clientService,
    ILogger<ClientGeneratorGrpcService> logger) : ClientGenerator.ClientGeneratorBase
{
    /// <inheritdoc />
    public override async Task StreamClients(
        IAsyncStreamReader<ClientMessage> requestStream,
        IServerStreamWriter<GeneratorResult> responseStream,
        ServerCallContext context)
    {
        await foreach (var message in requestStream.ReadAllAsync(context.CancellationToken))
        {
            if (!Enum.TryParse<GenderDto>(message.Gender, true, out var gender)
                || !Enum.IsDefined(gender)
                || !DateTime.TryParse(message.BirthDate, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var birthDate)
                || !DateTime.TryParse(message.SubscriptionStartDate, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var subscriptionStartDate)
                || !DateTime.TryParse(message.SubscriptionEndDate, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var subscriptionEndDate))
            {
                await responseStream.WriteAsync(new GeneratorResult
                {
                    Accepted = false,
                    Message = "Данные клиента содержат некорректный пол или дату."
                });
                continue;
            }

            var dto = new CreateClientDto
            {
                PassportNumber = message.PassportNumber,
                FullName = message.FullName,
                Gender = gender,
                BirthDate = birthDate,
                Phone = message.Phone,
                SubscriptionStartDate = subscriptionStartDate,
                SubscriptionEndDate = subscriptionEndDate
            };

            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true))
            {
                await responseStream.WriteAsync(new GeneratorResult
                {
                    Accepted = false,
                    Message = string.Join(" ", validationResults.Select(result => result.ErrorMessage))
                });
                continue;
            }

            try
            {
                var client = await clientService.CreateAsync(dto);
                await responseStream.WriteAsync(new GeneratorResult
                {
                    Accepted = true,
                    Message = $"Клиент с идентификатором {client.Id} сохранён."
                });
            }
            catch (ArgumentException exception)
            {
                await responseStream.WriteAsync(new GeneratorResult { Accepted = false, Message = exception.Message });
            }
            catch (DbUpdateException exception)
            {
                logger.LogWarning(exception, "Не удалось сохранить клиента через gRPC.");
                await responseStream.WriteAsync(new GeneratorResult
                {
                    Accepted = false,
                    Message = "Клиент не сохранён из-за конфликта данных."
                });
            }
        }
    }
}
