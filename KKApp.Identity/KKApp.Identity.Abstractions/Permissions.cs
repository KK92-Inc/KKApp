// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Reflection;

namespace KKApp.Identity.Abstractions;

/// <summary>
/// Every permission the platform knows about. The values are carried in the
/// <c>permission</c> claim of access tokens. For third-party clients the very same
/// strings double as OAuth scopes, so a user can grant an app exactly
/// "projects:read" and nothing else.
/// <para>
/// Named <c>ApplicationPermissions</c> (not <c>Permissions</c>) on purpose: OpenIddict has a
/// <c>Permissions</c> constants class and the two would be ambiguous in every file
/// that does <c>using static OpenIddictConstants</c>.
/// </para>
/// To add a permission, add a <c>const string</c> here. Registration, policies and
/// <see cref="All"/> pick it up automatically.
/// </summary>
public static class ApplicationPermissions
{
    // applications
    public const string ApplicationsDelete = "applications:delete";
    public const string ApplicationsRead = "applications:read";
    public const string ApplicationsWrite = "applications:write";

    // clients
    public const string ClientsDelete = "clients:delete";
    public const string ClientsRead = "clients:read";
    public const string ClientsWrite = "clients:write";

    // comments
    public const string CommentsDelete = "comments:delete";
    public const string CommentsRead = "comments:read";
    public const string CommentsWrite = "comments:write";

    // cursus
    public const string CursusDelete = "cursus:delete";
    public const string CursusGraphRead = "cursus:graph:read";
    public const string CursusRead = "cursus:read";
    public const string CursusWrite = "cursus:write";

    // goals
    public const string GoalsDelete = "goals:delete";
    public const string GoalsRead = "goals:read";
    public const string GoalsWrite = "goals:write";

    // projects
    public const string ProjectsDelete = "projects:delete";
    public const string ProjectsRead = "projects:read";
    public const string ProjectsWrite = "projects:write";

    // repository
    public const string RepositoryDelete = "repository:delete";
    public const string RepositoryRead = "repository:read";
    public const string RepositoryWrite = "repository:write";

    // reviews
    public const string ReviewsDelete = "reviews:delete";
    public const string ReviewsRead = "reviews:read";
    public const string ReviewsWrite = "reviews:write";

    // rubrics
    public const string RubricsDelete = "rubrics:delete";
    public const string RubricsRead = "rubrics:read";
    public const string RubricsWrite = "rubrics:write";

    // sessions (a user's own sign-ins and connected apps)
    public const string SessionsDelete = "sessions:delete";
    public const string SessionsRead = "sessions:read";

    // user
    public const string UserProfileAvatarWrite = "user:profile:avatar:write";
    public const string UserProfileRead = "user:profile:read";
    public const string UserProfileWrite = "user:profile:write";

    // users
    public const string UsersDelete = "users:delete";
    public const string UsersRead = "users:read";
    public const string UsersWrite = "users:write";

    // workspaces
    public const string WorkspacesDelete = "workspaces:delete";
    public const string WorkspacesRead = "workspaces:read";
    public const string WorkspacesWrite = "workspaces:write";

    /// <summary>
    /// All permission names, discovered from the constants.
    /// Reflection runs once, when this type is first used.
    /// </summary>
    public static readonly IReadOnlyList<string> All = [.. typeof(ApplicationPermissions)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f is { IsLiteral: true, IsInitOnly: false } && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!)];
}