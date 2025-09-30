using Microsoft.EntityFrameworkCore;
using WolverineSample.Api.Data;
using WolverineSample.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext with InMemory database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

// Configure MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.TodoItems.Any())
    {
        context.TodoItems.AddRange(
            new TodoItem
            {
                Title = "Learn ASP.NET Core",
                Description = "Study the fundamentals of ASP.NET Core development",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            },
            new TodoItem
            {
                Title = "Implement CQRS Pattern",
                Description = "Apply Command Query Responsibility Segregation using MediatR",
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new TodoItem
            {
                Title = "Write Integration Tests",
                Description = "Add comprehensive integration tests for all API endpoints",
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddHours(-1)
            },
            new TodoItem
            {
                Title = "Deploy to Production",
                Description = "Configure CI/CD pipeline and deploy to Azure",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow.AddHours(-3)
            }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

// Make the implicit Program class public so test projects can access it
public partial class Program
{
}