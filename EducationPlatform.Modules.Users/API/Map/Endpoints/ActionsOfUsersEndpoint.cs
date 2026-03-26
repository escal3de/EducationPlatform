using EducationPlatform.Modules.Users.Application.Handlers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EducationPlatform.Modules.Users.API.Map.Endpoints;

public static class ActionsOfUsersEndpoint
{
    public static RouteGroupBuilder MapActionsOfUsersEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/all",
                async (GetAllUsersHandler handler, CancellationToken cancellationToken = default)
                    => Results.Ok(await handler.HandleAsync(cancellationToken)))
            .RequireAuthorization();

        group.MapGet("/by-id/{id:guid}",
                async (GetByIdUserHandler handler, Guid id, CancellationToken cancellationToken = default)
                    => Results.Ok(await handler.HandleAsync(id, cancellationToken)))
            .RequireAuthorization();

        group.MapGet("/by-email/{email}",
                async (GetByEmailUserHandler handler, string email, CancellationToken cancellationToken = default)
                    => Results.Ok(await handler.HandleAsync(email, cancellationToken)))
            .RequireAuthorization();

        group.MapGet("/by-username/{username}",
                async (GetByUsernameUserHandler handler, string username, CancellationToken cancellationToken = default)
                    => Results.Ok(await handler.HandleAsync(username, cancellationToken)))
            .RequireAuthorization();

        group.MapDelete("/by-id/{id:guid}",
            async (DeleteUserHandler handler, Guid id, CancellationToken cancellationToken = default) =>
            {
                await handler.HandleAsync(id, cancellationToken);
                return Results.NoContent();
            });

        return group;
    }
}