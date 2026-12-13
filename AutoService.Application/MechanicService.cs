using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal sealed class MechanicService(IMechanicRepository mechanics, IUnitOfWork unitOfWork)
    : CrudService<Mechanic, MechanicInput, MechanicInput, MechanicResponse>(mechanics, unitOfWork), IMechanicService
{
    protected override MechanicResponse ToResponse(Mechanic mechanic) => EntityMapping.ToResponse(mechanic);

    protected override ValueTask<Mechanic> CreateEntityAsync(MechanicInput input, CancellationToken cancellationToken)
    {
        return new(new Mechanic
        {
            Id = 0,
            PassportNumber = input.PassportNumber.Trim(),
            FullName = input.FullName.Trim(),
            Specialization = (Specialization)input.Specialization,
            Experience = input.Experience
        });
    }

    protected override ValueTask UpdateEntityAsync(Mechanic mechanic, MechanicInput input, CancellationToken cancellationToken)
    {
        mechanic.PassportNumber = input.PassportNumber.Trim();
        mechanic.FullName = input.FullName.Trim();
        mechanic.Specialization = (Specialization)input.Specialization;
        mechanic.Experience = input.Experience;

        return ValueTask.CompletedTask;
    }
}
