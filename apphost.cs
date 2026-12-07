// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

#:package Aspire.Hosting.Dotnet@17.0.1
#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.PostgreSQL@17.0.1

// ============================================================================

var builder = DistributedApplication.CreateBuilder(args);


var postgres = builder.AddPostgres("database", port: 5432)
    .WithImageTag("17")
    .WithDockerfile("./Configurations/Postgres/", "../../Docker/Files/Dockerfile.pg")
    .WithDataVolume(name: "pg-volume-v2")
    .WithLifetime(ContainerLifetime.Persistent);

var backendDb = postgres.AddDatabase("db");

var migrations = builder.AddDotnetProject("Migrations", @"KKApp.Migrations/KKApp.Migrations.csproj")
    .WithReference(backendDb)
    .WaitFor(postgres);

var identity = builder.AddDotnetProject(
        "Identity",
        @"KKApp.Identity/KKApp.Identity.Server/KKApp.Identity.Server.csproj",
        o => o.LaunchProfileName = "https")
    .WithReference(backendDb)
    .WaitForCompletion(migrations);

var backend = builder.AddDotnetProject("Backend", @"KKApp.Backend/KKApp.Backend.API/KKApp.Backend.API.csproj")
    .WithReference(backendDb)
    .WaitForCompletion(migrations);
    // .WithHttpHealthCheck("/health");

builder.Build().Run();