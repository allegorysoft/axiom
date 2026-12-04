using Aspire.Hosting;

const string name = "localizations";

var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", secret: true);
var postgres = builder.AddPostgres("postgres", port: 5432)
    .WithDataVolume($"{name}.postgres")
    .WithPassword(postgresPassword)
    .WithPgAdmin(e => e.WithHostPort(5050));
var database = postgres.AddDatabase(name);

var redisPassword = builder.AddParameter("redis-password", secret: true);
var redis = builder.AddRedis("redis", 6379)
    .WithDataVolume($"{name}.redis")
    .WithPassword(redisPassword)
    .WithRedisInsight(insight =>
    {
        insight.WithDataVolume($"{name}.redis-insight");
        insight.WithHostPort(5540);
    });

var consoleApp = builder.AddDotnetProject(
        "ConsoleApp",
        "../Allegory.Axiom.Localization.ConsoleApp/Allegory.Axiom.Localization.ConsoleApp.csproj")
    .WithReference(database, "Default").WaitFor(database)
    .WithEnvironment("Axiom__Redis__Default__Configuration", redis).WaitFor(redis);

var webApp1 = builder.AddDotnetProject(
        "WebApp1",
        "../Allegory.Axiom.Localization.WebApp1/Allegory.Axiom.Localization.WebApp1.csproj")
    .WithReference(database, "Default").WaitFor(database)
    .WithEnvironment("Axiom__Redis__Default__Configuration", redis).WaitFor(redis);

var webApp2 = builder.AddDotnetProject(
        "WebApp2",
        "../Allegory.Axiom.Localization.WebApp2/Allegory.Axiom.Localization.WebApp2.csproj")
    .WithReference(database, "Default").WaitFor(database)
    .WithEnvironment("Axiom__Redis__Default__Configuration", redis).WaitFor(redis);

builder.Build().Run();