// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Text.Json.Serialization;

// ============================================================================

namespace KKApp.Backend.Models.Notifications;

/// <summary>
/// Base notification data object.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(MessageDTO), typeDiscriminator: "Message")]
// [JsonDerivedType(typeof(ProjectInviteData), typeDiscriminator: "ProjectInvite")]
public abstract record NotificationDTO;