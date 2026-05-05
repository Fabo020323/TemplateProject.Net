using DConceptos_APK.Application;
using DConceptos_APK.Infrastructure;
using DConceptos_APK.Infrastructure.Persistence;
using DConceptos_APK.WebApi.Extensions;
using DConceptos_APK.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;


// ══════════════════════════════════════════════════════════════════════════════
// CONFIGURACIÓN DEL BUILDER
// ══════════════════════════════════════════════════════════════════════════════
var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────────────────────────
// 1. SERVICIOS DE CAPAS INFERIORES (Domain, Application, Infrastructure)
// ──────────────────────────────────────────────────────────────────────────────
// Estos métodos están definidos en:
// - Application/DependencyInjection.cs → AddApplication()
// - Infrastructure/DependencyInjection.cs → AddInfrastructure()

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ──────────────────────────────────────────────────────────────────────────────
// 2. SERVICIOS DE WEBAPI (usando Extensions para mantener este archivo limpio)
// ──────────────────────────────────────────────────────────────────────────────

// Controllers personalizados (suprime ModelState validation - usamos FluentValidation)
builder.Services.AddCustomControllers();

// Autenticación JWT Bearer
builder.Services.AddJwtAuthentication(builder.Configuration);

// Políticas de autorización por roles
builder.Services.AddAuthorizationPolicies();

// CORS para permitir peticiones desde frontend
builder.Services.AddCorsConfiguration(builder.Configuration);

// Swagger con soporte de autenticación JWT
builder.Services.AddSwaggerWithJwt();

// HttpContextAccessor (necesario para servicios que usan HttpContext)
builder.Services.AddHttpContextAccessor();

// ══════════════════════════════════════════════════════════════════════════════
// CONSTRUCCIÓN DE LA APLICACIÓN
// ══════════════════════════════════════════════════════════════════════════════
var app = builder.Build();

// ──────────────────────────────────────────────────────────────────────────────
// SEED DATA: Aplicar migraciones y datos iniciales
// ──────────────────────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<ApplicationDbContext>();
    
    // ✨ Configuración de auto-migración (estilo Suntravel)
    var autoMigrate = builder.Configuration.GetValue("Database:AutoMigrate", true);
    
    if (autoMigrate)
    {
        try
        {
            // ✅ Validación 1: Verificar migraciones faltantes en el código
            var appliedMigrations = context.Database.GetAppliedMigrations().ToList();
            var availableMigrations = context.Database.GetMigrations().ToList();
            var missingMigrations = appliedMigrations.Except(availableMigrations).ToList();
            
            // ✅ Validación 2: Verificar BD sin historial de migraciones
            var databaseCreator = context.GetService<IRelationalDatabaseCreator>();
            
            if (missingMigrations.Any())
            {
                logger.LogWarning("⚠️ Se omiten migraciones automáticas porque la BD contiene migraciones no presentes en este build: {MissingMigrations}", 
                    string.Join(", ", missingMigrations));
            }
            else if (!appliedMigrations.Any() && databaseCreator.HasTables())
            {
                // 🔥 TEMPORAL: Forzar limpieza y aplicar migraciones
                logger.LogWarning("⚠️ BD tiene tablas sin historial EF. ELIMINANDO TODAS LAS TABLAS...");
                await context.Database.EnsureDeletedAsync();
                logger.LogInformation("✅ Tablas eliminadas. Aplicando migraciones...");
                await context.Database.MigrateAsync();
                logger.LogInformation("✅ Migraciones aplicadas exitosamente");
            }
            else
            {
                // ✅ Validación 3: Aplicar migraciones de forma segura
                logger.LogInformation("🔄 Aplicando migraciones de base de datos...");
                await context.Database.MigrateAsync();
                logger.LogInformation("✅ Migraciones aplicadas exitosamente");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error al aplicar migraciones");
            throw; // Re-lanzar para evitar que la app arranque sin BD
        }
    }
    else
    {
        logger.LogInformation("ℹ️ Auto-migración desactivada. Asegúrate de aplicar migraciones manualmente.");
    }
    
    // Seed de datos iniciales
    try
    {
        var passwordHasher = services.GetRequiredService<IPasswordHasher<User>>();
        await ApplicationDbContextSeed.SeedAsyncSuperAdmin(context, passwordHasher);
        await ApplicationDbContextSeed.SeedAsyncPriceConfiguration(context);
        logger.LogInformation("✅ Datos iniciales cargados");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Error al cargar datos iniciales");
    }
}

// ──────────────────────────────────────────────────────────────────────────────
// CONFIGURACIÓN DEL PIPELINE DE MIDDLEWARE (orden crítico)
// ──────────────────────────────────────────────────────────────────────────────

// Swagger (solo en desarrollo)
app.UseSwaggerConfiguration(app.Environment);

// Pipeline completo:
// 1. Exception Handling
// 2. HTTPS Redirection
// 3. Routing
// 4. CORS
// 5. Authentication
// 6. Authorization
// 7. Endpoints
app.UseApplicationPipeline(app.Environment);

// ══════════════════════════════════════════════════════════════════════════════
// INICIAR LA APLICACIÓN
// ══════════════════════════════════════════════════════════════════════════════
app.Run();
