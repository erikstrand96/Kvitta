using Infrastructure.Database.Context;
using Infrastructure.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Kvitta.Endpoints;

public static class ValuablesEndpoints
{
    public static void MapValuablesEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        routeBuilder.MapGet("/valuables", async (KvittaDbContext context) =>
        {
           var valuables = await context.Valuables.ToListAsync();

           return Results.Ok(valuables);
        });
        
        routeBuilder.MapPost("/valuables", async (KvittaDbContext dbContext, Valuable valuable) =>
        {
            var validationErrors = ValidateValuable(valuable);

            if (validationErrors.Count > 0)
            {
                return Results.ValidationProblem(validationErrors);
            }

            dbContext.Valuables.Add(valuable);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/valuables/{valuable.Id}", valuable);
        });

        routeBuilder.MapGet("/valuables/{id}", async (Guid id, KvittaDbContext dbContext) =>
        {
            var valuable = await dbContext.Valuables.FirstOrDefaultAsync(x => x.Id == id);

            return valuable is null ? Results.NotFound() : Results.Ok(valuable);

        });

        routeBuilder.MapDelete("/valuables/{id}", async (KvittaDbContext context, Guid id) =>
        {
            var valuable = await context.Valuables.FindAsync(id);

            if (valuable is null)
            {
                return Results.NotFound();
            }

            context.Valuables.Remove(valuable);
            await context.SaveChangesAsync();

            return Results.Ok();
        });

    }

    private static Dictionary<string, string[]> ValidateValuable(Valuable valuable)
    {

        var validationErrors = new Dictionary<string, string[]>();

        if (string.IsNullOrEmpty(valuable.Name))
        {
            validationErrors.Add(nameof(valuable.Name), new[] { "Name is required." });
        }
        else if (valuable.Name.Length > 25)
        {
            validationErrors.Add(nameof(valuable.Name), new[] { "Name must be 25 characters or fewer." });
        }

        if (valuable.Description?.Length > 255)
        {
            validationErrors.Add(nameof(valuable.Description), new[] { "Description must be 255 characters or fewer." });
        }
        return validationErrors;
    }
}