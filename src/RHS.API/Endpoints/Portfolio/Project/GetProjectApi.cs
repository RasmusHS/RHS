using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RHS.API.DTO;
using RHS.Persistence;

namespace RHS.API.Endpoints.Portfolio.Project;

public static class GetProjectApi
{
    public static void MapGetProjectRoutes(this WebApplication app, IServiceCollection services)
    {
        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();

        app.MapGet("/api/projects/getproject/{id}", async (Guid id, [FromServices] PortfolioDbContext db) =>
        {
            // Return Profile and featured projects
            var result = await db.Projects.FindAsync(id);

            //TODO: Implement OneOf

            var resultDto = mapper.Map<ProjectResponseDto>(result);

            return result;
        });
    }
}

