using Microsoft.EntityFrameworkCore;
using Museum.Application.Data;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Application.Repositories;

/// <summary>
/// Работает с выставками в хранилище музея.
/// </summary>
public class ExhibitionsRepository(MuseumDbContext context)
{
    /// <summary>Возвращает все выставки.</summary>
    public IReadOnlyList<ExhibitionResponse> GetAll()
    {
        return context.Exhibitions.AsNoTracking().OrderBy(x => x.Id)
            .ToArray().Select(ToResponse).ToArray();
    }

    /// <summary>Возвращает выставку по идентификатору.</summary>
    public ExhibitionResponse? GetById(int id)
    {
        var exhibition = context.Exhibitions.AsNoTracking().FirstOrDefault(x => x.Id == id);
        return exhibition is null ? null : ToResponse(exhibition);
    }

    /// <summary>Создаёт выставку.</summary>
    public ExhibitionResponse Create(ExhibitionRequest request)
    {
        var exhibition = new Exhibition
        {
            Name = request.Name,
            Theme = request.Theme,
            HallNumber = request.HallNumber,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };
        context.Exhibitions.Add(exhibition);
        context.SaveChanges();
        return ToResponse(exhibition);
    }

    /// <summary>Изменяет выставку, если она существует.</summary>
    public bool Update(int id, ExhibitionRequest request)
    {
        var exhibition = context.Exhibitions.FirstOrDefault(x => x.Id == id);
        if (exhibition is null) return false;
        exhibition.Name = request.Name;
        exhibition.Theme = request.Theme;
        exhibition.HallNumber = request.HallNumber;
        exhibition.StartDate = request.StartDate;
        exhibition.EndDate = request.EndDate;
        context.SaveChanges();
        return true;
    }

    /// <summary>Удаляет выставку вместе с её связями с экскурсиями.</summary>
    public bool Delete(int id)
    {
        var exhibition = context.Exhibitions.FirstOrDefault(x => x.Id == id);
        if (exhibition is null) return false;
        context.Exhibitions.Remove(exhibition);
        context.SaveChanges();
        return true;
    }

    /// <summary>Преобразует доменную сущность в ответ API.</summary>
    private static ExhibitionResponse ToResponse(Exhibition exhibition) => new(
        exhibition.Id, exhibition.Name, exhibition.Theme,
        exhibition.HallNumber, exhibition.StartDate, exhibition.EndDate);
}
