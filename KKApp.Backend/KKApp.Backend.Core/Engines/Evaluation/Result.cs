// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Core.Engines.Evaluation;

public sealed record FactPassed;

public sealed record FactFailed(string Reason);

public sealed record FactSkipped(string Reason);

/// <summary>
/// Union of outcomes regarding a fact.
/// </summary>
public readonly union FactOutcome(FactPassed, FactFailed, FactSkipped)
{
    public readonly bool IsPassed => this is FactPassed;

    public static FactOutcome Fail(string message, string? code) => new FactFailed(message);

    public static FactOutcome Skip(string reason) => new FactSkipped(reason);

    public static FactOutcome Combine(IList<FactFailed> failures)
    {
        if (failures.Count is 1)
            return failures[0];

        var merged = string.Join("; ", failures.Select(f => f.Reason));
        return new FactFailed(merged);
    }
}