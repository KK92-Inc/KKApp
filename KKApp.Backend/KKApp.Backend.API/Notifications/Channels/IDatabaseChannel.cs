// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Backend.Models.Notifications;

namespace KKApp.Backend.API.Notifications.Channels;

/// <summary>
/// Interface that mandates that the notification is to be stored in the database.
/// </summary>
/// <remarks>These notifications can be viewed on the notification dashboard.</remarks>
public interface IDatabaseChannel
{
    /// <summary>
    /// Converts this notification into a <see cref="NotificationDTO"/> payload
    /// to be serialised and stored in the database.
    /// </summary>
    public NotificationDTO ToDatabase();
}