using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyExpenses.API.Errors;
using MyExpenses.Application.Auth;
using MyExpenses.Application.Categories;
using MyExpenses.Application.Movements;
using MyExpenses.Application.Reports;
using MyExpenses.Application.Services;
using MyExpenses.Domain.Entities;
using MyExpenses.Infrastructure.Persistence;
using MyExpenses.Infrastructure.Services;
using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MyExpenses.Infrastructure.Authentication;

namespace MyExpenses.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);        

        builder.Services.AddControllers();        
        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<MyExpensesDbContext>(options => 
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddScoped<ICategoryService, CategoryService>();
        builder.Services.AddScoped<IMovementService, MovementService>();
        builder.Services.AddScoped<IReportService, ReportService>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        builder.Services.AddOptions<JwtOptions>()
        .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
        .Validate(o => o.Key.Length >= 32, "Jwt:Key debe tener al menos 32 caracteres.")
        .ValidateOnStart();

        builder.Services.AddSingleton<ITokenService, TokenService>();

        var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("Falta la configuración Jwt.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        builder.Services.AddAuthorization();

        var app = builder.Build();

        app.Use(async (context, next) =>
        {
            var stopwatch = Stopwatch.StartNew();

            await next(context);

            app.Logger.LogInformation("{Method} {Path} respondió {StatusCode} en {Elapsed} ms",
                context.Request.Method, 
                context.Request.Path, 
                context.Response.StatusCode,
                stopwatch.Elapsed.TotalMilliseconds);
        });

        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MyExpenses Api v1"));
        }

        app.UseHttpsRedirection();
        
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Logger.LogInformation("Iniciando {Name} en el entorno {Environment}",
            app.Configuration["App:Name"], app.Environment.EnvironmentName);

        app.Run();
    }
}
