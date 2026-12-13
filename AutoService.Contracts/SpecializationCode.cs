namespace AutoService.Contracts;

/// <summary>Код специализации в публичных контрактах автосервиса.</summary>
public enum SpecializationCode
{
    /// <summary>Двигатель.</summary>
    Engine = 0,

    /// <summary>Трансмиссия.</summary>
    Transmission = 1,

    /// <summary>Электрика.</summary>
    Electrical = 2,

    /// <summary>Кузов.</summary>
    Bodywork = 3,

    /// <summary>Общее обслуживание.</summary>
    General = 4
}
