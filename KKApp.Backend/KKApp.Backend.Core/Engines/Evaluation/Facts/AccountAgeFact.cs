// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using KKApp.Backend.Database;
using KKApp.Backend.Domain.Rules;
using KKApp.Backend.Core.Engines.Evaluation.Context;

// ============================================================================

namespace KKApp.Backend.Core.Engines.Evaluation.Facts;

/// <summary>
/// Evalutor for the <see cref="AccountAgeRule"/>.
/// </summary>
/// <param name="db"></param>
public sealed class AccountAgeFact(DatabaseContext db) : IFact<AccountAgeRule>
{
    public string Name => nameof(AccountAgeFact);

    public async Task<FactOutcome> EvaluateAsync(AccountAgeRule rule, FactContext ctx, CancellationToken ct)
    {
        return new FactFailed("Not Implemented...");
    }
}