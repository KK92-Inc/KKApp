// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using KKApp.Backend.Database;
using KKApp.Backend.Domain.Rules;

// ============================================================================

namespace KKApp.Backend.Core.Engines.Evaluation.Context;

public record struct Context(Guid EvaluatorId, Guid UserProjectId);

public sealed record EvaluationContext(Context Context);

public sealed record MatchmakingContext(Context Context);

public readonly union FactContext(EvaluationContext, MatchmakingContext);