# Engine - Evaluation

There a 2 things we aim to run the evaluation engine with in terms of context:
- Is the requesting user eligible to use the rubric with it's configured rules ?
- Find me someone who is eligible to evaluate.

For the first case, if someone is requesting an evaluation, and you as the user want to pick it up. We need to check if you are capable of doing it.

So we run you against some rules.

---

For the second scenario we need to basically do a what peer++ did:
- On the last evaluation, we invoke a message to check if they require it.
- Where do we store the rules exactly ? Do we re-use the rubric against every user ?

Peer++ worked in old system the following:
1. Webhook tells us about any new evaluations
1a. Is this a project we care about
2. We check the previous evaluations
3. We check if the user had a high enough level (we don't have levels anymore)
4. We check the time it took for the previous evals
5. We check all sorts of parameters 


```
src/
└── App.Backend/
    ├── Domain/
    │   ├── Rubrics/
    │   │   ├── Rubric.cs                              # Rubric entity holding AutoMatchEnabled & EligibilityRule
    │   │   └── IRubricRepository.cs
    │   │
    │   └── Rules/
    │       ├── Context.cs                             # EvaluationContext (User, Project, Team, Evaluation, etc.)
    │       ├── Rule.cs                                # Base / union definition for rules
    │       ├── IRuleEvaluator.cs                      # Non-generic & generic IRuleEvaluator<TRule>
    │       │
    │       ├── Composites/
    │       │   ├── AllOfRule.cs
    │       │   ├── AnyOfRule.cs
    │       │   ├── NotRule.cs
    │       │   └── BranchRule.cs
    │       │
    │       ├── Leaves/
    │       │   ├── HasGoalRule.cs
    │       │   ├── ValidatedProjectRule.cs
    │       │   └── EvaluationTimingRule.cs
    │       │
    │       └── Outcomes/
    │           ├── RulePassed.cs                      # Record case 1
    │           ├── RuleFailed.cs                      # Record case 2 (Message, Code)
    │           ├── RuleSkipped.cs                     # Record case 3 (Reason)
    │           └── RuleOutcome.cs                     # union RuleOutcome(RulePassed, RuleFailed, RuleSkipped)
    │
    ├── Core/
    │   └── Engines/
    │       ├── Evaluations/
    │       │   ├── RuleEngine.cs                      # Pure evaluator: (Rule, Context) -> RuleOutcome
    │       │   └── Rules/
    │       │       ├── HasGoalEvaluator.cs
    │       │       ├── ValidatedProjectEvaluator.cs
    │       │       └── EvaluationTimingEvaluator.cs
    │       │
    │       └── Matchmaking/
    │           ├── EvaluatorMatchmakingService.cs     # Orchestrates eligibility & candidate discovery
    │           ├── IEvaluatorEligibilityRepository.cs
    │           ├── Messages/
    │           │   ├── CheckEvaluatorEligibilityQuery.cs
    │           │   ├── FindEvaluatorForEvaluationCommand.cs
    │           │   └── EvaluatorMatchFoundEvent.cs
    │           └── Outcomes/
    │               ├── MatchFound.cs                  # Record case 1
    │               ├── MatchSkipped.cs                # Record case 2
    │               ├── NoEligibleCandidate.cs           # Record case 3 (RejectionsByUser)
    │               └── MatchmakingOutcome.cs          # union MatchmakingOutcome(...)
    │
    ├── Infrastructure/
    │   ├── Persistence/
    │   │   ├── DatabaseContext.cs
    │   │   ├── EvaluatorEligibilityRepository.cs      # EF Core queries (UserGoals, ScaleTeams, candidates)
    │   │   └── Configurations/
    │   │       └── RubricConfiguration.cs             # JSON/rule serialization for Rubric.EligibilityRule
    │   │
    │   └── Messaging/
    │       └── Handlers/
    │           ├── FindEvaluatorForEvaluationHandler.cs # WolverineFx handler for matchmaking command
    │           └── EvaluatorMatchFoundHandler.cs        # WolverineFx handler when MatchFound occurs
    │
    └── Api/ (or Web/)
        └── Endpoints/ (or Controllers/)
            └── EvaluationEligibilityEndpoints.cs     # Direct eligibility check ("Can I pick this up?")
```