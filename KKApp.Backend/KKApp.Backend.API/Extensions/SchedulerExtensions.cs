// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Quartz;

using KKApp.Backend.API.Jobs.Interfaces;
using KKApp.Backend.API.Jobs;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class SchedulerExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddScheduler()
        {
            builder.Services.AddQuartz(quartz =>
            {
                quartz.UseDefaultThreadPool(x => x.MaxConcurrency = 5);
                quartz.Register<SampleJob>();
            });

            builder.Services.AddQuartzHostedService(o => o.WaitForJobsToComplete = true);
            return builder;
        }
    }

    extension(IQuartzBuilder quartz)
    {
        public void Register<TJob>() where TJob : IScheduledJob
        {
            JobKey jobKey = new(TJob.Identity);
            quartz.AddJob<TJob>(o => o.WithIdentity(jobKey));
            quartz.AddTrigger(o =>
            {
                o.ForJob(jobKey).WithIdentity($"{TJob.Identity}-trigger");
                if (TJob.Schedule is not null)
                    o.WithCronSchedule(TJob.Schedule);
            });
        }
    }
}