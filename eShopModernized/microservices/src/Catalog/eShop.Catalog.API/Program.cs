using eShop.Catalog.Application.Interfaces;
using eShop.Catalog.Application.Services;
using eShop.Catalog.Domain.Interfaces;
using eShop.Catalog.Infrastructure.Data;
using eShop.Catalog.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder => 
        tracerProviderBuilder.AddJaegerExporter()
            .AddSource("eShop.Catalog"))
    .WithMetrics(metricsProviderBuilder =>
        metricsProviderBuilder.AddPrometheusExporter());

// Database context
builder.Services.AddDbContext<CatalogDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Application services
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<ICatalogService, CatalogService>();

// Service Discovery
builder.Services.AddServiceDiscovery();
builder.Services.AddHttpPolicySelector();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
