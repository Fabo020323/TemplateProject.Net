namespace DConceptos_APK.WebApi.Extensions;

/// <summary>
/// Métodos de extensión para configurar el pipeline de middleware en IApplicationBuilder.
/// Organiza el orden correcto de middleware para el procesamiento de peticiones HTTP.
/// </summary>
/// <remarks>
/// PROPÓSITO:
/// - Definir el orden correcto del pipeline de middleware
/// - Encapsular configuración compleja del pipeline
/// - Mantener Program.cs legible
/// - Facilitar cambios en configuración sin tocar Program.cs
///
/// ORDEN DEL PIPELINE (CRÍTICO):
/// El orden en que se agregan los middleware IMPORTA porque cada uno
/// puede modificar el request antes de pasar al siguiente, o modificar
/// el response al regresar.
///
/// FLUJO DE UNA PETICIÓN HTTP:
///
/// Request →
///   1. ExceptionHandling (captura errores de middleware posteriores)
///   2. HTTPS Redirection (redirige HTTP a HTTPS)
///   3. Routing (determina qué endpoint debe manejar el request)
///   4. CORS (valida origen del request)
///   5. Authentication (valida JWT token → HttpContext.User)
///   6. Authorization (verifica roles/policies → [Authorize])
///   7. Custom Middleware (logging, etc.)
///   8. Endpoints (ejecuta Controller action)
/// ← Response
///
/// INTERACCIÓN CON ServiceCollectionExtensions:
/// - ServiceCollectionExtensions.cs: CONFIGURA servicios (builder.Services.Add...)
/// - ApplicationBuilderExtensions.cs: USA servicios (app.Use...)
/// </remarks>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configura Swagger solo en entorno de desarrollo.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 1. Verifica si el entorno es Development
    /// 2. Si SÍ: Habilita Swagger UI en la raíz (http://localhost:5000)
    /// 3. Si NO: Swagger no está disponible (seguridad en producción)
    ///
    /// INTERACCIÓN CON EL RESTO DEL CÓDIGO:
    ///
    /// Desarrollo (IsDevelopment):
    ///     - Swagger UI disponible en: http://localhost:5000
    ///     - Swagger JSON en: http://localhost:5000/swagger/v1/swagger.json
    ///     - Permite probar endpoints interactivamente
    ///
    /// Producción (!IsDevelopment):
    ///     - Swagger NO disponible (evita exponer estructura de API)
    ///     - Reduce superficie de ataque
    ///
    /// SEGURIDAD:
    /// - NUNCA habilitar Swagger en producción
    /// - Si necesitas documéntación pública: usar ReDoc o documentación estática
    /// </remarks>
    /// <param name="app">Application builder</param>
    /// <param name="env">Información del entorno (Development, Production, etc.)</param>
    /// <returns>IApplicationBuilder para encadenar llamadas</returns>
    public static IApplicationBuilder UseSwaggerConfiguration(
        this IApplicationBuilder app,
        IWebHostEnvironment env)
    {
        // ⚠️ TEMPORALMENTE habilitado en todos los entornos para testing
        // TODO: Volver a if (env.IsDevelopment()) antes de producción
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "DConceptos API v1");
            options.RoutePrefix = "swagger"; // Swagger en: /swagger
            options.DocumentTitle = "DConceptos API - Documentación";
        });

        return app;
    }

    /// <summary>
    /// Configura el pipeline completo de middleware en el orden correcto.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 🔴 1. MANEJO DE EXCEPCIONES (PRIMERO - captura errores de todo lo demás)
    ///    - Development: UseDeveloperExceptionPage() → Muestra stack trace
    ///    - Production: Middleware personalizado → Oculta detalles técnicos
    ///
    /// 🔵 2. HTTPS REDIRECTION
    ///    - Redirige peticiones HTTP → HTTPS (seguridad)
    ///    - Ejemplo: http://api.com → https://api.com
    ///
    /// 🟢 3. ROUTING
    ///    - Determina qué endpoint debe manejar el request
    ///    - Mapea /api/users/123 → UsersController.GetById(123)
    ///
    /// 🟡 4. CORS (antes de autenticación)
    ///    - Valida que el origen esté permitido
    ///    - Si no está permitido: rechaza (403 Forbidden)
    ///    - DEBE ir ANTES de UseAuthentication
    ///
    /// 🟠 5. AUTHENTICATION
    ///    - Lee JWT token del header Authorization
    ///    - Valida token (firma, expiración, issuer)
    ///    - Popula HttpContext.User con ClaimsPrincipal
    ///    - Si token inválido: HttpContext.User.Identity.IsAuthenticated = false
    ///
    /// 🟣 6. AUTHORIZATION
    ///    - Verifica policies/roles del usuario autenticado
    ///    - Evalúa atributos [Authorize(Policy = "...")]
    ///    - Si no autorizado: retorna 403 Forbidden
    ///    - DEBE ir DESPUÉS de UseAuthentication
    ///
    /// 🔵 7. ENDPOINTS
    ///    - Ejecuta el controller action correspondiente
    ///    - Ejemplo: UsersController.GetById() se ejecuta aquí
    ///
    /// DIAGRAMA DE FLUJO:
    ///
    /// Request: GET /api/users/123 con header Authorization: Bearer abc...
    ///
    /// ┌─────────────────────────────────────────────────────────┐
    /// │ 1. ExceptionHandling                                    │
    /// │    ✓ No hay excepciones aún → continúa                  │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    /// ┌────────────────────────▼────────────────────────────────┐
    /// │ 2. HTTPS Redirection                                    │
    /// │    ✓ Request ya es HTTPS → continúa                     │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    /// ┌────────────────────────▼────────────────────────────────┐
    /// │ 3. Routing                                              │
    /// │    ✓ Mapea a UsersController.GetById(123)               │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    /// ┌────────────────────────▼────────────────────────────────┐
    /// │ 4. CORS                                                 │
    /// │    ✓ Origen http://localhost:4200 está permitido        │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    /// ┌────────────────────────▼────────────────────────────────┐
    /// │ 5. Authentication                                       │
    /// │    ✓ Valida JWT token                                   │
    /// │    ✓ HttpContext.User.Identity.IsAuthenticated = true   │
    /// │    ✓ Claims: userId=123, role=Admin                     │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    /// ┌────────────────────────▼────────────────────────────────┐
    /// │ 6. Authorization                                        │
    /// │    ✓ Endpoint tiene [Authorize]                         │
    /// │    ✓ Usuario autenticado → autorizado                   │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    /// ┌────────────────────────▼────────────────────────────────┐
    /// │ 7. Endpoints (UsersController.GetById)                  │
    /// │    → Ejecuta lógica del controller                      │
    /// │    → Retorna 200 OK con datos del usuario               │
    /// └────────────────────────┬────────────────────────────────┘
    ///                          │
    ///                   Response ← { id: 123, name: "Juan" }
    ///
    /// ERRORES COMUNES:
    ///
    /// ❌ UseAuthorization ANTES de UseAuthentication:
    ///    Resultado: 401 Unauthorized siempre (usuario no autenticado)
    ///
    /// ❌ CORS DESPUÉS de UseAuthentication:
    ///    Resultado: Navegador bloquea request antes de validar token
    ///
    /// ❌ ExceptionHandling al FINAL:
    ///    Resultado: Excepciones no capturadas, stack trace expuesto
    ///
    /// INTERACCIÓN CON ServiceCollectionExtensions:
    ///
    /// ServiceCollectionExtensions (builder.Services):
    ///     - AddJwtAuthentication() → Configura CÓMO validar tokens
    ///     - AddAuthorizationPolicies() → Define políticas
    ///
    /// ApplicationBuilderExtensions (app):
    ///     - UseAuthentication() → USA la configuración para validar
    ///     - UseAuthorization() → USA las políticas para autorizar
    /// </remarks>
    /// <param name="app">Application builder</param>
    /// <param name="env">Información del entorno</param>
    /// <returns>IApplicationBuilder para encadenar llamadas</returns>
    public static IApplicationBuilder UseApplicationPipeline(
        this IApplicationBuilder app,
        IWebHostEnvironment env)
    {
        // ════════════════════════════════════════════════════════════════
        // 1. MANEJO DE EXCEPCIONES (PRIMERO)
        // ════════════════════════════════════════════════════════════════
        // Usar middleware personalizado en TODOS los entornos
        // - Development: Incluye stack trace y detalles
        // - Production: Oculta detalles técnicos
        app.UseMiddleware<DConceptos_APK.WebApi.Middleware.ExceptionHandlingMiddleware>();

        // ════════════════════════════════════════════════════════════════
        // 2. HTTPS REDIRECTION
        // ════════════════════════════════════════════════════════════════
        app.UseHttpsRedirection();

        // ════════════════════════════════════════════════════════════════
        // 3. ARCHIVOS ESTÁTICOS (opcional - solo si sirves HTML/CSS/JS)
        // ════════════════════════════════════════════════════════════════
        // app.UseStaticFiles();

        // ════════════════════════════════════════════════════════════════
        // 4. ROUTING (determina qué endpoint debe manejar el request)
        // ════════════════════════════════════════════════════════════════
        app.UseRouting();

        // ════════════════════════════════════════════════════════════════
        // 5. CORS (ANTES de autenticación)
        // ════════════════════════════════════════════════════════════════
        app.UseCors("AllowSpecificOrigins");

        // ════════════════════════════════════════════════════════════════
        // 6. AUTHENTICATION (valida JWT token)
        // ════════════════════════════════════════════════════════════════
        app.UseAuthentication();

        // ════════════════════════════════════════════════════════════════
        // 7. AUTHORIZATION (verifica roles/policies)
        // ════════════════════════════════════════════════════════════════
        app.UseAuthorization();

        // ════════════════════════════════════════════════════════════════
        // 8. MIDDLEWARE PERSONALIZADO (logging, etc.)
        // ════════════════════════════════════════════════════════════════
        // TODO: Implementar RequestLoggingMiddleware
        // app.UseMiddleware<RequestLoggingMiddleware>();

        // ════════════════════════════════════════════════════════════════
        // 9. ENDPOINTS (ejecuta controllers)
        // ════════════════════════════════════════════════════════════════
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            
            // Endpoint para health checks (opcional)
            // endpoints.MapHealthChecks("/health");
        });

        return app;
    }
}
