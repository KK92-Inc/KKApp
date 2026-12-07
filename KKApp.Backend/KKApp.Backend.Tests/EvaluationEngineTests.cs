using KKApp.Backend.Core.Engines.Evaluation;
using KKApp.Backend.Core.Engines.Evaluation.Context;
using KKApp.Backend.Core.Engines.Evaluation.Facts;
using KKApp.Backend.Domain.Rules;

namespace KKApp.Backend.Tests;

public class EvaluationEngineTests
{
    [Fact]
    public async Task EvaluateAsync_WhenFactPasses_ReturnsPassed()
    {
        var engine = new Engine([new StubAccountAgeFact(new FactPassed())]);
        var result = await engine.EvaluateAsync(new AccountAgeRule(30), default);
        Assert.True(result is FactPassed);
    }

    private sealed class StubAccountAgeFact(FactOutcome outcome): IFact<AccountAgeRule>
    {
        public string Name => nameof(AccountAgeRule);

        public Task<FactOutcome> EvaluateAsync(AccountAgeRule rule, FactContext ctx, CancellationToken ct)
        {
            return Task.FromResult(outcome);
        }
    }
}

