using Persistence;
using Application;
using API.Extensions;
using Infrastructure;
using Application.UseCases.Users;
using Infrastructure.Authentication.Jwt;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCorsPolicy();
builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorizationPolicies();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(typeof(GetUserQueryHandler).Assembly);
});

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