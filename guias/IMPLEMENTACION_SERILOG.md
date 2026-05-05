# 📋 Guía de Implementación de Serilog

> **Estado:** ⏸️ Pendiente de implementación  
> **Fecha de creación:** 8 de abril de 2026  
> **Propósito:** Documentar cómo implementar Serilog para logging avanzado en producción

---

## 📌 ¿Qué es Serilog y por qué usarlo?

**Serilog** es una biblioteca de logging estructurado para .NET que permite:

- ✅ **Logging estructurado** - Logs en formato JSON con propiedades
- ✅ **Múltiples destinos** - Consola, archivos, bases de datos, servicios externos
- ✅ **Filtrado avanzado** - Por nivel, namespace, propiedades
- ✅ **Rotación de archivos** - Por día, tamaño, etc.
- ✅ **Contexto enriquecido** - Usuario, máquina, thread, request ID

---

## 📦 Paquetes NuGet ya instalados

```xml
<!-- WebApi.csproj -->
<PackageReference Include="Serilog.AspNetCore" Version="8.0.0" />
<PackageReference Include="Serilog.Sinks.Console" Version="5.0.1" />
<PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />

<!-- Infrastructure.csproj -->
<PackageReference Include="Serilog.Sinks.PostgreSQL" Version="2.3.0" />
```

**Paquetes adicionales recomendados:**

```powershell
# Enriquecimiento de logs
dotnet add package Serilog.Enrichers.Environment
dotnet add package Serilog.Enrichers.Thread
dotnet add package Serilog.Enrichers.Process

# Filtrado avanzado
dotnet add package Serilog.Expressions

# Formateo JSON
dotnet add package Serilog.Formatting.Compact
```

---

## 🛠️ Archivos a Modificar

### **1. Program.cs**

📁 `src/DConceptos_APK.WebApi/Program.cs`

**Estado actual:** ❌ No configurado  
**Acción:** Agregar configuración de Serilog

```csharp
using DConceptos_APK.Application;
using DConceptos_APK.Infrastructure;
using DConceptos_APK.Infrastructure.Persistence;
using DConceptos_APK.WebApi.Extensions;
using DConceptos_APK.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;                    // ← AGREGAR
using Serilog.Events;             // ← AGREGAR

// ══════════════════════════════════════════════════════════════════════════════
// CONFIGURACIÓN DE SERILOG - ANTES DEL BUILDER
// ══════════════════════════════════════════════════════════════════════════════

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger(); // ← Logger temporal, se reemplaza después

try
{
    Log.Information("🚀 Iniciando DConceptos API...");

    // ══════════════════════════════════════════════════════════════════════════════
    // CONFIGURACIÓN DEL BUILDER
    // ══════════════════════════════════════════════════════════════════════════════
    var builder = WebApplication.CreateBuilder(args);

    // ──────────────────────────────────────────────────────────────────────────────
    // REEMPLAZAR LOGGING POR DEFECTO CON SERILOG
    // ──────────────────────────────────────────────────────────────────────────────
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithThreadId()
        .Enrich.WithProperty("Application", "DConceptos API")
        .WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
        .WriteTo.File(
            path: "logs/dconceptos-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
        // Opcional: PostgreSQL
        //.WriteTo.PostgreSQL(
        //    connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
        //    tableName: "Logs",
        //    needAutoCreateTable: true,
        //    restrictedToMinimumLevel: LogEventLevel.Information)
    );

    // ──────────────────────────────────────────────────────────────────────────────
    // 1. SERVICIOS DE CAPAS INFERIORES (Domain, Application, Infrastructure)
    // ──────────────────────────────────────────────────────────────────────────────
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // ──────────────────────────────────────────────────────────────────────────────
    // 2. SERVICIOS DE WEBAPI
    // ──────────────────────────────────────────────────────────────────────────────
    builder.Services.AddCustomControllers();
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddAuthorizationPolicies();
    builder.Services.AddCorsConfiguration(builder.Configuration);
    builder.Services.AddSwaggerWithJwt();
    builder.Services.AddHttpContextAccessor();

    // ══════════════════════════════════════════════════════════════════════════════
    // CONSTRUCCIÓN DE LA APLICACIÓN
    // ══════════════════════════════════════════════════════════════════════════════
    var app = builder.Build();

    // ──────────────────────────────────────────────────────────────────────────────
    // MIDDLEWARE DE SERILOG
    // ──────────────────────────────────────────────────────────────────────────────
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
        options.GetLevel = (httpContext, elapsed, ex) => ex != null
            ? LogEventLevel.Error
            : httpContext.Response.StatusCode > 499
                ? LogEventLevel.Error
                : LogEventLevel.Information;
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("RemoteIP", httpContext.Connection.RemoteIpAddress);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].ToString());
        };
    });

    // ──────────────────────────────────────────────────────────────────────────────
    // SEED DATA
    // ──────────────────────────────────────────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var passwordHasher = services.GetRequiredService<IPasswordHasher<User>>();

            await context.Database.MigrateAsync();
            await ApplicationDbContextSeed.SeedAsync(context, passwordHasher);

            Log.Information("✅ Seed data aplicado correctamente");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "❌ Error crítico al aplicar seed data");
            throw;
        }
    }

    // ──────────────────────────────────────────────────────────────────────────────
    // PIPELINE DE MIDDLEWARE
    // ──────────────────────────────────────────────────────────────────────────────
    app.UseSwaggerConfiguration(app.Environment);
    app.UseApplicationPipeline(app.Environment);

    // ══════════════════════════════════════════════════════════════════════════════
    // INICIAR LA APLICACIÓN
    // ══════════════════════════════════════════════════════════════════════════════
    Log.Information("✅ DConceptos API iniciada correctamente en {Environment}", app.Environment.EnvironmentName);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "💥 La aplicación falló al iniciar");
    throw;
}
finally
{
    Log.Information("🛑 Cerrando DConceptos API...");
    Log.CloseAndFlush();
}
```

---

### **2. appsettings.json**

📁 `src/DConceptos_APK.WebApi/appsettings.json`

**Estado actual:** ❌ No configurado  
**Acción:** Agregar sección Serilog

```json
{
  "Serilog": {
    "Using": [
      "Serilog.Sinks.Console",
      "Serilog.Sinks.File",
      "Serilog.Sinks.PostgreSQL"
    ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning",
        "Microsoft.EntityFrameworkCore.Database.Command": "Warning",
        "System": "Warning",
        "DConceptos_APK": "Information"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "theme": "Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console",
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/dconceptos-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30,
          "fileSizeLimitBytes": 10485760,
          "rollOnFileSizeLimit": true,
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message:lj} {Properties:j}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/errors/dconceptos-error-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 90,
          "restrictedToMinimumLevel": "Error",
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message:lj} {Properties:j}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": [
      "FromLogContext",
      "WithMachineName",
      "WithThreadId",
      "WithProcessId"
    ],
    "Properties": {
      "Application": "DConceptos API",
      "Environment": "Production"
    }
  },

  "AllowedHosts": "*",

  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dconceptosdb;Username=postgres;Password=postgres;Pooling=true;MinPoolSize=1;MaxPoolSize=20;ConnectionLifetime=300;"
  },

  "JwtSettings": {
    "SecretKey": "TuClaveSecretaSuperSeguraDeAlMenos32CaracteresParaHS256_CambiarEnProduccion!",
    "Issuer": "DConceptosAPI",
    "Audience": "DConceptosClients",
    "ExpirationHours": 12
  },

  "Cors": {
    "AllowedOrigins": ["http://localhost:4200", "http://localhost:3000"]
  },

  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": "587",
    "Username": "tu-email@gmail.com",
    "Password": "tu-contraseña-de-aplicacion",
    "From": "DConceptos <noreply@dconceptos.com>"
  }
}
```

---

### **3. appsettings.Development.json**

📁 `src/DConceptos_APK.WebApi/appsettings.Development.json`

**Estado actual:** ❌ No configurado  
**Acción:** Configuración de desarrollo más verbosa

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft": "Information",
        "Microsoft.AspNetCore": "Information",
        "Microsoft.EntityFrameworkCore.Database.Command": "Information",
        "System": "Information",
        "DConceptos_APK": "Debug"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}{NewLine}    {Message:lj} {Properties:j}{NewLine}{Exception}"
        }
      }
    ],
    "Properties": {
      "Environment": "Development"
    }
  },

  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dconceptosdb;Username=postgres;Password=postgres;Pooling=true;MinPoolSize=1;MaxPoolSize=20;ConnectionLifetime=300;"
  },

  "JwtSettings": {
    "SecretKey": "TuClaveSecretaSuperSeguraDeAlMenos32CaracteresParaHS256_CambiarEnProduccion!",
    "Issuer": "DConceptosAPI",
    "Audience": "DConceptosClients",
    "ExpirationHours": 24
  },

  "Cors": {
    "AllowedOrigins": [
      "http://localhost:4200",
      "http://localhost:3000",
      "http://localhost:8080"
    ]
  }
}
```

---

### **4. .gitignore**

📁 `.gitignore` (raíz del proyecto)

**Estado actual:** ❓ Verificar si existe  
**Acción:** Asegurar que los logs no se suban a Git

```gitignore
# Logs de Serilog
logs/
*.log

# Build results
bin/
obj/

# User-specific files
*.suo
*.user
*.userosscache
*.sln.docstates

# NuGet
*.nupkg
packages/
```

---

## 📂 Estructura de Logs Generada

Una vez configurado, la aplicación creará:

```
DConcepto_APK/
├── logs/
│   ├── dconceptos-20260408.log      ← Logs generales del día
│   ├── dconceptos-20260407.log      ← Día anterior
│   ├── dconceptos-20260406.log
│   └── errors/
│       ├── dconceptos-error-20260408.log  ← Solo errores
│       └── dconceptos-error-20260407.log
```

**Política de retención:**

- Logs generales: 30 días
- Logs de error: 90 días
- Rotación: Diaria y por tamaño (10MB)

---

## 📊 Ejemplo de Logs Estructurados

### **Consola (Desarrollo):**

```
[14:23:45 INF] Ejecutando RequestPasswordResetCommand {"email":"test@example.com"}
[14:23:45 WRN] Intento de recuperación de contraseña para email inexistente: test@example.com
[14:23:45 INF] Completado RequestPasswordResetCommand en 125ms
```

### **Archivo (Producción):**

```
2026-04-08 14:23:45.123 +00:00 [INF] DConceptos_APK.Application.Common.Behaviors.LoggingBehavior Ejecutando RequestPasswordResetCommand {"email":"test@example.com","Application":"DConceptos API","MachineName":"PROD-SERVER-01","ThreadId":15}

2026-04-08 14:23:45.234 +00:00 [WRN] DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset.RequestPasswordResetCommandHandler Intento de recuperación de contraseña para email inexistente: test@example.com {"Email":"test@example.com","Application":"DConceptos API"}

2026-04-08 14:23:45.248 +00:00 [INF] DConceptos_APK.Application.Common.Behaviors.LoggingBehavior Completado RequestPasswordResetCommand en 125ms {"ElapsedMilliseconds":125,"Application":"DConceptos API"}
```

### **Error con Stack Trace:**

```
2026-04-08 14:25:12.456 +00:00 [ERR] DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset.RequestPasswordResetCommandHandler Error enviando email de recuperación a test@example.com {"Email":"test@example.com"}
System.Net.Mail.SmtpException: Unable to connect to the remote server
   at System.Net.Mail.SmtpClient.Send(MailMessage message)
   at DConceptos_APK.Infrastructure.Services.EmailService.SendEmailAsync(...)
   at DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset.RequestPasswordResetCommandHandler.Handle(...)
```

---

## 🔧 Configuración Opcional: PostgreSQL Sink

Si quieres guardar logs en PostgreSQL:

### **1. Crear tabla de logs:**

```sql
CREATE TABLE "Logs" (
    "Id" SERIAL PRIMARY KEY,
    "Timestamp" TIMESTAMP NOT NULL,
    "Level" VARCHAR(50) NOT NULL,
    "Message" TEXT,
    "Exception" TEXT,
    "Properties" JSONB,
    "LogEvent" JSONB
);

CREATE INDEX "IX_Logs_Timestamp" ON "Logs" ("Timestamp" DESC);
CREATE INDEX "IX_Logs_Level" ON "Logs" ("Level");
```

### **2. Actualizar appsettings.json:**

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "PostgreSQL",
        "Args": {
          "connectionString": "ConnectionStrings:DefaultConnection",
          "tableName": "Logs",
          "needAutoCreateTable": false,
          "restrictedToMinimumLevel": "Information",
          "columnOptions": {
            "level": { "columnName": "Level" },
            "timestamp": { "columnName": "Timestamp" },
            "message": { "columnName": "Message" },
            "exception": { "columnName": "Exception" },
            "properties": { "columnName": "Properties" },
            "logEvent": { "columnName": "LogEvent" }
          }
        }
      }
    ]
  }
}
```

---

## 🎯 Niveles de Log y Cuándo Usarlos

| Nivel           | Cuándo usar                                   | Ejemplos                                   |
| --------------- | --------------------------------------------- | ------------------------------------------ |
| **Verbose**     | Debugging detallado (raramente en producción) | Valores de cada variable                   |
| **Debug**       | Información útil para developers              | "Entrando a método X con parámetro Y"      |
| **Information** | Flujo general de la app                       | "Usuario autenticado", "Correo enviado"    |
| **Warning**     | Situaciones anormales pero recuperables       | "Email no encontrado", "Caché miss"        |
| **Error**       | Errores que afectan operación actual          | "Fallo al enviar email", "Timeout BD"      |
| **Fatal**       | Errores críticos que detienen la app          | "No se puede conectar a BD", "Sin memoria" |

**Recomendación para producción:**

- Minimum Level: `Information`
- Override Microsoft: `Warning`
- Archivos de error: `Error` y superior

---

## 📝 Mejores Prácticas de Logging

### **✅ HACER**

```csharp
// Logging estructurado con propiedades
_logger.LogInformation("Usuario {UserId} inició sesión desde {IpAddress}",
    userId, ipAddress);

// Propiedades específicas del dominio
_logger.LogWarning("Proyecto {ProjectId} excedió presupuesto. Gastado: {Amount:C}",
    projectId, amount);

// Usar niveles apropiados
_logger.LogError(ex, "Error al procesar pago {PaymentId}", paymentId);
```

### **❌ NO HACER**

```csharp
// NO concatenar strings
_logger.LogInformation("Usuario " + userId + " inició sesión");

// NO loggear datos sensibles
_logger.LogInformation("Contraseña del usuario: {Password}", password);

// NO loggear en bucles sin sentido
foreach (var item in millones)
{
    _logger.LogDebug("Procesando item {Item}", item); // ❌
}
```

---

## 🔒 Seguridad y Privacidad

**NUNCA loggear:**

- ❌ Contraseñas
- ❌ Tokens de autenticación
- ❌ Datos de tarjetas de crédito
- ❌ Información personal sensible (sin anonimizar)

**Ejemplo seguro:**

```csharp
// ❌ MAL
_logger.LogInformation("Login exitoso: {Email} con token {Token}", email, token);

// ✅ BIEN
_logger.LogInformation("Login exitoso para usuario {UserId}", userId);
```

---

## 🚀 Pasos para Implementación

1. ✅ **Paquetes ya instalados** (nada que hacer)

2. ⬜ **Actualizar Program.cs**
   - Agregar `using Serilog`
   - Configurar logger bootstrap
   - Agregar `builder.Host.UseSerilog()`
   - Agregar `app.UseSerilogRequestLogging()`
   - Agregar bloque try-catch-finally

3. ⬜ **Configurar appsettings.json**
   - Agregar sección `Serilog`
   - Configurar sinks (Console, File)
   - Configurar niveles de log

4. ⬜ **Configurar appsettings.Development.json**
   - Niveles más verbosos para desarrollo

5. ⬜ **Actualizar .gitignore**
   - Agregar `logs/` y `*.log`

6. ⬜ **Probar en desarrollo**

   ```powershell
   dotnet run
   # Verificar que se crea carpeta logs/
   # Verificar logs en consola
   ```

7. ⬜ **Opcional: PostgreSQL Sink**
   - Crear tabla Logs en BD
   - Actualizar appsettings.json

---

## 🧪 Cómo Probar que Funciona

### **1. Ejecutar aplicación:**

```powershell
cd src/DConceptos_APK.WebApi
dotnet run
```

### **2. Verificar consola:**

Deberías ver logs como:

```
[14:23:45 INF] 🚀 Iniciando DConceptos API...
[14:23:46 INF] ✅ Seed data aplicado correctamente
[14:23:46 INF] ✅ DConceptos API iniciada correctamente en Development
```

### **3. Verificar archivos:**

```powershell
# Debe existir:
ls logs/
# Output esperado:
# dconceptos-20260408.log
# errors/
```

### **4. Hacer request que genere error:**

```bash
curl -X POST http://localhost:5000/api/auth/password-reset \
  -H "Content-Type: application/json" \
  -d '{"email":"noexiste@ejemplo.com"}'
```

### **5. Verificar log de warning generado:**

```powershell
cat logs/dconceptos-20260408.log | Select-String "email inexistente"
```

---

## 📚 Recursos Adicionales

- [Documentación oficial Serilog](https://github.com/serilog/serilog/wiki)
- [Serilog Best Practices](https://github.com/serilog/serilog/wiki/Configuration-Basics)
- [Serilog Sinks disponibles](https://github.com/serilog/serilog/wiki/Provided-Sinks)
- [Structured Logging](https://stackify.com/what-is-structured-logging-and-why-developers-need-it/)

---

## ✅ Checklist de Implementación

- [ ] Actualizar `Program.cs` con configuración de Serilog
- [ ] Agregar sección `Serilog` en `appsettings.json`
- [ ] Agregar sección `Serilog` en `appsettings.Development.json`
- [ ] Actualizar `.gitignore` para excluir logs
- [ ] Crear carpeta `logs/` (se crea automáticamente)
- [ ] Probar en desarrollo
- [ ] Verificar que se crean archivos de log
- [ ] Verificar que se loggean errores correctamente
- [ ] (Opcional) Configurar PostgreSQL sink
- [ ] (Opcional) Configurar servicio externo (Seq, Elastic, etc.)

---

**Última actualización:** 8 de abril de 2026  
**Estado de implementación:** ⏸️ Pendiente (documentación completa)
