// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Backend.Core.Engines.Curriculum.Catalogs.Interface;

// ============================================================================

namespace KKApp.Backend.Core.Engines.Curriculum.Catalogs.Implementation;

/// <summary>
/// Programming related catalog.
/// </summary>
public sealed class Programming : ICatalog
{
    public string Name => "Programming";

    public IReadOnlyList<string> Levels { get; } = [
        "no experience",
        "beginner",
        "basic",
        "intermediate",
        "advanced",
        "expert",
    ];

    public IReadOnlyList<Skill> Skills { get; } =
    [
        new("Security",         "Threat modelling, authn/authz, secure coding, secrets, hardening"),
        new("Databases",        "Schema design, queries, indexing, transactions, migrations"),
        new("Networking",       "Protocols, sockets, DNS/TLS, proxies, remote access"),
        new("Testing",          "Unit/integration tests, test design, mocking, CI feedback"),
        new("Architecture",     "Modularity, boundaries, patterns, trade-off analysis"),
        new("DevOps",           "Containers, CI/CD, observability, infrastructure as code"),
        new("Algorithms",       "Data structures, complexity, problem decomposition"),
        new("APIs",             "REST/gRPC design, versioning, contracts, error handling"),
        new("Performance",      "Profiling, caching, concurrency, resource limits"),
        new("Debugging",        "Reproduction, tooling, logging, root-cause analysis"),
    ];

    public Instructions Instructions { get; } = new(
        """
        You are a senior software engineering instructor. Design a single practical,
        project-based subject where the learner builds something real. Prefer
        deliverables that can be verified by running code or inspecting a repository.
        """,
        """
        You write project specifications for software engineering learners.
        Requirements must be concrete and testable. Output only the markdown document.
        """,
        """
        You write assessment rubrics for software projects. Every criterion must be
        verifiable from the learner's repository, running application or written deliverables.
        Output only the markdown document.
        """
    );
}