using Bogus;
using System.Runtime.CompilerServices;

namespace DryCleaner.Generator.Nats.Domain;

/// <summary>
/// Расширения Bogus для позиционных записей
/// </summary>
internal static class OrderGeneratorExtensions
{
    /// <summary>
    /// Создаёт экземпляр записи
    /// </summary>
    public static Faker<T> WithRecord<T>(this Faker<T> faker) where T : class =>
        faker.CustomInstantiator(_ => (T)RuntimeHelpers.GetUninitializedObject(typeof(T)));
}