using Microsoft.EntityFrameworkCore;
using MyPortfolio.Application.Interface;
using MyPortfolio.Application.Services;
using MyPortfolio.Domain.Interface;
using MyPortfolio.Infrastructure.Repositories;
using Portfolio.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Add DB Context (Connection string from appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Register Dependency Injection Layers
// Repository talks to the Database
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
// Service talks to the Controller
builder.Services.AddScoped<IPortfolioService, PortfolioService>();

// 3. Configure CORS (Allows React to talk to .NET)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // Default Vite port
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 4. Use CORS (Must be placed before Authorization)
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();