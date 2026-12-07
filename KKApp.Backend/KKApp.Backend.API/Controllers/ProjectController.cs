// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Wolverine;

using KKApp.Backend.Core.Query;
using KKApp.Backend.API.Params;
using KKApp.Backend.Domain.Entities;
using KKApp.Backend.Core.Mediator.Commands.Entities;
using KKApp.Backend.Models.Response.Projects;
using KKApp.Backend.Models.Requests.Projects;

// ============================================================================

namespace KKApp.Backend.API.Controllers;

[Route("projects")]
[Authorize, ApiController]
public class ProjectController(IMessageBus bus) : Controller
{
    [EndpointSummary("Get a page of project")]
    [EndpointDescription("Retrieves a page of various projects.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesErrorResponseType(typeof(ProblemDetails))]
    [HttpGet, Produces("application/json")]
    public async Task<ActionResult<IEnumerable<ProjectDTO>>> GetPage(
        Sorting sorting,
        Pagination pagination,
        CancellationToken token
    )
    {
        var command = new PaginateProject()
        {
            Pagination = pagination,
            Sorting = sorting,
        };

        var page = await bus.InvokeAsync<PaginatedList<Project>>(command, token);
        page.AppendHeaders(Response.Headers);
        return Ok(page.Items.Select(c => new ProjectDTO(c)));
    }

    [EndpointSummary("Get a project")]
    [EndpointDescription("Retrieves a specific project by an Id.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesErrorResponseType(typeof(ProblemDetails))]
    [HttpGet("{id:guid}"), Produces("application/json")]
    public async Task<ActionResult<ProjectDTO>> FindById(Guid id, CancellationToken token)
    {
        var command = new FindProject() { Id = id };
        var project = await bus.InvokeAsync<Project>(command, token);
        return project is null ? NotFound() : Ok(new ProjectDTO(project));
    }

    [EndpointSummary("Create a project")]
    [EndpointDescription("Creates a project.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesErrorResponseType(typeof(ProblemDetails))]
    [HttpPost, Produces("application/json")]
    public async Task<ActionResult<ProjectDTO>> Create([FromBody] PostProjectRequestDTO dto, CancellationToken token)
    {
        var project = await bus.InvokeAsync<Project>(dto, token);
        return Ok(new ProjectDTO(project));
    }
}
