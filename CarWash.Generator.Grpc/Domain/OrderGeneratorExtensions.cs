using Bogus;
using System.Runtime.CompilerServices;

namespace CarWash.Generator.Grpc.Domain;

/// <summary>
/// Класс расширений для генератора заказов
/// </summary>
internal static class OrderGeneratorExtensions
{
    /// <summary>
    /// Настраивает генератор для создания экземпляров record
    /// </summary>
    /// <typeparam name="T">Тип генерируемого объекта</typeparam>
    /// <param name="faker">Генератор данных</param>
    /// <returns>Настроенный генератор данных</returns>
    public static Faker<T> WithRecord<T>(this Faker<T> faker) where T : class =>
        faker.CustomInstantiator(_ =>
            (T)RuntimeHelpers.GetUninitializedObject(typeof(T)));
}