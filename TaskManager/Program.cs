using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.DTOs;
using TaskManager.Application;
using TaskManager.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseInMemoryDatabase("TestDB"));


builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

builder.Services.AddControllers();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
});
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToUpperInvariant());
        }
    });

}



// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();

    var users = new[]
    {
        new TaskManager.Domain.User { Id = 1, Name = "Ana García" },
        new TaskManager.Domain.User { Id = 2, Name = "Carlos López" },
        new TaskManager.Domain.User { Id = 3, Name = "María Rodríguez" },
        new TaskManager.Domain.User { Id = 4, Name = "Juan Martínez" },
        new TaskManager.Domain.User { Id = 5, Name = "Laura Fernández" },
    };
    db.Users.AddRange(users);

    db.Tasks.AddRange(
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Diseñar base de datos", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-5), UserId = 1 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Crear API REST", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-3), UserId = 1 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Escribir tests unitarios", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-2), UserId = 2 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Configurar CI/CD", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-4), UserId = 2 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Deploy a producción", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-1), UserId = 2 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Revisar pull requests", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-1), UserId = 3 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Documentar endpoints", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-6), UserId = 4 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Optimizar queries", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-2), UserId = 4 },
        new TaskManager.Domain.Task { Id = Guid.NewGuid(), Title = "Configurar logging", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-3), UserId = 5 }
    );

    await db.SaveChangesAsync();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

