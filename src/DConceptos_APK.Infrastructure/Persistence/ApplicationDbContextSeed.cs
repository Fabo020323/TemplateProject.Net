namespace DConceptos_APK.Infrastructure.Persistence;

using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Clase para poblar datos iniciales en la base de datos (seed data).
/// </summary>
public static class ApplicationDbContextSeed
{
    /// <summary>
    /// Crea el usuario SuperAdmin si no existe en la base de datos.
    /// </summary>
    public static async Task SeedAsyncSuperAdmin(ApplicationDbContext context, IPasswordHasher<User> passwordHasher)
    {
        // Verificar si ya existe el SuperAdmin
        var superAdminEmail = Email.Create("superadmin@dconceptos.com");
        var superAdminExists = await context.Users
            .AnyAsync(u => u.Email.Value == superAdminEmail.Value);

        if (!superAdminExists)
        {
            // Crear ValueObjects
            var nombreCompleto = NombreCompleto.Create("Super Administrador");
            
            // Crear usuario SuperAdmin
            var superAdmin = User.Create(
                nombreCompleto: nombreCompleto,
                email: superAdminEmail,
                passwordHash: passwordHasher.HashPassword(null!, "SuperAdmin123!"), // ⚠️ Cambiar en producción
                rol: RolUser.SuperAdmin
            );

            context.Users.Add(superAdmin);
            await context.SaveChangesAsync();

            Console.WriteLine("✅ Usuario SuperAdmin creado exitosamente");
            Console.WriteLine($"   Email: {superAdminEmail.Value}");
            Console.WriteLine($"   Password: SuperAdmin123!");
        }
        else
        {
            Console.WriteLine("ℹ️  Usuario SuperAdmin ya existe en la base de datos");
        }
    }
    public static async Task SeedAsyncPriceConfiguration(ApplicationDbContext context)
{
    // 1. Cargar todas las configuraciones existentes (UNA sola consulta)
    var existingConfigs = await context.PriceConfigurations.Select(pc => pc.Name).ToHashSetAsync();

    // 2. Definir todas las configuraciones a crear
    var configurationsToSeed = new List<(string Name, double Price)>
    {
        // === ESPACIOS (Promedios por Topic) ===
        // Áreas Exteriores (OutdoorAreas)
        ("Space_OutdoorAreas_LessThan25", 125.0),
        ("Space_OutdoorAreas_Between25And50", 140.0),
        ("Space_OutdoorAreas_Between50And100", 200.0),
        ("Space_OutdoorAreas_GreaterThan100", 250.0),
        
        // Vivienda (Housing)
        ("Space_Housing_LessThan60", 300.0),
        ("Space_Housing_Between60And80", 350.0),
        ("Space_Housing_Between80And100", 475.0),
        ("Space_Housing_Between100And150", 575.0),
        ("Space_Housing_GreaterThan150", 925.0),
        
        // Gastronomía (Gastronomy)
        ("Space_Gastronomy_LessThan30", 150.0),
        ("Space_Gastronomy_Between30And70", 275.0),
        ("Space_Gastronomy_Between70And100", 475.0),
        ("Space_Gastronomy_GreaterThan100", 900.0),
        
        // Docente (Educational)
        ("Space_Educational_LessThan20", 115.0),
        ("Space_Educational_Between20And60", 160.0),
        ("Space_Educational_Between60And100", 320.0),
        ("Space_Educational_GreaterThan100", 625.0),
        
        // === UBICACIONES (Adicionales) ===
        ("Ubicacion_CentroHabana", 10.0),
        ("Ubicacion_HabanaDelEste", 20.0),
        ("Ubicacion_OesteHabana", 15.0),
        
        // === ESTILOS ARQUITECTÓNICOS (Multiplicadores) ===
        ("Estilo_Colonial", 1.5),
        ("Estilo_Moderno", 1.1),
        ("Estilo_Contemporaneo", 1.3),
        
        // === FASES DEL PROYECTO (Multiplicadores) ===
        ("Fase_Levantamiento", 1.0),
        ("Fase_IdeaConceptual", 1.0),
        ("Fase_ProyectoTecnicoEjecutivo", 1.3),
        ("Fase_PresupuestoDeObra", 1.2),
        ("Fase_AsistenciaTecnica", 1.2),
        
        // === ESPECIALIDADES (Multiplicadores) ===
        ("Especialidad_DisenoInteriores", 1.3),
        ("Especialidad_Arquitectura", 1.0),
        ("Especialidad_IngenieriaCivil", 1.2),
        ("Especialidad_IngenieriaHidraulicaSanitaria", 1.2),
        ("Especialidad_IngenieriaElectrica", 1.3),
        ("Especialidad_Otros", 1.3)
    };

    // 3. Filtrar y crear solo las que no existen
    var newConfigurations = configurationsToSeed
        .Where(config => !existingConfigs.Contains(config.Name))
        .Select(config => PriceConfiguration.Create(config.Name, config.Price))
        .ToList();

    // 4. Agregar en batch si hay configuraciones nuevas
    if (newConfigurations.Any())
    {
        context.PriceConfigurations.AddRange(newConfigurations);
        await context.SaveChangesAsync();
        
        Console.WriteLine($"✅ {newConfigurations.Count} configuraciones de precio creadas");
    }
    else
    {
        Console.WriteLine("ℹ️  Todas las configuraciones de precio ya existen");
    }
}
}
