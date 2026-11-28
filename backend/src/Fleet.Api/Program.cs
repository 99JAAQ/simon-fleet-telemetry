using Fleet.Api.Endpoints;
using Fleet.Api.Services;
using Fleet.Api.Storage;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);



builder.Services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
builder.Services.AddSingleton<VehicleStatusCalculator>();

builder.Services.AddSingleton(TimeProvider.System);


const string FrontendCorsPolicy = "Frontend";

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseCors(FrontendCorsPolicy);

app.MapGpsEndpoints();
app.MapVehicleEndpoints();


app.Run();

