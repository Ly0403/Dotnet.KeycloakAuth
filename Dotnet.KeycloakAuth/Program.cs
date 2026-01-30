using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAuthorization();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(cfg =>
    {
        cfg.Audience = builder.Configuration.GetSection("Keycloak:Audience").Value!;
        cfg.RequireHttpsMetadata = false;
        cfg.MetadataAddress = builder.Configuration.GetSection("Keycloak:MetadataAddress").Value!;

        cfg.TokenValidationParameters = new()
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration.GetSection("Keycloak:Issuer").Value!,
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();

app.UseAuthorization();

app.Map("/", (ClaimsPrincipal principal) => principal.Claims.ToDictionary(x => x.Type, x => x.Value))
    .RequireAuthorization();

app.Run();