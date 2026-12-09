namespace AutoService.Domain;

/// <summary>Направление работ автосервиса.</summary>
public enum Specialization
{
    /// <summary>Двигатель.</summary>
    Engine,

    /// <summary>Трансмиссия.</summary>
    Transmission,

    /// <summary>Электрооборудование.</summary>
    Electrical,

    /// <summary>Кузовные работы.</summary>
    Bodywork,

    /// <summary>Общее техническое обслуживание.</summary>
    General
}
