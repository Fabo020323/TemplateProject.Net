using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Infrastructure.Services;
using DConceptos_APK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DConceptos_APK.Infrastructure.Repositories;
using DConceptos_APK.Domain.Repositories;

namespace DConceptos_APK.Infrastructure;

public static class DependencyIngection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //password
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IPasswordService, PasswordService>();

        //BD
        // Base de datos: Registrar ApplicationDbContext como implementación de IApplicationDbContext
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // Configuración de DbContext con Npgsql (PostgreSQL)
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    // Habilitar retry automático en caso de fallas transitorias
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorCodesToAdd: null);

                    // Timeout de comandos (segundos)
                    npgsqlOptions.CommandTimeout(60);

                    // Especificar assembly de migraciones
                    npgsqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                })
        );
        //Auth
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddHttpContextAccessor(); 

        //DateTime (para testing)
        services.AddTransient<IDateTime, DateTimeService>();

        //Email
        services.AddScoped<IEmailService, EmailService>();

        //MinIO
        services.Configure<MinioOptions>(configuration.GetSection("MinioOptions"));
        services.AddScoped<IMinioService, MinioService>();
        services.AddScoped<IFileManagementService, FileManagementService>();

        //Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IPriceConfigurationRepository, PriceConfigurationRepository>();
        services.AddScoped<IRequestQuoteRepository, RequestQuoteRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();

        return services;
    }
}