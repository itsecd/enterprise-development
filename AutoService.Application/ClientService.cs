using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal sealed class ClientService(IClientRepository clients, IUnitOfWork unitOfWork)
    : CrudService<Client, ClientInput, ClientInput, ClientResponse>(clients, unitOfWork), IClientService
{
    protected override ClientResponse ToResponse(Client client) => EntityMapping.ToResponse(client);

    protected override ValueTask<Client> CreateEntityAsync(ClientInput input, CancellationToken cancellationToken)
    {
        return new(new Client { Id = 0, FullName = input.FullName.Trim(), Phone = input.Phone?.Trim() });
    }

    protected override ValueTask UpdateEntityAsync(Client client, ClientInput input, CancellationToken cancellationToken)
    {
        client.FullName = input.FullName.Trim();
        client.Phone = input.Phone?.Trim();

        return ValueTask.CompletedTask;
    }
}
