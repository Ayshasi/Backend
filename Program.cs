using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TestUsers.Interface;
using TestUsers.Models;
using TestUsers.Repository;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// 🔹 Add Controller Services
// ---------------------------------------------------------
builder.Services.AddControllers();

// ---------------------------------------------------------
// 🔹 Swagger Configuration + JWT Support
// ---------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TestUsers API",
        Version = "v1",
        Description = "API implementing AES encryption and JWT authorization with Swagger support"
    });

    // ✅ Add Bearer Token Input in Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer {token}' to authorize",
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
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// ---------------------------------------------------------
// 🔹 JWT Authentication Configuration
// ---------------------------------------------------------
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException("❌ Missing JWT configuration. Please verify appsettings.json.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero // ✅ prevents default 5-min grace period
        };
    });

builder.Services.AddAuthorization();

// ---------------------------------------------------------
// 🔹 Database Configuration (EF Core + SQL Server)
// ---------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("❌ Database connection string 'DefaultConnection' not found in appsettings.json.");
}

builder.Services.AddDbContext<KpianalyticsDevContext>(options =>
    options.UseSqlServer(connectionString));

// ---------------------------------------------------------
// 🔹 Dependency Injection for Repository Pattern
// ---------------------------------------------------------
builder.Services.AddScoped<ITestUserInterface, TestUserRepository>();

// ---------------------------------------------------------
// 🔹 Build Application
// ---------------------------------------------------------
var app = builder.Build();

// ---------------------------------------------------------
// 🔹 Middleware Pipeline
// ---------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TestUsers API v1");
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
