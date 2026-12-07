// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Npgsql;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

using KKApp.Backend.Database;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class DatabaseExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddDatabase()
        {
            // For testing we don't connect to postgres.
            if (builder.Environment.IsEnvironment("Testing"))
                return builder;

            var source = new NpgsqlDataSourceBuilder(builder.Configuration.GetConnectionString("db"));
            source.EnableDynamicJson();
            source.ConfigureJsonOptions(new JsonSerializerOptions
            {
                // jsonb doesn't preserve key order, so "kind" may not come first
                AllowOutOfOrderMetadataProperties = true,
            });

            builder.Services.AddDbContextPool<DatabaseContext>(options =>
            {
                options.UseNpgsql(source.Build());
                options.UseLazyLoadingProxies();
                // options.AddInterceptors(new SshKeyInterceptor());
                // options.AddInterceptors(new SavingChangesInterceptor(TimeProvider.System));

                if (builder.Environment.IsDevelopment())
                    options.EnableSensitiveDataLogging();
            });

            builder.EnrichNpgsqlDbContext<DatabaseContext>();
            return builder;
        }
    }
}