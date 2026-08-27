using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneOf;
using RHS.API.DTO;
using RHS.API.Errors;
using RHS.Persistence;

namespace RHS.API.Endpoints.Portfolio.Project;

public static class GetProjectApi
{
    public static void MapGetProjectRoutes(this WebApplication app)
    {
        app.MapGet("/api/projects/getProject/{id:guid}", async (Guid id, [FromServices] PortfolioDbContext db, [FromServices] IMapper mapper) =>
        {
            // Return Profile and featured projects
            var project = await db.Projects.FindAsync(id);

            OneOf<ProjectResponseDto, NotFound> result = project != null
                ? mapper.Map<ProjectResponseDto>(project)
                : new NotFound();

            return result.Match<IResult>(
                success => Results.Ok(success),
                notFound => Results.NotFound()
                );
        });

        //GetAll Projects
        app.MapGet("/api/projects/getAllProjects/{profileId:guid}", async (Guid profileId, [FromServices] PortfolioDbContext db, [FromServices] IMapper mapper) =>
        {
            var projects = await db.Projects.Where(x => x.ProfileId == profileId).ToListAsync();

            OneOf<List<ProjectResponseDto>, NotFound> result = projects != null
                ? mapper.Map<List<ProjectResponseDto>>(projects)
                : new NotFound();

            return result.Match<IResult>(
                success => Results.Ok(success),
                notFound => Results.NotFound()
                );
        });
    }
}

