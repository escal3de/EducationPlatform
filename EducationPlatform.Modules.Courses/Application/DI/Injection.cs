using EducationPlatform.Modules.Courses.Application.Contracts;
using EducationPlatform.Modules.Courses.Application.Handlers;
using EducationPlatform.Modules.Courses.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Courses.Application.DI;

public static class Injection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateCourseRequest>, CreateCourseRequestValidator>();

        services.AddScoped<CreateCourseHandler>();
        services.AddScoped<GetByIdCourseHandler>();
        services.AddScoped<GetAllCoursesHandler>();
        services.AddScoped<DeleteCourseHandler>();
        
        return services;
    }
}