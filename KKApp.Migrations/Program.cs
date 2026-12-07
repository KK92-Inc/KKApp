
using KKApp.Backend.Database;
using KKApp.Identity.Database;
using KKApp.Identity.Database.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

var builder = Host.CreateApplicationBuilder(args);
builder.AddNpgsqlDataSource("db");

builder.Services.AddDbContext<DatabaseContext>((sp, options) =>
    options.UseNpgsql(sp.GetRequiredService<NpgsqlDataSource>()));
builder.Services.AddDbContext<IdentityDatabaseContext>((sp, options) =>
    options.UseIdentityDatabase(sp.GetRequiredService<NpgsqlDataSource>()));

using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();
await scope.ServiceProvider.GetRequiredService<DatabaseContext>().Database.MigrateAsync();
await scope.ServiceProvider.GetRequiredService<IdentityDatabaseContext>().Database.MigrateAsync();
