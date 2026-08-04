using Microsoft.AspNetCore.Mvc;
using RHS.Persistence;

namespace RHS.API.Endpoints.Portfolio.Project;

public static class GetProjectApi
{
    public static void MapGetProjectRoutes(this WebApplication app)
    {
        app.MapGet("/api/projects/getproject/{id}", async (Guid id, [FromServices] PortfolioDbContext db) =>
        {
            // Return Profile and featured projects
            var result = await db.Projects.FindAsync(id);

            return result;
        });
    }
}

