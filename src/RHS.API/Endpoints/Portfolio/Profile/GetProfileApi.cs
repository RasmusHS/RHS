using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneOf;
using RHS.API.DTO;
using RHS.API.Errors;
using RHS.Persistence;

namespace RHS.API.Endpoints.Portfolio.Profile;

public static class GetProfileApi
{
    public static void MapGetProfileRoutes(this WebApplication app)
    {
        app.MapGet("/api/profile/getProfile/{id:guid}", async (Guid id, [FromServices] PortfolioDbContext db, [FromServices] IMapper mapper) =>
        {
            // Return Profile and featured projects
            var profile = await db.Profile.FindAsync(id);

            OneOf<ProfileResponseDto, NotFound> result = profile != null
                ? mapper.Map<ProfileResponseDto>(profile)
                : new NotFound();

            return result.Match<IResult>(
                success => Results.Ok(success),
                notFound => Results.NotFound()
                );
        });

        app.MapGet("/api/profile/getProfileAndProjects/{id:guid}", async (Guid id, [FromServices] PortfolioDbContext db, [FromServices] IMapper mapper) =>
        {
            // Return Profile and featured projects
            //var result = await db.Profile.Where(x => x.Id == id).Include(x => x.Projects.Where(y => y.ProfileId == id && y.IsFeatured == true)).ToListAsync();
            var profile = await db.Profile
                .Include(p => p.Projects.Where(pr => pr.IsFeatured))
                .FirstOrDefaultAsync();

            OneOf<ProfileResponseDto, NotFound> result = profile != null
                ? mapper.Map<ProfileResponseDto>(profile)
                : new NotFound();

            return result.Match<IResult>(
                success => Results.Ok(success),
                notFound => Results.NotFound()
                );
        });
    }
}

