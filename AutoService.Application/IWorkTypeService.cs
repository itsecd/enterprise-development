using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Операции с видами работ.</summary>
public interface IWorkTypeService : ICrudService<WorkTypeInput, WorkTypeInput, WorkTypeResponse>
{
}
