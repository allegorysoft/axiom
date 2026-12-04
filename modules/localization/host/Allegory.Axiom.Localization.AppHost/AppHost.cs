using Aspire.Hosting;

const string name = "localizations";

var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", secret: true);
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume($"{name}.postgres")
    .WithPassword(postgresPassword)
    .WithPgAdmin();

var database = postgres.AddDatabase(name);

var redis = builder.AddRedis("redis")
    .WithDataVolume($"{name}.redis")
    .WithRedisInsight(insight =>
        insight.WithDataVolume($"{name}.redis-insight"));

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