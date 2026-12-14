using FitnesClub.Domain.Entities;
using FitnesClub.Domain.Interfaces;
using FitnesClub.Data.Data;

namespace FitnesClub.Data.Repositories;

/// <summary>
/// Репозиторий для хранения и управления данными клиентов фитнес-клуба в оперативной памяти.
/// </summary>
public class InMemoryMemberRepo : IRepository<Member, Guid>
{
    private readonly List<Member> _members = [.. DataSeeder.Members];

    /// <inheritdoc />
    public Task CreateAsync(Member member)
    {
        if (member.Id == Guid.Empty)
        {
            member.Id = Guid.NewGuid();
        }

        _members.Add(member);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<Member?> ReadAsync(Guid id)
    {
        var member = _members.FirstOrDefault(m => m.Id == id);
        return Task.FromResult(member);
    }

    /// <inheritdoc />
    public Task<List<Member>> ReadAllAsync()
    {
        List<Member> members = [.. _members];
        return Task.FromResult(members);
    }

    /// <inheritdoc />
    public Task UpdateAsync(Member updatedMember)
    {
        var index = _members.FindIndex(m => m.Id == updatedMember.Id);
        if (index != -1)
        {
            _members[index] = updatedMember;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(Guid id)
    {
        _members.RemoveAll(m => m.Id == id);

        return Task.CompletedTask;
    }
}
