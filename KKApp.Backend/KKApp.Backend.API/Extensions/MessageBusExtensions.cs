// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Wolverine;
using Wolverine.Postgresql;
using Wolverine.EntityFrameworkCore;
using JasperFx.CodeGeneration.Model;
using Microsoft.EntityFrameworkCore;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class MessageBusExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddMessageBus()
        {
            var cs = builder.Configuration.GetConnectionString("db")
                ?? throw new InvalidOperationException("No Database running.");

            builder.Host.UseWolverine(opts =>
            {
                opts.ServiceLocationPolicy = ServiceLocationPolicy.AlwaysAllowed;
                if (!builder.Environment.IsEnvironment("Testing"))
                {
                    opts.UseEntityFrameworkCoreTransactions();
                    opts.PersistMessagesWithPostgresql(cs).EnableMessageTransport(o => o.AutoProvision());

                    // Use postgres as our durable queue
                    opts.PublishAllMessages().ToPostgresqlQueue("outbound");
                    opts.ListenToPostgresqlQueue("outbound").MaximumMessagesToReceive(50);

                    // Make kickoff a durable queue and process them in parallel.
                    opts.LocalQueue("promote-applicant").MaximumParallelMessages(8).UseDurableInbox();
                    // opts.Publish(p => p.Message<PromoteApplicant>().ToLocalQueue("promote-applicant"));

                    // Same for trials, one message per participant so one bad account doesn't hold up the rest.
                    opts.LocalQueue("trial-participants").MaximumParallelMessages(8).UseDurableInbox();
                    // opts.Publish(p => p.Message<ActivateTrialParticipant>().ToLocalQueue("trial-participants"));
                    // opts.Publish(p => p.Message<DeactivateTrialParticipant>().ToLocalQueue("trial-participants"));

                    // opts.OnException<ApiException>()
                    //     .RetryWithCooldown(1.Seconds(), 5.Seconds(), 15.Seconds())
                    //     .Then.MoveToErrorQueue();
                }
            });
            return builder;
        }
    }
}