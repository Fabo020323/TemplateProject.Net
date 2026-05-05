namespace DConceptos_APK.Infrastructure.Persistence;

using DConceptos_APK.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
/// <summary>
/// Factory para crear ApplicationDbContext en tiempo de diseño (migraciones).
/// EF Core usa esta clase cuando ejecutas comandos como dotnet ef migrations add.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // ✅ SOLUCIÓN CORRECTA: Leer configuración desde appsettings.json
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../DConceptos_APK.WebApi");
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        // Obtener connection string desde configuración
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json");

        // Configurar DbContextOptions con la connection string
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        // Crear dependencias dummy para tiempo de diseño (no se usan en migraciones)
        var mediator = new NoOpMediator();
        var dateTime = new NoOpDateTime();

        return new ApplicationDbContext(optionsBuilder.Options, mediator, dateTime);
    }

    /// <summary>
    /// Implementación vacía de IMediator para tiempo de diseño.
    /// Las migraciones no publican eventos, así que no hace nada.
    /// </summary>
    private class NoOpMediator : IMediator
    {
#pragma warning disable CS1998 // El método asincrónico carece de operadores await
#pragma warning disable CS8425 // EnumeratorCancellation no es necesario para implementación vacía
        public async IAsyncEnumerable<TResponse> CreateStream<TResponse>(
            IStreamRequest<TResponse> request,
            CancellationToken cancellationToken = default)
        {
            yield break; // Retorna secuencia asíncrona vacía
        }

        public async IAsyncEnumerable<object?> CreateStream(
            object request,
            CancellationToken cancellationToken = default)
        {
            yield break; // Retorna secuencia asíncrona vacía
        }
#pragma warning restore CS8425
#pragma warning restore CS1998

        public Task Publish(
            object notification,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task Publish<TNotification>(
            TNotification notification,
            CancellationToken cancellationToken = default)
            where TNotification : INotification
        {
            return Task.CompletedTask;
        }

        public Task<TResponse> Send<TResponse>(
            IRequest<TResponse> request,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException("Send no está soportado en tiempo de diseño");
        }

        public Task Send<TRequest>(
            TRequest request,
            CancellationToken cancellationToken = default)
            where TRequest : IRequest
        {
            throw new NotImplementedException("Send no está soportado en tiempo de diseño");
        }

        public Task<object?> Send(
            object request,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException("Send no está soportado en tiempo de diseño");
        }
    }

    /// <summary>
    /// Implementación vacía de IDateTime para tiempo de diseño.
    /// Las migraciones no necesitan fechas reales.
    /// </summary>
    private class NoOpDateTime : IDateTime
    {
        public DateTime Now => DateTime.Now;
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
