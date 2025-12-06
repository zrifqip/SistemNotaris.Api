using Microsoft.EntityFrameworkCore;
using SistemNotaris.Api;
using SistemNotaris.Api.Endpoint;
using SistemNotaris.Api.Extensions;
using FluentValidation;
using MediatR;
using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:63342")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));
builder.Services.AddOpenApi();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<Program>()
    .AddOpenBehavior(typeof(ValidationBehavior<,>))
    );
builder.Services.AddRepositories();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.ApplyMigrations();
}

app.AddEndpoints();
app.UseCors("AllowFrontend");
app.Run();
