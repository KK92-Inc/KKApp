// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Quartz;
using Wolverine;
using Microsoft.EntityFrameworkCore;

using KKApp.Backend.API.Jobs.Interfaces;

// ============================================================================

namespace KKApp.Backend.API.Jobs;

/// <summary>
/// A sample scheduled job that runs every minute.
/// </summary>
[DisallowConcurrentExecution]
public class SampleJob(ILogger<SampleJob> logger, IMessageBus bus) : IScheduledJob
{
    public static string? Schedule => "0 0/1 * ? * *";

    public static string Identity => nameof(SampleJob);

    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Sample Job is running at {time}", DateTimeOffset.UtcNow);
        return ValueTask.CompletedTask;
    }
}