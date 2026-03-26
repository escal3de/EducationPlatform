using EducationPlatform.Modules.Users.Application.Contracts.Auth;
using EducationPlatform.Modules.Users.Application.Handlers;
using EducationPlatform.Modules.Users.Application.Handlers.Auth;
using EducationPlatform.Modules.Users.Application.Validators.Auth;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Users.Application.DI;

public static class Injection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IValidator<RegisterUserRequest>, RegisterUserRequestValidator>();
        services.AddScoped<IValidator<LoginUserRequest>, LoginUserRequestValidator>();

        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<LoginUserHandler>();
        services.AddScoped<GetMeHandler>();

        services.AddScoped<GetAllUsersHandler>();
        services.AddScoped<GetByIdUserHandler>();
        services.AddScoped<GetByEmailUserHandler>();
        services.AddScoped<GetByUsernameUserHandler>();
        services.AddScoped<DeleteUserHandler>();

        return services;
    }
}