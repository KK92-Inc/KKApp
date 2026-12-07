// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Threading.RateLimiting;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class RateLimitingExtensions
{
    private record Identity(bool App, string Key, bool Staff);
    public const int HumanPermitLimit = 100;
    public static readonly TimeSpan HumanWindow = TimeSpan.FromMinutes(1);

    public const int AppPerSecond = 2;
    public const int AppPerHour = 1200;
    public const int StaffMultiplier = 4;

    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddApiRateLimiting()
        {
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = 429;
                options.OnRejected = (context, token) =>
                {
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var after))
                    {
                        var seconds = ((int)after.TotalSeconds).ToString();
                        context.HttpContext.Response.Headers.RetryAfter = seconds;
                    }
                    return ValueTask.CompletedTask;
                };

                // Global limiter: applies to every request automatically, no per-endpoint
                options.GlobalLimiter = PartitionedRateLimiter.CreateChained(
                    CreateHumanUserLimiter(),
                    CreateAppBurstLimiter(),
                    CreateAppHourlyLimiter()
                );
            });

            return builder;
        }
    }

    /// <summary>
    /// Distinguishes a human user token from a Keycloak service-account (client-credentials) token.
    /// </summary>
    /// <param name="context">The HTTP Context</param>
    /// <returns>The identity of the caller.</returns>
    private static Identity Identify(HttpContext context)
    {
        var user = context.User;
        var clientId = user.FindFirst("clientId")?.Value;
        if (!string.IsNullOrEmpty(clientId))
            return new(true, clientId, user.IsInRole("staff"));

        var key = user.Identity?.Name
            ?? context.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";
        return new(false, key, false);
    }

    private static PartitionedRateLimiter<HttpContext> CreateHumanUserLimiter()
    {
        return PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            var (app, key, _) = Identify(httpContext);
            if (app) return RateLimitPartition.GetNoLimiter("app-bypass");

            return RateLimitPartition.GetSlidingWindowLimiter(
                partitionKey: $"user:{key}",
                factory: _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = HumanPermitLimit,
                    Window = HumanWindow,
                    SegmentsPerWindow = 4,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 10
                });
        });
    }

    private static PartitionedRateLimiter<HttpContext> CreateAppBurstLimiter()
    {
        return PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            var (app, key, staff) = Identify(httpContext);
            if (!app) return RateLimitPartition.GetNoLimiter("human-bypass");

            var limit = staff ? AppPerSecond * StaffMultiplier : AppPerSecond;

            return RateLimitPartition.GetTokenBucketLimiter(
                partitionKey: $"app-burst:{key}",
                factory: _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = limit,
                    TokensPerPeriod = limit,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                    AutoReplenishment = true,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
        });
    }

    private static PartitionedRateLimiter<HttpContext> CreateAppHourlyLimiter()
    {
        return PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            var (app, key, staff) = Identify(httpContext);
            if (!app) return RateLimitPartition.GetNoLimiter("human-bypass");

            var limit = staff ? AppPerHour * StaffMultiplier : AppPerHour;

            return RateLimitPartition.GetSlidingWindowLimiter(
                partitionKey: $"app-hourly:{key}",
                factory: _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = limit,
                    Window = TimeSpan.FromHours(1),
                    SegmentsPerWindow = 12,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
        });
    }
}