// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Core.Engines.Curriculum.Catalogs;

/// <summary>
/// Structured prompts for each specific step of the engine.
/// </summary>
/// <param name="Plan">The planning step of what is to be generated</param>
/// <param name="Subject">The subject requirements of the project itself.</param>
/// <param name="Rubric">The rubric requirements for the generated subject.</param>
public sealed record Instructions(string Plan, string Subject, string Rubric);
