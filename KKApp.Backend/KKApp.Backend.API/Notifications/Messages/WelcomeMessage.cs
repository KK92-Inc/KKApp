// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using App.Backend.Models.Responses.Entities;
using KKApp.Backend.API.Notifications.Channels;
using KKApp.Backend.Domain.Enums;
using KKApp.Backend.Models.Notifications;

// ============================================================================

namespace KKApp.Backend.API.Notifications.Messages;

public sealed record WelcomeMessage(UserDTO User) : INotification, IDatabaseChannel
{
    public Guid EntityId => User.Id;

    public Guid? ResourceId => null;

    public NotificationType Meta => NotificationType.User | NotificationType.Feed | NotificationType.Welcome;

    public NotificationDTO ToDatabase()
    {
        // TODO: Configurable ?
        return new MessageDTO($"# Welcome, {User.Login}!\nYour account is ready.");
    }
}