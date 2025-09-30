using Microsoft.EntityFrameworkCore;
using Wolverine;
using WolverineSample.Api.Data;
using WolverineSample.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("TodoDb");
});

builder.UseWolverine(options =>
{
    options.Durability.Mode = DurabilityMode.MediatorOnly;
});

// builder.Services.AddMediatR(cfg =>
// {
//     cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
// });

var app = builder.Build();
AddSeedData(app);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
return;

void AddSeedData(WebApplication webApplication)
{
    using var scope = webApplication.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (context.TodoItems.Any())
    {
        return;
    }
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

// Make the implicit Program class public so test projects can access it
public partial class Program
{}