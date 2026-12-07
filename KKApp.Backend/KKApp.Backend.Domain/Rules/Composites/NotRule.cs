// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Domain.Rules.Composites;

/// <summary>
/// Inverts the outcome of a rule.
/// </summary>
/// <param name="Rule">If pass, then fail. If fail then pass.</param>
public record NotRule(Rule Rule) : Rule("Inverts the rule.");