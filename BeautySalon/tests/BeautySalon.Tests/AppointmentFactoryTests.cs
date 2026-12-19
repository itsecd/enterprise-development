using BeautySalon.Generator;

namespace BeautySalon.Tests;

/// <summary>
/// Проверки генератора контрактов записей на приём.
/// </summary>
public class AppointmentFactoryTests
{
    /// <summary>
    /// Генератор использует только разрешённые идентификаторы и не создаёт накладок в расписании мастера.
    /// </summary>
    [Fact]
    public void Generate_UsesConfiguredIdsAndAvoidsMasterScheduleConflicts()
    {
        var factory = new AppointmentFactory(new GeneratorOptions
        {
            ClientIds = [1, 2],
            MasterIds = [3, 4],
            ServiceIds = [5, 6],
            Seed = 42
        });

        var appointments = factory.Generate(100);

        Assert.Equal(100, appointments.Count);
        Assert.All(appointments, appointment =>
        {
            Assert.Contains(appointment.ClientId, new[] { 1, 2 });
            Assert.Contains(appointment.MasterId, new[] { 3, 4 });
            Assert.Contains(appointment.ServiceId, new[] { 5, 6 });
            Assert.Equal(DateTimeKind.Unspecified, appointment.DateTime.Kind);
            Assert.True(appointment.DateTime > DateTime.Today);
            Assert.True(appointment.DateTime.Minute is 0 or 30);
        });
        Assert.Equal(100, appointments.Select(a => (a.MasterId, a.DateTime)).Distinct().Count());
    }

    /// <summary>
    /// Одинаковое зерно даёт воспроизводимую последовательность контрактов.
    /// </summary>
    [Fact]
    public void Generate_WithSameSeed_IsDeterministic()
    {
        var options = new GeneratorOptions { Seed = 123 };

        var first = new AppointmentFactory(options).Generate(10);
        var second = new AppointmentFactory(options).Generate(10);

        Assert.Equal(first, second);
    }
}
