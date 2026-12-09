using Steeltoe.Discovery;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddDiscoveryServer();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder => 
        tracerProviderBuilder.AddJaegerExporter()
            .AddSource("eShop.ServiceDiscovery"))
    .WithMetrics(metricsProviderBuilder =>
        metricsProviderBuilder.AddPrometheusExporter());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseDiscoveryServer();

app.MapControllers();

app.Run();
