// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Domain.Rules.Composites;

/// <summary>
/// Any child rules must pass.
/// </summary>
/// <param name="Rules"></param>
public record AnyOfRule(IEnumerable<Rule> Rules) : Rule("Any child rules must pass");