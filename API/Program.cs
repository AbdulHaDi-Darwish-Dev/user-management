using Application;
using Persistence;
using API.Extensions;
using Infrastructure;
using BuildingBlocks.Monitoring;
using Infrastructure.Authentication.Jwt;
using BuildingBlocks.Logging.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddSharedLogging();
builder.Services.AddMonitoring(builder.Configuration);

builder.Services.AddCorsPolicy();
builder.Services.AddControllers();
builder.Services.AddSlidingWindowRateLimiting();
builder.Services.AddFixedWindowRateLimiting();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorizationPolicies();

// Layers
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPersistence(builder.Configuration);

// Swagger
builder.Services.AddSwaggerDocumentation();


var app = builder.Build();


// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UsePresentation();

app.Run();