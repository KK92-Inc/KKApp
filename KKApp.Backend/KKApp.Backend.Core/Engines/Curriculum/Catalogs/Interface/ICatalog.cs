// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Backend.Core.Engines.Curriculum.Catalogs.Interface;

/// <summary>
/// A catalog is a collection of skills and prompts that describe a
/// proficiency of something. It is basically a guideline as to
/// how to generate content for a topic.
/// </summary>
public interface ICatalog
{   
    /// <summary>
    /// Name of the Catalog, e.g: "Psychology"
    /// </summary>
    public string Name { get; }
    
    /// <summary>
    /// The skills this catalog should cover:
    /// <code>
    /// 
    /// Example:
    /// ("Security",         "Threat modelling, authn/authz, secure coding, secrets, hardening"),
    /// ("Databases",        "Schema design, queries, indexing, transactions, migrations"),
    /// ("Networking",       "Protocols, sockets, DNS/TLS, proxies, remote access"),
    /// ("Testing",          "Unit/integration tests, test design, mocking, CI feedback"),
    /// ("Architecture",     "Modularity, boundaries, patterns, trade-off analysis"),
    /// ("DevOps",           "Containers, CI/CD, observability, infrastructure as code"),
    /// ("Algorithms",       "Data structures, complexity, problem decomposition"),
    /// ("APIs",             "REST/gRPC design, versioning, contracts, error handling"),
    /// ("Performance",      "Profiling, caching, concurrency, resource limits"),
    /// ("Debugging",        "Reproduction, tooling, logging, root-cause analysis"),
    /// </code>
    /// </summary>
    public IReadOnlyList<Skill> Skills { get; }
    
    /// <summary>
    /// The levels of difficulty that exist. These are used to explain to the
    /// generator how accessible / difficult to make the skills being covered.
    /// <code>
    /// Example:
    /// "no experience",
    /// "beginner",
    /// "basic",
    /// "intermediate",
    /// "advanced",
    /// "expert"
    /// </code>
    /// </summary>
    public IReadOnlyList<string> Levels { get; }

    /// <summary>
    /// Mandatory, so every catalog (including composites) decides how the LLM is steered.
    /// </summary>
    public Instructions Instructions { get; }

    /// <summary>
    /// Derived, so they can't get wont get out of sync with Levels
    /// </summary>
    public int MaxLevel => Levels.Count - 1;

    /// <summary>
    /// Retreives the level label used to describe the difficulty.
    /// </summary>
    /// <param name="level">The target level, clamped to the max possible level.</param>
    /// <returns></returns>
    string GetLabel(int level) => Levels[Math.Clamp(level, 0, MaxLevel)];
}