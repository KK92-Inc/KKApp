// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Domain.Rules.Composites;

/// <summary>
/// Condition which triggers one rule or the other
/// </summary>
/// <param name="Condition">The condition whose outcome is the discriminator</param>
/// <param name="Then">If true, executes.</param>
/// <param name="Else">If false, executes.</param>
public record ConditionalRule(Rule Condition, Rule Then, Rule Else) : Rule("Condition triggers one rule or the other");