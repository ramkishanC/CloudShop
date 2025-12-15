using Identity.API.Data;
using Identity.API.Repositories;
using Identity.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer; // ✅ Required
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens; // ✅ Required
using Serilog;
using System.Text; // ✅ Required

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Host.UseSerilog((context, config) =>
{
    config.ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddDbContext<IdentityDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityDatabase")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAutoMapper(typeof(Program));

// ==========================================
// ✅ 1. ADD AUTHENTICATION SERVICES (MISSING)
// ==========================================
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
        ValidIssuer = "CloudShop",
        ValidAudience = "CloudShop",
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization(); // ✅ Required

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await DbSeeder.SeedAsync(app);

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ==========================================
// ✅ 2. ENABLE AUTHENTICATION MIDDLEWARE
// ==========================================
app.UseAuthentication(); // 🚨 MUST BE BEFORE UseAuthorization

app.UseAuthorization();

app.MapControllers();

app.Run();