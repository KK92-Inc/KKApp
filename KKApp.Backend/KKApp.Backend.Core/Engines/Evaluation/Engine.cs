// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Backend.Domain.Rules;
using KKApp.Backend.Core.Engines.Evaluation.Facts;
using KKApp.Backend.Core.Engines.Evaluation.Context;
using KKApp.Backend.Domain.Rules.Composites;

// ============================================================================

namespace KKApp.Backend.Core.Engines.Evaluation;


public sealed class Engine(IEnumerable<IFact> facts)
{
    private readonly IReadOnlyDictionary<string, IFact> _evaluators = facts.ToDictionary(e => e.Name);

    public async Task<FactOutcome> EvaluateAsync(Rule rule, FactContext ctx, CancellationToken ct = default)
    {
        return rule switch
        {
            AllOfRule allOf => await AllAsync(allOf.Rules, ctx, ct),
            AnyOfRule anyOf => await AnyAsync(anyOf.Rules, ctx, ct),
            NotRule not => Invert(await EvaluateAsync(not.Rule, ctx, ct)),
            ConditionalRule branch => await IfAsync(branch, ctx, ct),
            _ => await DispatchAsync(rule, ctx, ct),
        };
    }

    private async Task<FactOutcome> DispatchAsync(Rule rule, FactContext ctx, CancellationToken ct)
    {
        if (!_evaluators.TryGetValue(rule.GetType().Name, out var evaluator))
            return new FactFailed($"No evaluator registered for '{rule.GetType().Name}'.");
        return await evaluator.EvaluateAsync(rule, ctx, ct);
    }

    private async Task<FactOutcome> AllAsync(IEnumerable<Rule> rules, FactContext ctx, CancellationToken ct)
    {
        var failures = new List<FactFailed>();

        foreach (var rule in rules)
            if (await EvaluateAsync(rule, ctx, ct) is FactFailed failed)
                failures.Add(failed);

        if (failures.Count is 0)
            return new FactPassed();
        return FactOutcome.Combine(failures);
    }

    private async Task<FactOutcome> AnyAsync(IEnumerable<Rule> rules, FactContext ctx, CancellationToken ct)
    {
        var failures = new List<FactFailed>();

        foreach (var rule in rules)
        {
            var result = await EvaluateAsync(rule, ctx, ct);
            if (result is FactPassed)
                return result;
            if (result is FactFailed failed)
                failures.Add(failed);
        }

        if (failures.Count is 0)
            return new FactFailed("At least one rule must pass");
        return FactOutcome.Combine(failures);
    }

    private async Task<FactOutcome> IfAsync(ConditionalRule branch, FactContext ctx, CancellationToken ct)
    {
        return await EvaluateAsync(branch.Condition, ctx, ct) switch
        {
            FactPassed => await EvaluateAsync(branch.Then, ctx, ct),
            FactFailed => await EvaluateAsync(branch.Else, ctx, ct),
            // NOTE(W2): Skipped is not truthy in our case.
            FactSkipped => await EvaluateAsync(branch.Else, ctx, ct),
        };
    }

    private static FactOutcome Invert(FactOutcome result)
    {
        return result switch
        {
            FactFailed => new FactPassed(),
            FactPassed => new FactFailed("Rule must pass"),
            _ => result,
        };
    }
}