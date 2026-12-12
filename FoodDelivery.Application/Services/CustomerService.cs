using FoodDelivery.Application.Contracts.Customers;
using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using MapsterMapper;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления клиентами.
/// </summary>
/// <param name="customerRepository">Репозиторий клиентов.</param>
/// <param name="mapper">Маппер сущностей и DTO.</param>
public sealed class CustomerService(ICustomerRepository customerRepository, IMapper mapper) : ICustomerService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CustomerDto>> GetAll(CancellationToken ct = default)
    {
        var customers = await customerRepository.GetAllAsync(ct);
        return customers.Select(mapper.Map<CustomerDto>).ToList();
    }

    /// <inheritdoc/>
    public async Task<CustomerDto> Get(int id, CancellationToken ct = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Customer with Id {id} not found");

        return mapper.Map<CustomerDto>(customer);
    }

    /// <inheritdoc/>
    public async Task<CustomerDto> Create(CustomerCreateUpdateDto dto, CancellationToken ct = default)
    {
        var customer = mapper.Map<Customer>(dto);
        await customerRepository.AddAsync(customer, ct);
        return mapper.Map<CustomerDto>(customer);
    }

    /// <inheritdoc/>
    public async Task<CustomerDto> Update(int id, CustomerCreateUpdateDto dto, CancellationToken ct = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Customer with Id {id} not found");

        mapper.Map(dto, customer);
        await customerRepository.SaveChangesAsync(ct);
        return mapper.Map<CustomerDto>(customer);
    }

    /// <inheritdoc/>
    public async Task Delete(int id, CancellationToken ct = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Customer with Id {id} not found");

        if (await customerRepository.HasOrdersAsync(id, ct))
        {
            throw new InvalidOperationException($"Customer with Id {id} is referenced by existing orders and cannot be deleted.");
        }

        await customerRepository.RemoveAsync(customer, ct);
    }
}
