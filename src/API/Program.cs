using API.Extensions;
using API.Middleware;
using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using FluentValidation.AspNetCore;
using Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Linq;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. DYNAMIC DATABASE ENVIRONMENT SAFEGUARD
// ==========================================
bool isTestingEnvironment = AppDomain.CurrentDomain.GetAssemblies()
    .Any(a => a.FullName!.Contains("test", StringComparison.OrdinalIgnoreCase));

if (!isTestingEnvironment)
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// ==========================================
// 2. CORE CLEAN ARCHITECTURE INTERFACES DI
// ==========================================
builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductService, ProductService>();

// ==========================================
// 3. AUTHENTICATION & SECURITY POLICIES
// ==========================================
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"] ?? "FallbackSystemDevelopmentSecretKeyToken2026!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "CRNAPI",
        ValidAudience = jwtSettings["Audience"] ?? "CRNUsers",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ==========================================
// 4. PRESENTATION & CONTROLLER PIPELINES
// ==========================================
builder.Services.AddControllers();

// Clean FluentValidation setup for version 12
builder.Services.AddFluentValidation(fv =>
    fv.RegisterValidatorsFromAssemblyContaining<IProductService>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CRN RESTful Backend API Assessment",
        Version = "v1",
        Description = "Clean Architecture API handling products management contracts securely."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ==========================================
// 5. HTTP REQUEST ORCHESTRATION MIDDLEWARE
// ==========================================
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CRN API v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

// ==========================================
// 6. AUTOMATED RELATIONAL SCHEMA MIGRATOR
// ==========================================
if (!isTestingEnvironment)
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // This forces Entity Framework to automatically create the database 
        // and apply schemas directly at runtime without needing the command line!
        context.Database.EnsureCreated();
    }

    app.ApplyMigrations();
}

app.Run();

public partial class Program { }