// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Wolverine;
using Wolverine.Attributes;

using KKApp.Backend.API.Notifications.Channels;
using KKApp.Backend.API.Notifications.Messages;
using KKApp.Backend.Database;
using System.Text.Json;

// ============================================================================

namespace KKApp.Backend.API.Notifications.Handler;

[WolverineHandler]
public class NotificationHandler()
{
    public async Task Handle(WelcomeMessage p, DatabaseContext d, CancellationToken t) => await Internal(p, d, t);
    // public async Task Handle(ProjectInviteNotification p, CancellationToken t) => await Internal(p, t);
    // public async Task Handle(ProjectCompletedNotification p, CancellationToken t) => await Internal(p, t);
    // public async Task Handle(GoalCompletedNotification p, CancellationToken t) => await Internal(p, t);
    // public async Task Handle(CursusCompletedNotification p, CancellationToken t) => await Internal(p, t);

    private static async Task Internal(INotification notification, DatabaseContext ctx, CancellationToken ct)
    {
        // TODO: Once we have SSE Figured out correctly.
        // useful for push notifications. 
        //
        // if (notification is IBroadcastChannel broadcast)
        // {
        //     var notifiableId = notification.NotifiableId;
        //     await registry.PublishAsync(notifiableId, broadcast.ToBroadcast(), token);
        // }
        if (notification is IDatabaseChannel message)
        {
            await ctx.Notifications.AddAsync(new ()
            {
                Descriptor = notification.Meta,
                ResourceId = notification.ResourceId,
                NotifiableId = notification.EntityId,
                Data = JsonSerializer.Serialize(message.ToDatabase())
            }, ct);
        }
    }
}