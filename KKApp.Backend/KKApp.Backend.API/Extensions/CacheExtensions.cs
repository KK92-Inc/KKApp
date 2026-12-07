// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class CacheExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddCache()
        {
            // Aspire handles connection strings, health checks, telemetry, and retries automatically.
            builder.AddRedisClient("valkey", configureOptions: options =>
            {
                options.ClientName = "KKBackend";
            });

            builder.Services.AddOutputCache(options =>
            {
                // Micro-caching: prevents traffic bursts from hitting the database,
                // as a 1-second staleness window is acceptable for most requests.
                options.AddBasePolicy(b => b.Expire(TimeSpan.FromSeconds(1)));

                options.AddPolicy("NoCache", b => b.NoCache());
                options.AddPolicy("1s", b => b.Expire(TimeSpan.FromSeconds(1)));
                options.AddPolicy("1m", b => b.Expire(TimeSpan.FromMinutes(1)));
                options.AddPolicy("5m", b => b.Expire(TimeSpan.FromMinutes(5)));
                options.AddPolicy("30m", b => b.Expire(TimeSpan.FromMinutes(30)));
                options.AddPolicy("1h", b => b.Expire(TimeSpan.FromHours(1)));
            });

            return builder;
        }
    }
}