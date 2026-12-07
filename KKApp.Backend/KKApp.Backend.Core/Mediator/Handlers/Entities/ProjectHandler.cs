// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Wolverine.Attributes;
using Microsoft.EntityFrameworkCore;

using KKApp.Backend.Database;
using KKApp.Backend.Domain.Entities;
using KKApp.Backend.Core.Mediator.Commands.Entities;
using KKApp.Backend.Core.Query;
using KKApp.Backend.Models.Requests.Projects;

// ============================================================================

namespace KKApp.Backend.Core.Mediator.Handlers.Entities;

[WolverineHandler]
public class ProjectHandler() : IEntityHandler<Project>
{
    [NonTransactional]
    public static async Task<Project?> Handle(FindProject c, DatabaseContext db, CancellationToken ct)
    {
        return await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == c.Id, ct);
    }

    [NonTransactional]
    public static async Task<PaginatedList<Project>> Handle(PaginateProject p, DatabaseContext db, CancellationToken ct)
    {
        return await db.Projects
            .AsNoTracking()
            .Sort(p.Sorting)
            .PaginateAsync(p.Pagination, ct);

            // .Where(f => f is not null)
            // .Aggregate(db.Projects.AsQueryable(), (c, filter) => c.Where(filter!))
            //.Sort(p.Sort)
            //.PaginateAsync(pagination, token);
        // return await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == c.Id, ct);
    }

    public static async Task<Project> Handle(PostProjectRequestDTO dto, DatabaseContext db, CancellationToken ct)
    {
        return new Project() { Name = "", Description = "" };
    }


    // public static async Task<Project?> Handle(UpdateProjectDto dto, DatabaseContext db, CancellationToken ct)
    // {
    //     var project = await db.Projects.FindAsync([dto.Id], ct);
    //     if (project is null) return null;

    //     project.Name = dto.Name ?? project.Name;
    //     return project; // Wolverine calls SaveChanges and commits after this returns
    // }
}