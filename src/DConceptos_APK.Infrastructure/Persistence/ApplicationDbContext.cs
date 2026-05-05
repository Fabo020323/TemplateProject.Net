using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using DConceptos_APK.Domain.Enums;

namespace DConceptos_APK.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly IMediator _mediator;
    private readonly IDateTime _dateTime;

    public DbSet<User> Users => Set<User>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<PriceConfiguration> PriceConfigurations => Set<PriceConfiguration>();  
    public DbSet<RequestQuote> RequestQuotes => Set<RequestQuote>();
    public DbSet<Project> Projects => Set<Project>();

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IMediator mediator, 
        IDateTime dateTime) : base(options)
    {
        _mediator = mediator;
        _dateTime = dateTime;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = _dateTime.UtcNow;
        // 1. Auditoría automática — ANTES de guardar para que los timestamps
        //    queden incluidos en el INSERT o UPDATE generado por EF Core.
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.SetCreatedAt(utcNow);

            if (entry.State == EntityState.Modified)
                entry.Entity.SetUpdatedAt(utcNow);
        }

        // 2. Recolectar Domain Events ANTES de publicar.
        //    Se hace aquí para capturar los eventos de todas las entidades
        //    del ChangeTracker en este momento.
        var domainEvents = ChangeTracker.Entries<BaseEntity>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        // 3. Publicar Domain Events ANTES de guardar.
        //    CAMBIO ARQUITECTÓNICO: Los handlers se ejecutan ANTES del commit.
        //    Esto permite que los event handlers puedan agregar entidades al ChangeTracker
        //    (ejemplo: crear Project cuando se aprueba RequestQuote).
        //    Se envuelve cada evento en DomainEventNotification para adaptarlo a INotification.
        foreach (var domainEvent in domainEvents)
        {
            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
            var notification = Activator.CreateInstance(notificationType, domainEvent) as INotification;
            if (notification != null)
                await _mediator.Publish(notification, cancellationToken);
        }

        // 4. Limpiar eventos ANTES de guardar.
        //    Esto evita que los eventos se vuelvan a publicar si el commit genera
        //    cambios adicionales en el ChangeTracker.
        ChangeTracker.Entries<BaseEntity>()
            .ToList()
            .ForEach(e => e.Entity.ClearDomainEvents());

        // 5. Guardar en base de datos.
        //    Ahora el commit incluye TANTO los cambios originales (ej: RequestQuote aprobado)
        //    COMO los cambios agregados por event handlers (ej: Project creado).
        //    Si falla, TODA la transacción hace rollback (atomicidad garantizada).
        //    TRADE-OFF: Si el commit falla, los side-effects de los handlers ya ocurrieron
        //    (ej: emails enviados). Esto es aceptable para operaciones informativas.
        var result = await base.SaveChangesAsync(cancellationToken);

        return result;
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Database.BeginTransactionAsync(cancellationToken);
    }
}