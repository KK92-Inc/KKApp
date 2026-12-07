// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================
// Purpose: Provide methods to generate dynamic curriculum content
//          based on a set of focused skills one should learn.
// Note:    Invoke this message via the bus instead never directly in a
//          request, LLM generation can take a few minutes.
// ============================================================================

using Microsoft.Extensions.AI;
using KKApp.Backend.Core.Engines.Curriculum.Catalogs.Interface;

// ============================================================================

namespace KKApp.Backend.Core.Engines.Curriculum;

/// <summary>
/// Curriculum engine to generate dynamic content based on a set of
/// requirements / focused skills.
/// </summary>
public static class Engine
{
    /// <summary>
    /// Max attempts until we give up entirely.
    /// </summary>
    public static int MaxAttempts { get; } = 3;

    /// <summary>
    /// Temperature by default should be more random / creative.
    /// </summary>
    public static float CreativeTemperature { get; } = 0.7f;
    
    /// <summary>
    /// In case of mistakes, be more conservative about the ideas / changes.
    /// </summary>
    public static float RepairTemperature { get; } = 0.2f;

    public static async Task<int> GenerateProjectAsync(this IChatClient chat)
    {
        return 1;
    }
}