using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal sealed class WorkTypeService(IWorkTypeRepository workTypes, IUnitOfWork unitOfWork)
    : CrudService<WorkType, WorkTypeInput, WorkTypeInput, WorkTypeResponse>(workTypes, unitOfWork), IWorkTypeService
{
    protected override WorkTypeResponse ToResponse(WorkType workType) => EntityMapping.ToResponse(workType);

    protected override ValueTask<WorkType> CreateEntityAsync(WorkTypeInput input, CancellationToken cancellationToken)
    {
        return new(new WorkType
        {
            Id = 0,
            Name = input.Name.Trim(),
            Category = (Specialization)input.Category,
            Cost = input.Cost,
            Duration = TimeSpan.FromMinutes(input.DurationMinutes)
        });
    }

    protected override ValueTask UpdateEntityAsync(WorkType workType, WorkTypeInput input, CancellationToken cancellationToken)
    {
        workType.Name = input.Name.Trim();
        workType.Category = (Specialization)input.Category;
        workType.Cost = input.Cost;
        workType.Duration = TimeSpan.FromMinutes(input.DurationMinutes);

        return ValueTask.CompletedTask;
    }
}
