using EducationPlatform.Host.Middlewares.Auth;
using EducationPlatform.Modules.Courses.API.Map;
using EducationPlatform.Modules.Courses.Persistence.DataBase;
using EducationPlatform.Modules.Shared.Common;
using EducationPlatform.Modules.Users.API.Map;
using EducationPlatform.Modules.Users.Persistence.DataBase;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOptionedAuthentication(builder.Configuration);

builder.Services.AddModuleUsers(builder.Configuration);
builder.Services.AddModuleCourses(builder.Configuration);

var app = builder.Build();

await app.Services.InitializeCoursesDatabaseAsync();
await app.Services.InitializeUsersDatabaseAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapModuleUsers();
app.MapModuleCourses();

app.Run();
