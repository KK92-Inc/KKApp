// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Core.Engines.Evaluation.Enums;

/// <summary>
/// Provides context as to who is who in an evaluation.
/// </summary>
public enum Role
{
    /// <summary>
    /// This entity is the reviewer conducting the evaluation.
    /// </summary>
    Reviewer,

    /// <summary>
    /// This entity is the reviewee receiving the evaluation.
    /// </summary>
    Reviewee
}