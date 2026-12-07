// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Npgsql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using KKApp.Identity.Abstractions;

// ============================================================================

namespace KKApp.Identity.Database.Extensions;

public static class IdentityDatabaseExtensions
{
    extension(DbContextOptionsBuilder options)
    {
        /// <summary>
        /// Points a context at the identity schema: own migrations history table, OpenIddict entities included.
        /// </summary>
        public DbContextOptionsBuilder UseIdentityDatabase(NpgsqlDataSource source)
        {
            options.UseNpgsql(source, np => np.MigrationsHistoryTable("__ef_migrations_history", IdentityDefaults.Schema));
            options.UseOpenIddict();
            return options;
        }
    }

    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="IdentityDatabaseContext"/> and the OpenIddict core managers
        /// (<c>IOpenIddictApplicationManager</c>, authorizations, tokens, scopes) on top of it.
        /// Requires an <see cref="NpgsqlDataSource"/> in DI. Safe to call from any app that shares the database.
        /// </summary>
        public IServiceCollection AddIdentityDatabase()
        {
            services.AddDbContext<IdentityDatabaseContext>((sp, options) =>
                options.UseIdentityDatabase(sp.GetRequiredService<NpgsqlDataSource>()));

            services.AddOpenIddict().AddCore(core =>
            {
                core.UseEntityFrameworkCore().UseDbContext<IdentityDatabaseContext>();

                // Several processes (IdP + backend) read and write the same rows. OpenIddict's
                // in-memory entity cache is per-process and would hand out stale applications.
                core.DisableEntityCaching();
            });

            return services;
        }
    }

}
