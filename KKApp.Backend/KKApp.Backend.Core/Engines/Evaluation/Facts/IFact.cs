using KKApp.Backend.Domain.Rules;
using KKApp.Backend.Core.Engines.Evaluation.Context;

namespace KKApp.Backend.Core.Engines.Evaluation.Facts;

public interface IFact
{
    string Name { get; }

    Task<FactOutcome> EvaluateAsync(Rule rule, FactContext ctx, CancellationToken ct);
}

public interface IFact<TRule> : IFact where TRule : Rule
{
    abstract string IFact.Name { get;}

    Task<FactOutcome> EvaluateAsync(TRule rule, FactContext ctx, CancellationToken ct);

    Task<FactOutcome> IFact.EvaluateAsync(Rule rule, FactContext ctx, CancellationToken ct) => EvaluateAsync((TRule)rule, ctx, ct);
}