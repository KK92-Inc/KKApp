// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Database.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;

namespace KKApp.Identity.Database;

/// <summary>
/// Lets <c>dotnet ef</c> work without a startup project:
/// <c>dotnet ef migrations add Initial -p KKApp.Identity/KKApp.Identity.Database</c>
/// Override the connection with the <c>ConnectionStrings__db</c> environment variable.
/// </summary>
public sealed class IdentityDatabaseContextFactory : IDesignTimeDbContextFactory<IdentityDatabaseContext>
{
    public IdentityDatabaseContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__db")
            ?? "Host=localhost;Port=5432;Database=db;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<IdentityDatabaseContext>();
        options.UseIdentityDatabase(NpgsqlDataSource.Create(connection));
        return new IdentityDatabaseContext(options.Options);
    }
}
