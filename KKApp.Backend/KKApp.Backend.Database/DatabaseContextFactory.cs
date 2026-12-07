// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KKApp.Backend.Database;

/// <summary>
/// Lets <c>dotnet ef</c> work without a startup project:
/// <c>dotnet ef migrations add Initial -p KKApp.Backend/KKApp.Backend.Database</c>
/// </summary>
public sealed class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__db")
            ?? "Host=localhost;Port=5432;Database=db;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<DatabaseContext>().UseNpgsql(connection);
        return new DatabaseContext(options.Options);
    }
}
