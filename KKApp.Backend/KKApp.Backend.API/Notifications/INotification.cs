// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Backend.Domain.Enums;

// ============================================================================

namespace KKApp.Backend.API.Notifications;

/// <summary>
/// Interface for defining notification messages.
/// </summary>
public interface INotification
{
    /// <summary>
    /// The entity ID this notification is for.
    /// E.g: A user, a organization, ...
    /// </summary>
    public Guid EntityId { get; }

    /// <summary>
    /// The optional resource this is about.
    /// E.g: Project X, Goal Y, ...
    /// </summary>
    public Guid? ResourceId { get; }

    /// <summary>
    /// Additional meta data that helps narrow down info about the notification.
    /// E.g: AcceptOrDecline, Project, Goal, ...
    /// </summary>
    public NotificationType Meta { get; }
}