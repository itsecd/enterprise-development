var builder = DistributedApplication.CreateBuilder(args);

const string dataBaseName = "DryCleaner";

var password = builder.AddParameter("PostgresPassword", true);

var dryCleanerDb = builder.AddPostgres("postgres", password: password)
    .AddDatabase(dataBaseName);

var rabbitMqPassword = builder.AddParameter("RabbitMqPassword", true);

var rabbitMq = builder.AddRabbitMQ("drycleaner-rabbitmq", password: rabbitMqPassword)
    .WithManagementPlugin();

var queueName = builder.AddParameter("RabbitMqQueueName");
var batchSize = builder.AddParameter("GeneratorBatchSize");
var payloadLimit = builder.AddParameter("GeneratorPayloadLimit");
var waitTime = builder.AddParameter("GeneratorWaitTime");

var api = builder.AddProject<Projects.DryCleaner_Api>("DryCleanerApi")
    .WithReference(dryCleanerDb, "Postgres")
    .WithReference(rabbitMq)
    .WithEnvironment("RabbitMq__QueueName", queueName)
    .WithHttpHealthCheck("/health")
    .WaitFor(dryCleanerDb)
    .WaitFor(rabbitMq);

builder.AddProject<Projects.DryCleaner_Generator_RabbitMq_Host>("DryCleanerGenerator")
    .WithReference(rabbitMq)
    .WithEnvironment("RabbitMq__QueueName", queueName)
    .WithEnvironment("Generator__BatchSize", batchSize)
    .WithEnvironment("Generator__PayloadLimit", payloadLimit)
    .WithEnvironment("Generator__WaitTime", waitTime)
    .WaitFor(rabbitMq)
    .WaitFor(api);

builder.Build().Run();
