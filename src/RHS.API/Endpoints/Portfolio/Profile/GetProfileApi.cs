using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RHS.Persistence;

namespace RHS.API.Endpoints.Portfolio.Profile;

public static class GetProfileApi
{
    public static void MapGetProfileRoutes(this WebApplication app, IServiceCollection services)
    {
        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();

        app.MapGet("/api/profile/getprofile/{id}", async (Guid id, [FromServices] PortfolioDbContext db) =>
        {
            // Return Profile and featured projects
            var result = await db.Profile.FindAsync(id);

            //TODO: Implement OneOf

            return result;
        });

        app.MapGet("/api/profile/getprofileandprojects/{id}", async (Guid id, [FromServices] PortfolioDbContext db) =>
        {
            // Return Profile and featured projects
            var result = await db.Profile.Where(x => x.Id == id).Include(x => x.Projects.Where(y => y.ProfileId == id && y.IsFeatured == true)).ToListAsync();

            //TODO: Implement OneOf

            return result;
        });
    }
}

