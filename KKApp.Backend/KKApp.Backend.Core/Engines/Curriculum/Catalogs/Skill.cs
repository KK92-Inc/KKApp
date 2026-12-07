// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Core.Engines.Curriculum.Catalogs;

/// <summary>
/// A skill is a targeted requirement with what the skill entails.
/// E.g: Security in programming should cover the following topics.
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="Description"></param>
public sealed record Skill(string Id, string Name, string Description)
{
    public Skill(string name, string description) : this(name, name, description) { }
}
