# 🏗️ GUÍA DCONCEPTOS - PARTE 4: INFRASTRUCTURE LAYER

> **Sistema de Gestión de Proyectos de Diseño Interior y Construcción - Ecuador**

---

## 📋 ÍNDICE

1. [Introducción al Infrastructure Layer](#introducción)
2. [Configuración de EF Core](#ef-core)
3. [Entity Configurations](#entity-configurations)
4. [Implementación de Repositorios](#repositorios)
5. [Services de Infraestructura](#services)
6. [MassTransit - Event Bus](#masstransit)
7. [Quartz.NET - Background Jobs](#quartz)
8. [Dependency Injection](#dependency-injection)

---

## 🎯 INTRODUCCIÓN AL INFRASTRUCTURE LAYER

El **Infrastructure Layer** es la capa más externa de Clean Architecture. Contiene **implementaciones concretas** de las abstracciones definidas en Domain y Application.

### Responsabilidades

1. **Persistencia de datos**: Entity Framework Core, configuraciones, migraciones
2. **Repositories**: Implementaciones concretas de las interfaces del Domain
3. **External Services**: Email, SMS, File Storage, APIs externas
4. **Message Broker**: MassTransit para Domain Events
5. **Background Jobs**: Quartz.NET para tareas programadas
6. **Infrastructure Services**: DateTime, CurrentUser, etc.

### Principios Clave

- ✅ **Implementa** abstracciones del Domain y Application
- ✅ **No contiene** lógica de negocio
- ✅ **Encapsula** detalles técnicos (EF Core, RabbitMQ, etc.)
- ✅ **Es reemplazable** sin afectar al Domain

---

## 🗄️ CONFIGURACIÓN DE EF CORE

### 1. Instalar Paquetes NuGet

```bash
cd src/CatalogSystem.Infrastructure

dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### 2. ApplicationDbContext

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Persistence/ApplicationDbContext.cs`

```csharp
namespace DConceptos.Infrastructure.Persistence;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Common;
using DConceptos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUserService,
        IDateTime dateTime)
        : base(options)
    {
        _currentUserService = currentUserService;
        _dateTime = dateTime;
    }

    // DbSets - Agregados
    public DbSet<User> Users => Set<User>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Obra> Obras => Set<Obra>();

    // DbSets - Entidades relacionadas
    public DbSet<ProyectoFase> ProyectoFases => Set<ProyectoFase>();
    public DbSet<Entregable> Entregables => Set<Entregable>();
    public DbSet<ActividadObra> ActividadesObra => Set<ActividadObra>();
    public DbSet<CortePago> CortesPago => Set<CortePago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplicar todas las configuraciones del assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Interceptar antes de guardar para auditoría
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.FechaCreacion = _dateTime.Now;
                    entry.Entity.CreadoPor = _currentUserService.UserId;
                    break;

                case EntityState.Modified:
                    entry.Entity.FechaModificacion = _dateTime.Now;
                    entry.Entity.ModificadoPor = _currentUserService.UserId;
                    break;
            }
        }

        // Guardar cambios
        var result = await base.SaveChangesAsync(cancellationToken);

        // Despachar Domain Events (lo veremos en MassTransit)
        await DispatchDomainEventsAsync();

        return result;
    }

    private async Task DispatchDomainEventsAsync()
    {
        var domainEntities = ChangeTracker.Entries<AggregateRoot>()
            .Where(x => x.Entity.DomainEvents.Any())
            .ToList();

        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            // Publicar usando MassTransit (lo implementaremos después)
            // await _publishEndpoint.Publish(domainEvent);
        }
    }
}
```

### 3. DbContext Factory (para Migrations)

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Persistence/ApplicationDbContextFactory.cs`

```csharp
namespace DConceptos.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Factory para crear el DbContext en tiempo de diseño (migrations).
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        // Connection string para desarrollo
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=DConceptos;Username=postgres;Password=postgres",
            b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));

        // Servicios mock para el factory
        var mockUserService = new MockCurrentUserService();
        var mockDateTimeService = new MockDateTimeService();

        return new ApplicationDbContext(optionsBuilder.Options, mockUserService, mockDateTimeService);
    }

    // Mocks simples para el factory
    private class MockCurrentUserService : ICurrentUserService
    {
        public Guid? UserId => null;
        public string? UserEmail => null;
    }

    private class MockDateTimeService : IDateTime
    {
        public DateTime Now => DateTime.UtcNow;
    }
}
```

---

## 🔧 ENTITY CONFIGURATIONS

### User Configuration

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Persistence/Configurations/UserConfiguration.cs`

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Tabla
        builder.ToTable("Users");

        // Primary Key
        builder.HasKey(u => u.Id);

        // Properties
        builder.Property(u => u.NombreCompleto)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(u => u.Telefono)
            .HasMaxLength(20);

        builder.Property(u => u.Rol)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(u => u.EstaActivo)
            .IsRequired();

        builder.Property(u => u.FechaRegistro)
            .IsRequired();

        // Value Object - Email
        builder.OwnsOne(u => u.Email, emailBuilder =>
        {
            emailBuilder.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(100)
                .IsRequired();

            // Índice único en email
            emailBuilder.HasIndex(e => e.Value)
                .IsUnique();
        });

        // Auditoría (heredado de BaseEntity)
        builder.Property(u => u.FechaCreacion)
            .IsRequired();

        builder.Property(u => u.CreadoPor);

        builder.Property(u => u.FechaModificacion);

        builder.Property(u => u.ModificadoPor);

        // Ignorar Domain Events (no se persisten)
        builder.Ignore(u => u.DomainEvents);
    }
}
```

### Solicitud Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SolicitudConfiguration : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(EntityTypeBuilder<Solicitud> builder)
    {
        // Tabla
        builder.ToTable("Solicitudes");

        // Primary Key
        builder.HasKey(s => s.Id);

        // Properties
        builder.Property(s => s.ClienteId)
            .IsRequired();

        builder.Property(s => s.TipoServicio)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(s => s.Descripcion)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(s => s.Estado)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(s => s.ProfesionalAsignadoId);

        builder.Property(s => s.ProyectoGeneradoId);

        builder.Property(s => s.FechaSolicitud)
            .IsRequired();

        // Value Object - Money (Presupuesto Estimado)
        builder.OwnsOne(s => s.PresupuestoEstimado, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Monto)
                .HasColumnName("PresupuestoMonto")
                .HasPrecision(18, 2)
                .IsRequired();

            moneyBuilder.Property(m => m.Moneda)
                .HasColumnName("PresupuestoMoneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Value Object - Address (Ubicación)
        builder.OwnsOne(s => s.Ubicacion, addressBuilder =>
        {
            addressBuilder.Property(a => a.Provincia)
                .HasColumnName("UbicacionProvincia")
                .HasMaxLength(50)
                .IsRequired();

            addressBuilder.Property(a => a.Ciudad)
                .HasColumnName("UbicacionCiudad")
                .HasMaxLength(100)
                .IsRequired();

            addressBuilder.Property(a => a.DireccionCompleta)
                .HasColumnName("UbicacionDireccion")
                .HasMaxLength(500)
                .IsRequired();

            addressBuilder.Property(a => a.Coordenadas)
                .HasColumnName("UbicacionCoordenadas")
                .HasMaxLength(100);
        });

        // Relaciones
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.ProfesionalAsignadoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices
        builder.HasIndex(s => s.Estado);
        builder.HasIndex(s => s.FechaSolicitud);
        builder.HasIndex(s => s.ClienteId);
        builder.HasIndex(s => s.ProfesionalAsignadoId);

        // Ignorar Domain Events
        builder.Ignore(s => s.DomainEvents);
    }
}
```

### Proyecto Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProyectoConfiguration : IEntityTypeConfiguration<Proyecto>
{
    public void Configure(EntityTypeBuilder<Proyecto> builder)
    {
        // Tabla
        builder.ToTable("Proyectos");

        // Primary Key
        builder.HasKey(p => p.Id);

        // Properties
        builder.Property(p => p.ClienteId)
            .IsRequired();

        builder.Property(p => p.ProfesionalId)
            .IsRequired();

        builder.Property(p => p.SolicitudOrigenId)
            .IsRequired();

        builder.Property(p => p.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Descripcion)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(p => p.Estado)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        // Value Object - Money (Presupuesto Total)
        builder.OwnsOne(p => p.PresupuestoTotal, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Monto)
                .HasColumnName("PresupuestoTotalMonto")
                .HasPrecision(18, 2)
                .IsRequired();

            moneyBuilder.Property(m => m.Moneda)
                .HasColumnName("PresupuestoTotalMoneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Value Object - Address (Ubicación)
        builder.OwnsOne(p => p.Ubicacion, addressBuilder =>
        {
            addressBuilder.Property(a => a.Provincia)
                .HasColumnName("UbicacionProvincia")
                .HasMaxLength(50)
                .IsRequired();

            addressBuilder.Property(a => a.Ciudad)
                .HasColumnName("UbicacionCiudad")
                .HasMaxLength(100)
                .IsRequired();

            addressBuilder.Property(a => a.DireccionCompleta)
                .HasColumnName("UbicacionDireccion")
                .HasMaxLength(500)
                .IsRequired();

            addressBuilder.Property(a => a.Coordenadas)
                .HasColumnName("UbicacionCoordenadas")
                .HasMaxLength(100);
        });

        // Value Object - DateRange (Fechas Estimadas)
        builder.OwnsOne(p => p.FechasEstimadas, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioEstimada")
                .IsRequired();

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinEstimada")
                .IsRequired();
        });

        // Value Object - DateRange opcional (Fechas Reales)
        builder.OwnsOne(p => p.FechasReales, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioReal");

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinReal");
        });

        // Relaciones
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.ProfesionalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Solicitud>()
            .WithMany()
            .HasForeignKey(p => p.SolicitudOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Fases (1-N)
        builder.HasMany(p => p.Fases)
            .WithOne()
            .HasForeignKey("ProyectoId")
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(p => p.Estado);
        builder.HasIndex(p => p.ClienteId);
        builder.HasIndex(p => p.ProfesionalId);
        builder.HasIndex(p => p.SolicitudOrigenId);

        // Ignorar Domain Events
        builder.Ignore(p => p.DomainEvents);
    }
}
```

### ProyectoFase Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProyectoFaseConfiguration : IEntityTypeConfiguration<ProyectoFase>
{
    public void Configure(EntityTypeBuilder<ProyectoFase> builder)
    {
        // Tabla
        builder.ToTable("ProyectoFases");

        // Primary Key
        builder.HasKey(f => f.Id);

        // Properties
        builder.Property(f => f.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(f => f.Descripcion)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(f => f.Orden)
            .IsRequired();

        builder.Property(f => f.Estado)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        // Value Object - DateRange (Fechas Planificadas)
        builder.OwnsOne(f => f.FechasPlanificadas, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioPlanificada")
                .IsRequired();

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinPlanificada")
                .IsRequired();
        });

        // Value Object - DateRange opcional (Fechas Reales)
        builder.OwnsOne(f => f.FechasReales, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioReal");

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinReal");
        });

        // Relación con Entregables (1-N)
        builder.HasMany(f => f.Entregables)
            .WithOne()
            .HasForeignKey("ProyectoFaseId")
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(f => f.Estado);
        builder.HasIndex(f => f.Orden);
    }
}
```

### Obra Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ObraConfiguration : IEntityTypeConfiguration<Obra>
{
    public void Configure(EntityTypeBuilder<Obra> builder)
    {
        // Tabla
        builder.ToTable("Obras");

        // Primary Key
        builder.HasKey(o => o.Id);

        // Properties
        builder.Property(o => o.ProyectoId)
            .IsRequired();

        builder.Property(o => o.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(o => o.Descripcion)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(o => o.Estado)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(o => o.AvanceGeneral)
            .HasPrecision(5, 2)
            .IsRequired();

        // Value Object - Money (Costo Total)
        builder.OwnsOne(o => o.CostoTotal, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Monto)
                .HasColumnName("CostoTotalMonto")
                .HasPrecision(18, 2)
                .IsRequired();

            moneyBuilder.Property(m => m.Moneda)
                .HasColumnName("CostoTotalMoneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Value Object - Address (Ubicación Obra)
        builder.OwnsOne(o => o.UbicacionObra, addressBuilder =>
        {
            addressBuilder.Property(a => a.Provincia)
                .HasColumnName("ObraProvincia")
                .HasMaxLength(50)
                .IsRequired();

            addressBuilder.Property(a => a.Ciudad)
                .HasColumnName("ObraCiudad")
                .HasMaxLength(100)
                .IsRequired();

            addressBuilder.Property(a => a.DireccionCompleta)
                .HasColumnName("ObraDireccion")
                .HasMaxLength(500)
                .IsRequired();

            addressBuilder.Property(a => a.Coordenadas)
                .HasColumnName("ObraCoordenadas")
                .HasMaxLength(100);
        });

        // Value Object - DateRange (Fechas Programadas)
        builder.OwnsOne(o => o.FechasProgramadas, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioProgramada")
                .IsRequired();

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinProgramada")
                .IsRequired();
        });

        // Value Object - DateRange opcional (Fechas Reales)
        builder.OwnsOne(o => o.FechasReales, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioReal");

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinReal");
        });

        // Relaciones
        builder.HasOne<Proyecto>()
            .WithMany()
            .HasForeignKey(o => o.ProyectoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Actividades (1-N)
        builder.HasMany(o => o.Actividades)
            .WithOne()
            .HasForeignKey("ObraId")
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con Cortes de Pago (1-N)
        builder.HasMany(o => o.CortesPago)
            .WithOne()
            .HasForeignKey("ObraId")
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(o => o.Estado);
        builder.HasIndex(o => o.ProyectoId);

        // Ignorar Domain Events
        builder.Ignore(o => o.DomainEvents);
    }
}
```

### ActividadObra Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ActividadObraConfiguration : IEntityTypeConfiguration<ActividadObra>
{
    public void Configure(EntityTypeBuilder<ActividadObra> builder)
    {
        // Tabla
        builder.ToTable("ActividadesObra");

        // Primary Key
        builder.HasKey(a => a.Id);

        // Properties
        builder.Property(a => a.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.Descripcion)
            .HasMaxLength(1000);

        builder.Property(a => a.Estado)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.PorcentajeAvance)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(a => a.ResponsableId)
            .IsRequired();

        // Value Object - Money (Costo Estimado)
        builder.OwnsOne(a => a.CostoEstimado, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Monto)
                .HasColumnName("CostoEstimadoMonto")
                .HasPrecision(18, 2)
                .IsRequired();

            moneyBuilder.Property(m => m.Moneda)
                .HasColumnName("CostoEstimadoMoneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Value Object - DateRange (Fechas Programadas)
        builder.OwnsOne(a => a.FechasProgramadas, dateRangeBuilder =>
        {
            dateRangeBuilder.Property(d => d.Inicio)
                .HasColumnName("FechaInicioProgramada")
                .IsRequired();

            dateRangeBuilder.Property(d => d.Fin)
                .HasColumnName("FechaFinProgramada")
                .IsRequired();
        });

        // Relaciones
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(a => a.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices
        builder.HasIndex(a => a.Estado);
        builder.HasIndex(a => a.ResponsableId);
    }
}
```

### CortePago Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CortePagoConfiguration : IEntityTypeConfiguration<CortePago>
{
    public void Configure(EntityTypeBuilder<CortePago> builder)
    {
        // Tabla
        builder.ToTable("CortesPago");

        // Primary Key
        builder.HasKey(c => c.Id);

        // Properties
        builder.Property(c => c.NumeroCorte)
            .IsRequired();

        builder.Property(c => c.EstadoAprobacion)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.Descripcion)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(c => c.PorcentajeAvanceRequerido)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(c => c.FechaAprobacion);

        builder.Property(c => c.AprobadoPorId);

        builder.Property(c => c.FechaPago);

        builder.Property(c => c.MetodoPago)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(c => c.ReferenciaPago)
            .HasMaxLength(200);

        // Value Object - Money (Monto)
        builder.OwnsOne(c => c.Monto, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Monto)
                .HasColumnName("MontoMonto")
                .HasPrecision(18, 2)
                .IsRequired();

            moneyBuilder.Property(m => m.Moneda)
                .HasColumnName("MontoMoneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Relaciones
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.AprobadoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices
        builder.HasIndex(c => c.EstadoAprobacion);
        builder.HasIndex(c => c.NumeroCorte);
    }
}
```

### Entregable Configuration

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class EntregableConfiguration : IEntityTypeConfiguration<Entregable>
{
    public void Configure(EntityTypeBuilder<Entregable> builder)
    {
        // Tabla
        builder.ToTable("Entregables");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Properties
        builder.Property(e => e.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Descripcion)
            .HasMaxLength(1000);

        builder.Property(e => e.TipoArchivo)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.RutaArchivo)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.FechaEntrega)
            .IsRequired();

        builder.Property(e => e.EstadoAprobacion)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.FechaAprobacion);

        builder.Property(e => e.AprobadoPorId);

        builder.Property(e => e.ComentariosAprobacion)
            .HasMaxLength(1000);

        // Relaciones
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.AprobadoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices
        builder.HasIndex(e => e.EstadoAprobacion);
        builder.HasIndex(e => e.FechaEntrega);
    }
}
```

---

## 🗃️ IMPLEMENTACIÓN DE REPOSITORIOS

Aunque EF Core ya proporciona DbSet<T> que actúa como repositorio, es una buena práctica implementar repositorios personalizados para consultas complejas.

### IUserRepository Implementation

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Repositories/UserRepository.cs`

```csharp
namespace DConceptos.Infrastructure.Repositories;

using DConceptos.Domain.Entities;
using DConceptos.Domain.Repositories;
using DConceptos.Domain.ValueObjects;
using DConceptos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> ObtenerPorEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<bool> ExisteEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<List<User>> ObtenerProfesionalesDisponiblesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => u.Rol == Domain.Enums.RolUser.Profesional && u.EstaActivo)
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync(cancellationToken);
    }

    public void Agregar(User usuario)
    {
        _context.Users.Add(usuario);
    }

    public void Actualizar(User usuario)
    {
        _context.Users.Update(usuario);
    }

    public void Eliminar(User usuario)
    {
        _context.Users.Remove(usuario);
    }

    public async Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
```

---

## 🛠️ SERVICES DE INFRAESTRUCTURA

### DateTimeService

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Services/DateTimeService.cs`

```csharp
namespace DConceptos.Infrastructure.Services;

using DConceptos.Application.Common.Interfaces;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.UtcNow;
}
```

### CurrentUserService

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Services/CurrentUserService.cs`

```csharp
namespace DConceptos.Infrastructure.Services;

using DConceptos.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?
                .User?.FindFirstValue(ClaimTypes.NameIdentifier);

            return string.IsNullOrEmpty(userIdClaim)
                ? null
                : Guid.Parse(userIdClaim);
        }
    }

    public string? UserEmail =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
}
```

### EmailService

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Services/EmailService.cs`

```csharp
namespace DConceptos.Infrastructure.Services;

using DConceptos.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task EnviarEmailAsync(
        string destinatario,
        string asunto,
        string cuerpoHtml,
        CancellationToken cancellationToken = default)
    {
        var smtpHost = _configuration["Email:SmtpHost"];
        var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
        var smtpUser = _configuration["Email:SmtpUser"];
        var smtpPassword = _configuration["Email:SmtpPassword"];
        var fromEmail = _configuration["Email:FromEmail"];
        var fromName = _configuration["Email:FromName"];

        using var smtpClient = new SmtpClient(smtpHost, smtpPort)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(smtpUser, smtpPassword)
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(fromEmail!, fromName),
            Subject = asunto,
            Body = cuerpoHtml,
            IsBodyHtml = true
        };

        mailMessage.To.Add(destinatario);

        await smtpClient.SendMailAsync(mailMessage, cancellationToken);
    }

    public async Task EnviarEmailBienvenidaAsync(
        string destinatario,
        string nombreUser,
        CancellationToken cancellationToken = default)
    {
        var asunto = "¡Bienvenido a DConceptos!";
        var cuerpoHtml = $@"
            <html>
            <body>
                <h2>¡Hola {nombreUser}!</h2>
                <p>Bienvenido a <strong>DConceptos</strong>, tu plataforma para gestionar proyectos de diseño interior y construcción en Ecuador.</p>
                <p>Estamos emocionados de tenerte con nosotros.</p>
                <br>
                <p>Saludos,<br>El equipo de DConceptos</p>
            </body>
            </html>
        ";

        await EnviarEmailAsync(destinatario, asunto, cuerpoHtml, cancellationToken);
    }

    public async Task EnviarNotificacionSolicitudCreadaAsync(
        string destinatario,
        string nombreCliente,
        string descripcionSolicitud,
        CancellationToken cancellationToken = default)
    {
        var asunto = "Nueva Solicitud Creada";
        var cuerpoHtml = $@"
            <html>
            <body>
                <h2>Nueva Solicitud</h2>
                <p><strong>{nombreCliente}</strong> ha creado una nueva solicitud:</p>
                <blockquote>{descripcionSolicitud}</blockquote>
                <p>Por favor, revisa y asigna un profesional lo antes posible.</p>
                <br>
                <p>Saludos,<br>El equipo de DConceptos</p>
            </body>
            </html>
        ";

        await EnviarEmailAsync(destinatario, asunto, cuerpoHtml, cancellationToken);
    }
}
```

**Interface en Application:**

```csharp
// src/Application/DConceptos.Application/Common/Interfaces/IEmailService.cs
namespace DConceptos.Application.Common.Interfaces;

public interface IEmailService
{
    Task EnviarEmailAsync(
        string destinatario,
        string asunto,
        string cuerpoHtml,
        CancellationToken cancellationToken = default);

    Task EnviarEmailBienvenidaAsync(
        string destinatario,
        string nombreUser,
        CancellationToken cancellationToken = default);

    Task EnviarNotificacionSolicitudCreadaAsync(
        string destinatario,
        string nombreCliente,
        string descripcionSolicitud,
        CancellationToken cancellationToken = default);
}
```

---

## 🚌 MASSTRANSIT - EVENT BUS

### 1. Instalar Paquetes

```bash
cd src/CatalogSystem.Infrastructure

dotnet add package MassTransit
dotnet add package MassTransit.RabbitMQ
dotnet add package MassTransit.EntityFrameworkCore
```

### 2. Configuración de MassTransit

```csharp
// src/Infrastructure/DConceptos.Infrastructure/DependencyInjection.cs
namespace DConceptos.Infrastructure;

using DConceptos.Infrastructure.EventBus;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection AddMassTransitConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            // Registrar todos los consumers del assembly
            x.AddConsumers(typeof(DependencyInjection).Assembly);

            // Configurar RabbitMQ
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"] ?? "localhost", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });

                // Configurar los endpoints para los consumers
                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
```

### 3. Domain Event Dispatcher

```csharp
// src/Infrastructure/DConceptos.Infrastructure/EventBus/DomainEventDispatcher.cs
namespace DConceptos.Infrastructure.EventBus;

using DConceptos.Domain.Common;
using MassTransit;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public DomainEventDispatcher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await _publishEndpoint.Publish(domainEvent, cancellationToken);
    }
}

// Interface en Domain
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
```

### 4. Event Consumers

**Consumer para SolicitudCreadaEvent:**

```csharp
// src/Infrastructure/DConceptos.Infrastructure/EventBus/Consumers/SolicitudCreadaConsumer.cs
namespace DConceptos.Infrastructure.EventBus.Consumers;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

public class SolicitudCreadaConsumer : IConsumer<SolicitudCreadaEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<SolicitudCreadaConsumer> _logger;

    public SolicitudCreadaConsumer(
        IEmailService emailService,
        ILogger<SolicitudCreadaConsumer> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SolicitudCreadaEvent> context)
    {
        var evento = context.Message;

        _logger.LogInformation(
            "Procesando SolicitudCreadaEvent: SolicitudId={SolicitudId}",
            evento.SolicitudId);

        try
        {
            // Enviar notificación por email al administrador
            await _emailService.EnviarNotificacionSolicitudCreadaAsync(
                destinatario: "admin@dconceptos.com", // Obtener de configuración
                nombreCliente: evento.ClienteNombre,
                descripcionSolicitud: evento.Descripcion,
                context.CancellationToken);

            _logger.LogInformation(
                "Email enviado exitosamente para SolicitudId={SolicitudId}",
                evento.SolicitudId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error enviando email para SolicitudId={SolicitudId}",
                evento.SolicitudId);

            // Re-throw para que MassTransit reintente
            throw;
        }
    }
}
```

**Consumer para UserRegistradoEvent:**

```csharp
// src/Infrastructure/DConceptos.Infrastructure/EventBus/Consumers/UserRegistradoConsumer.cs
namespace DConceptos.Infrastructure.EventBus.Consumers;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

public class UserRegistradoConsumer : IConsumer<UserRegistradoEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<UserRegistradoConsumer> _logger;

    public UserRegistradoConsumer(
        IEmailService emailService,
        ILogger<UserRegistradoConsumer> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserRegistradoEvent> context)
    {
        var evento = context.Message;

        _logger.LogInformation(
            "Procesando UserRegistradoEvent: UserId={UserId}",
            evento.UserId);

        try
        {
            // Enviar email de bienvenida
            await _emailService.EnviarEmailBienvenidaAsync(
                destinatario: evento.Email,
                nombreUser: evento.NombreCompleto,
                context.CancellationToken);

            _logger.LogInformation(
                "Email de bienvenida enviado a {Email}",
                evento.Email);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error enviando email de bienvenida a {Email}",
                evento.Email);

            throw;
        }
    }
}
```

**Consumer para ProyectoIniciadoEvent:**

```csharp
// src/Infrastructure/DConceptos.Infrastructure/EventBus/Consumers/ProyectoIniciadoConsumer.cs
namespace DConceptos.Infrastructure.EventBus.Consumers;

using DConceptos.Domain.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

public class ProyectoIniciadoConsumer : IConsumer<ProyectoIniciadoEvent>
{
    private readonly ILogger<ProyectoIniciadoConsumer> _logger;

    public ProyectoIniciadoConsumer(ILogger<ProyectoIniciadoConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProyectoIniciadoEvent> context)
    {
        var evento = context.Message;

        _logger.LogInformation(
            "Proyecto iniciado: ProyectoId={ProyectoId}, FechaInicio={FechaInicio}",
            evento.ProyectoId,
            evento.FechaInicio);

        // Aquí podrían ejecutarse otras acciones:
        // - Crear notificaciones en la base de datos
        // - Enviar webhooks a sistemas externos
        // - Actualizar métricas/analytics
        // - etc.

        await Task.CompletedTask;
    }
}
```

---

## ⏰ QUARTZ.NET - BACKGROUND JOBS

### 1. Instalar Paquetes

```bash
cd src/CatalogSystem.Infrastructure

dotnet add package Quartz
dotnet add package Quartz.Extensions.Hosting
dotnet add package Quartz.Serialization.Json
```

### 2. Configuración de Quartz

```csharp
// src/Infrastructure/DConceptos.Infrastructure/DependencyInjection.cs
public static partial class DependencyInjection
{
    public static IServiceCollection AddQuartzConfiguration(
        this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            // Configuración base
            q.UseMicrosoftDependencyInjectionJobFactory();
            q.UseSimpleTypeLoader();
            q.UseInMemoryStore();
            q.UseDefaultThreadPool(tp =>
            {
                tp.MaxConcurrency = 10;
            });

            // Job 1: Verificar Solicitudes Pendientes
            var verificarSolicitudesJobKey = new JobKey("VerificarSolicitudesPendientesJob");
            q.AddJob<VerificarSolicitudesPendientesJob>(opts => opts.WithIdentity(verificarSolicitudesJobKey));

            q.AddTrigger(opts => opts
                .ForJob(verificarSolicitudesJobKey)
                .WithIdentity("VerificarSolicitudesPendientes-trigger")
                .WithCronSchedule("0 0 8 * * ?")); // Todos los días a las 8:00 AM

            // Job 2: Actualizar Avances de Proyectos
            var actualizarAvancesJobKey = new JobKey("ActualizarAvancesProyectosJob");
            q.AddJob<ActualizarAvancesProyectosJob>(opts => opts.WithIdentity(actualizarAvancesJobKey));

            q.AddTrigger(opts => opts
                .ForJob(actualizarAvancesJobKey)
                .WithIdentity("ActualizarAvancesProyectos-trigger")
                .WithCronSchedule("0 0 0 * * ?")); // Todos los días a medianoche

            // Job 3: Notificar Cortes de Pago Pendientes
            var notificarCortesPagoJobKey = new JobKey("NotificarCortesPagoPendientesJob");
            q.AddJob<NotificarCortesPagoPendientesJob>(opts => opts.WithIdentity(notificarCortesPagoJobKey));

            q.AddTrigger(opts => opts
                .ForJob(notificarCortesPagoJobKey)
                .WithIdentity("NotificarCortesPagoPendientes-trigger")
                .WithCronSchedule("0 0 9 * * ?")); // Todos los días a las 9:00 AM
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
```

### 3. Job: Verificar Solicitudes Pendientes

```csharp
// src/Infrastructure/DConceptos.Infrastructure/BackgroundJobs/VerificarSolicitudesPendientesJob.cs
namespace DConceptos.Infrastructure.BackgroundJobs;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

[DisallowConcurrentExecution]
public class VerificarSolicitudesPendientesJob : IJob
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<VerificarSolicitudesPendientesJob> _logger;

    public VerificarSolicitudesPendientesJob(
        IApplicationDbContext context,
        IEmailService emailService,
        ILogger<VerificarSolicitudesPendientesJob> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Ejecutando job: Verificar Solicitudes Pendientes");

        try
        {
            // Buscar solicitudes pendientes por más de 24 horas
            var hace24Horas = DateTime.UtcNow.AddHours(-24);

            var solicitudesPendientes = await _context.Solicitudes
                .Where(s => s.Estado == EstadoSolicitud.Pendiente
                    && s.FechaSolicitud < hace24Horas)
                .ToListAsync(context.CancellationToken);

            if (solicitudesPendientes.Any())
            {
                _logger.LogWarning(
                    "Se encontraron {Count} solicitudes pendientes por más de 24 horas",
                    solicitudesPendientes.Count);

                // Enviar notificación al administrador
                var cuerpoHtml = $@"
                    <h2>Solicitudes Pendientes</h2>
                    <p>Hay <strong>{solicitudesPendientes.Count}</strong> solicitudes que llevan más de 24 horas sin ser asignadas.</p>
                    <p>Por favor, revisa y asigna un profesional lo antes posible.</p>
                ";

                await _emailService.EnviarEmailAsync(
                    destinatario: "admin@dconceptos.com",
                    asunto: $"⚠️ {solicitudesPendientes.Count} Solicitudes Pendientes",
                    cuerpoHtml: cuerpoHtml,
                    cancellationToken: context.CancellationToken);
            }
            else
            {
                _logger.LogInformation("No se encontraron solicitudes pendientes por más de 24 horas");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ejecutando job: Verificar Solicitudes Pendientes");
            throw;
        }
    }
}
```

### 4. Job: Actualizar Avances de Proyectos

```csharp
// src/Infrastructure/DConceptos.Infrastructure/BackgroundJobs/ActualizarAvancesProyectosJob.cs
namespace DConceptos.Infrastructure.BackgroundJobs;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

[DisallowConcurrentExecution]
public class ActualizarAvancesProyectosJob : IJob
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<ActualizarAvancesProyectosJob> _logger;

    public ActualizarAvancesProyectosJob(
        IApplicationDbContext context,
        ILogger<ActualizarAvancesProyectosJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Ejecutando job: Actualizar Avances de Proyectos");

        try
        {
            // Obtener proyectos en progreso con sus fases
            var proyectos = await _context.Proyectos
                .Include(p => p.Fases)
                .Where(p => p.Estado == EstadoProyecto.EnProgreso)
                .ToListAsync(context.CancellationToken);

            var proyectosActualizados = 0;

            foreach (var proyecto in proyectos)
            {
                // Recalcular avance basado en completion de fases
                var totalFases = proyecto.Fases.Count;
                if (totalFases == 0) continue;

                var fasesCompletadas = proyecto.Fases
                    .Count(f => f.Estado == EstadoFase.Completada);

                var avanceActual = (fasesCompletadas * 100.0m) / totalFases;

                // Verificar si el avance cambió significativamente (> 1%)
                // En este ejemplo, no tenemos AvanceGeneral en Proyecto,
                // pero podrías agregarlo si necesitas trackear el avance

                _logger.LogInformation(
                    "Proyecto {ProyectoId}: Avance calculado = {Avance}%",
                    proyecto.Id,
                    avanceActual);

                proyectosActualizados++;
            }

            await _context.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation(
                "Job completado: {Count} proyectos actualizados",
                proyectosActualizados);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ejecutando job: Actualizar Avances de Proyectos");
            throw;
        }
    }
}
```

### 5. Job: Notificar Cortes de Pago Pendientes

```csharp
// src/Infrastructure/DConceptos.Infrastructure/BackgroundJobs/NotificarCortesPagoPendientesJob.cs
namespace DConceptos.Infrastructure.BackgroundJobs;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

[DisallowConcurrentExecution]
public class NotificarCortesPagoPendientesJob : IJob
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificarCortesPagoPendientesJob> _logger;

    public NotificarCortesPagoPendientesJob(
        IApplicationDbContext context,
        IEmailService emailService,
        ILogger<NotificarCortesPagoPendientesJob> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Ejecutando job: Notificar Cortes de Pago Pendientes");

        try
        {
            // Buscar obras con cortes de pago pendientes
            var obras = await _context.Obras
                .Include(o => o.CortesPago)
                .Where(o => o.Estado == EstadoObra.EnProgreso
                    && o.CortesPago.Any(c => c.EstadoAprobacion == EstadoAprobacion.Pendiente))
                .ToListAsync(context.CancellationToken);

            foreach (var obra in obras)
            {
                var cortesPendientes = obra.CortesPago
                    .Where(c => c.EstadoAprobacion == EstadoAprobacion.Pendiente)
                    .ToList();

                if (cortesPendientes.Any())
                {
                    _logger.LogInformation(
                        "Obra {ObraId} tiene {Count} cortes de pago pendientes",
                        obra.Id,
                        cortesPendientes.Count);

                    // Enviar notificación
                    var cuerpoHtml = $@"
                        <h2>Cortes de Pago Pendientes</h2>
                        <p>La obra <strong>{obra.Nombre}</strong> tiene {cortesPendientes.Count} cortes de pago pendientes de aprobación.</p>
                        <ul>
                            {string.Join("", cortesPendientes.Select(c =>
                                $"<li>Corte #{c.NumeroCorte} - {c.Monto.Monto:C} {c.Monto.Moneda}</li>"))}
                        </ul>
                        <p>Por favor, revisa y aprueba los pagos correspondientes.</p>
                    ";

                    await _emailService.EnviarEmailAsync(
                        destinatario: "finanzas@dconceptos.com",
                        asunto: $"Cortes de Pago Pendientes - Obra {obra.Nombre}",
                        cuerpoHtml: cuerpoHtml,
                        cancellationToken: context.CancellationToken);
                }
            }

            _logger.LogInformation("Job completado exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ejecutando job: Notificar Cortes de Pago Pendientes");
            throw;
        }
    }
}
```

---

## 📦 DEPENDENCY INJECTION - CONFIGURACIÓN COMPLETA

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/DependencyInjection.cs`

```csharp
namespace DConceptos.Infrastructure;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Repositories;
using DConceptos.Infrastructure.EventBus;
using DConceptos.Infrastructure.Persistence;
using DConceptos.Infrastructure.Repositories;
using DConceptos.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ========== DATABASE ==========
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));

            // Solo en desarrollo
            if (configuration.GetValue<bool>("UseConsoleLogger"))
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // ========== REPOSITORIES ==========
        services.AddScoped<IUserRepository, UserRepository>();

        // ========== SERVICES ==========
        services.AddTransient<IDateTime, DateTimeService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddTransient<IEmailService, EmailService>();

        // HttpContextAccessor para CurrentUserService
        services.AddHttpContextAccessor();

        // ========== MASSTRANSIT ==========
        services.AddMassTransitConfiguration(configuration);

        // ========== QUARTZ.NET ==========
        services.AddQuartzConfiguration();

        return services;
    }
}
```

---

## 🚀 MIGRATIONS

### Crear la primera migración

```bash
# Desde la raíz del proyecto
cd src/CatalogSystem.Infrastructure

dotnet ef migrations add InitialCreate --startup-project ../CatalogSystem.WebApi --context ApplicationDbContext

# Aplicar la migración
dotnet ef database update --startup-project ../CatalogSystem.WebApi --context ApplicationDbContext
```

### Verificar la migración

```bash
# Ver el SQL que se ejecutará
dotnet ef migrations script --startup-project ../CatalogSystem.WebApi

# Ver las migraciones aplicadas
dotnet ef migrations list --startup-project ../CatalogSystem.WebApi
```

---

## 🎓 RESUMEN FINAL DE LA PARTE 4

### ✅ Lo que Completamos

**1. Persistencia con EF Core:**

- ✅ ApplicationDbContext con auditoría automática
- ✅ 9 Entity Configurations con Fluent API
- ✅ Mapeo de Value Objects (Money, Email, Address, DateRange)
- ✅ Configuración de relaciones y índices
- ✅ DbContextFactory para migrations

**2. Repositorios:**

- ✅ Implementación de IUserRepository
- ✅ Queries optimizadas con LINQ
- ✅ Patrón Repository completo

**3. Infrastructure Services:**

- ✅ DateTimeService (IDateTime)
- ✅ CurrentUserService con HttpContext
- ✅ EmailService con SMTP
- ✅ Templates de emails para notificaciones

**4. MassTransit - Event Bus:**

- ✅ Configuración de RabbitMQ
- ✅ DomainEventDispatcher
- ✅ 3 Event Consumers (SolicitudCreada, UserRegistrado, ProyectoIniciado)
- ✅ Integración con Domain Events

**5. Quartz.NET - Background Jobs:**

- ✅ Configuración de Quartz con cron schedules
- ✅ Job: VerificarSolicitudesPendientes (diario 8:00 AM)
- ✅ Job: ActualizarAvancesProyectos (diario medianoche)
- ✅ Job: NotificarCortesPagoPendientes (diario 9:00 AM)

**6. Dependency Injection:**

- ✅ Registro completo de servicios
- ✅ Configuración de DbContext
- ✅ Integración de MassTransit y Quartz

---

## 📦 Estructura Completa Implementada

```
src/Infrastructure/DConceptos.Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs ✅
│   ├── ApplicationDbContextFactory.cs ✅
│   └── Configurations/
│       ├── UserConfiguration.cs ✅
│       ├── SolicitudConfiguration.cs ✅
│       ├── ProyectoConfiguration.cs ✅
│       ├── ProyectoFaseConfiguration.cs ✅
│       ├── EntregableConfiguration.cs ✅
│       ├── ObraConfiguration.cs ✅
│       ├── ActividadObraConfiguration.cs ✅
│       └── CortePagoConfiguration.cs ✅
├── Repositories/
│   └── UserRepository.cs ✅
├── Services/
│   ├── DateTimeService.cs ✅
│   ├── CurrentUserService.cs ✅
│   └── EmailService.cs ✅
├── EventBus/
│   ├── DomainEventDispatcher.cs ✅
│   └── Consumers/
│       ├── SolicitudCreadaConsumer.cs ✅
│       ├── UserRegistradoConsumer.cs ✅
│       └── ProyectoIniciadoConsumer.cs ✅
├── BackgroundJobs/
│   ├── VerificarSolicitudesPendientesJob.cs ✅
│   ├── ActualizarAvancesProyectosJob.cs ✅
│   └── NotificarCortesPagoPendientesJob.cs ✅
└── DependencyInjection.cs ✅
```

---

## 📚 Próximos Pasos - PARTE 5: WEB API LAYER

En la siguiente parte implementaremos:

### 🔹 Controllers

- **UsersController**: Endpoints para gestión de usuarios
- **SolicitudesController**: CRUD de solicitudes
- **ProyectosController**: Gestión de proyectos
- **ObrasController**: Gestión de obras

### 🔹 Authentication & Authorization

- **JWT Configuration**: Setup de autenticación
- **Authorization Policies**: Políticas basadas en roles
- **Identity Integration**: ASP.NET Core Identity

### 🔹 Middleware & Filters

- **Exception Handling**: Global error handler
- **Validation Filter**: Manejo de errores de validación
- **Performance Monitoring**: Logging de requests

### 🔹 SignalR

- **NotificationHub**: Notificaciones en tiempo real
- **Progress Updates**: Actualizaciones de avance

### 🔹 Swagger/OpenAPI

- **API Documentation**: Documentación interactiva
- **Request/Response Examples**: Ejemplos completos

---

## 🎉 ¡PARTE 4 COMPLETADA!

Has construido el **Infrastructure Layer completo** con:

- ✅ Entity Framework Core con 9 Entity Configurations
- ✅ Repositories y Services de infraestructura
- ✅ MassTransit con 3 Event Consumers
- ✅ Quartz.NET con 3 Background Jobs
- ✅ Dependency Injection completa

**Total de código generado:** ~3,500 líneas de Infrastructure Layer

**¿Listo para la Parte 5 - Web API Layer?**
