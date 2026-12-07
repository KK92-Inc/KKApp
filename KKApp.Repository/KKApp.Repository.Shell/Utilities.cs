
// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Diagnostics.CodeAnalysis;

namespace KKApp.Repository.Shell;

// ============================================================================

public static class Utilities
{
    [DoesNotReturn]
    public static void Fatal(string? message)
    {
        Console.Error.Write($"[ERR]: {message ?? "Unknown Error"}\n");
        Environment.Exit(1);
        throw new InvalidOperationException();
    }

    [DoesNotReturn]
    public static T Fatal<T>(string? message = null)
    {
        Fatal(message);
        throw new InvalidOperationException();
    }
}