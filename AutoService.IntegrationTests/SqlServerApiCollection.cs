namespace AutoService.IntegrationTests;

/// <summary>Последовательные HTTP и RabbitMQ тесты на одной изолированной среде Aspire.</summary>
[CollectionDefinition(nameof(SqlServerApiCollection))]
public sealed class SqlServerApiCollection : ICollectionFixture<SqlServerApiFixture>;
