// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.ComponentModel.DataAnnotations;

// ============================================================================

namespace KKApp.Backend.Models.Notifications;

/// <summary>
/// A simple message notification data object.
/// </summary>
/// <param name="Markdown">The markdown content of notification.</param>
public record MessageDTO([Required] string Markdown) : NotificationDTO;