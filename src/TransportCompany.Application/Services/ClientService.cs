using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Exceptions;
using TransportCompany.Application.Mapping;
using TransportCompany.Domain.Models;
using TransportCompany.Domain.Repositories;
using TransportCompany.Domain.Shared.Enums;

namespace TransportCompany.Application.Services;

/// <summary>
/// Сервис для выполнения CRUD-операций с клиентами
/// </summary>
public class ClientService(
    IRepository<Client> clientRepository,
    IRepository<Trip> tripRepository)
    : ICrudService<ClientRequest, ClientResponse>
{
    /// <inheritdoc />
    public IReadOnlyList<ClientResponse> GetAll() =>
        clientRepository.GetAll().Select(client => client.ToResponse()).ToList();

    /// <inheritdoc />
    public ClientResponse? GetById(int id) =>
        clientRepository.GetById(id)?.ToResponse();

    /// <inheritdoc />
    public ClientResponse Add(ClientRequest request)
    {
        ValidateRequest(request);
        return clientRepository.Add(request.ToEntity()).ToResponse();
    }

    /// <inheritdoc />
    public bool Update(int id, ClientRequest request)
    {
        var existing = clientRepository.GetById(id);
        if (existing is null)
            return false;

        ValidateRequest(request);
        existing.UpdateFrom(request);
        return clientRepository.Update(id, existing);
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        if (clientRepository.GetById(id) is null)
            return false;

        if (tripRepository.GetAll().Any(trip => trip.Client.Id == id))
            throw new ConflictException($"Невозможно удалить клиента с идентификатором {id}, так как с ним связаны рейсы.");

        return clientRepository.Delete(id);
    }

    private static void ValidateRequest(ClientRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessValidationException("Наименование или ФИО клиента не может быть пустым.");

        if (string.IsNullOrWhiteSpace(request.Phone))
            throw new BusinessValidationException("Контактный телефон не может быть пустым.");

        if (request.Type == ClientType.LegalPerson && string.IsNullOrWhiteSpace(request.LegalForm))
            throw new BusinessValidationException("Для юридического лица необходимо указать организационно-правовую форму.");

        if (request.Type != ClientType.LegalPerson && !string.IsNullOrWhiteSpace(request.LegalForm))
            throw new BusinessValidationException("Организационно-правовая форма указывается только для юридических лиц.");
    }
}