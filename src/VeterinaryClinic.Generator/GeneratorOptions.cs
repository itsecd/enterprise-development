namespace VeterinaryClinic.Generator;

internal sealed class GeneratorOptions
{
    public string ConnectionString { get; set; } = string.Empty;

    public int[] PetIds { get; set; } = [];

    public int[] VeterinarianIds { get; set; } = [];

    public int? PetId { get; set; }

    public int? VeterinarianId { get; set; }

    public int IntervalSeconds { get; set; } = 5;

    public int Count { get; set; } = 20;
}
