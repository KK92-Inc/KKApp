// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Identity.Server.ViewModels;

public sealed record ScopeInfo(string Name, string Description);

/// <summary>
/// What the consent screen shows.
/// </summary>
public sealed record AuthorizeViewModel(string ApplicationName, string UserName, IReadOnlyList<ScopeInfo> Scopes);
