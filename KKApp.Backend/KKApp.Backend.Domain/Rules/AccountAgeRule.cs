// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Domain.Rules;

/// <summary>
/// Rule that enforces the age of an account in days.
/// </summary>
/// <param name="Days">How many days old the account should be.</param>
public record AccountAgeRule(uint Days) : Rule("Rule to ensure the account is N days old.");