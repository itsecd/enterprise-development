using Bogus;
using FitnessClub.Contracts.Grpc;
using Grpc.Core;
using Grpc.Net.Client;

var address = args.FirstOrDefault()
    ?? Environment.GetEnvironmentVariable("ApiAddress")
    ?? throw new InvalidOperationException("API address is not configured.");

using var channel = GrpcChannel.ForAddress(address);
using var call = new ClientGenerator.ClientGeneratorClient(channel).StreamClients();

var faker = new Faker("ru");

for (var i = 0; i < 10; i++)
{
    await call.RequestStream.WriteAsync(new ClientMessage
    {
        PassportNumber = $"{faker.Random.Int(1000, 9999)} {faker.Random.Int(100000, 999999)}",
        FullName = faker.Name.FullName(),
        Gender = i % 2 == 0 ? "Male" : "Female",
        BirthDate = faker.Date.Past(40, DateTime.UtcNow.AddYears(-18)).ToString("O"),
        Phone = faker.Phone.PhoneNumber("+7##########"),
        SubscriptionStartDate = DateTime.UtcNow.Date.ToString("O"),
        SubscriptionEndDate = DateTime.UtcNow.Date.AddMonths(1).ToString("O")
    });
}

await call.RequestStream.CompleteAsync();

while (await call.ResponseStream.MoveNext(CancellationToken.None))
{
    var result = call.ResponseStream.Current;

    Console.WriteLine(result.Accepted
        ? result.Message
        : $"Ошибка: {result.Message}");
}
