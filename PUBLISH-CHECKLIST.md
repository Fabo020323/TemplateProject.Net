# ✅ CHECKLIST - Publicar Template en GitHub

## 📋 Antes de Publicar el Template

### 1️⃣ Limpieza del Proyecto

- [ ] Eliminar carpetas `bin/` y `obj/` de todos los proyectos
- [ ] Eliminar carpeta `.vs/` si existe
- [ ] Eliminar archivos de configuración local (`appsettings.Development.json` con datos sensibles)
- [ ] Limpiar migraciones antiguas (o dejar solo InitialCreate)
- [ ] Eliminar archivos de usuario (`.user`, `.suo`)

```powershell
# Script de limpieza rápida
Get-ChildItem -Recurse -Directory -Filter "bin" | Remove-Item -Recurse -Force
Get-ChildItem -Recurse -Directory -Filter "obj" | Remove-Item -Recurse -Force
Remove-Item ".vs" -Recurse -Force -ErrorAction SilentlyContinue
```

### 2️⃣ Configuración de Archivos

- [ ] Copiar `.gitignore-template` a `.gitignore`
- [ ] Actualizar `TEMPLATE-README.md` con URL correcta del repositorio
- [ ] Verificar que `setup-new-project.ps1` tiene permisos de ejecución
- [ ] Actualizar información de contacto en archivos de documentación

### 3️⃣ Verificación de Seguridad

- [ ] **CRÍTICO:** Eliminar contraseñas hardcodeadas en `appsettings.json`
- [ ] **CRÍTICO:** Eliminar claves de API o secretos
- [ ] **CRÍTICO:** Eliminar cadenas de conexión con contraseñas reales
- [ ] Verificar que no hay tokens JWT de producción
- [ ] Revisar que no hay emails personales hardcodeados

**Ejemplo de appsettings.json limpio para template:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=templatedb;Username=postgres;Password=YOUR_PASSWORD_HERE"
  },
  "JwtSettings": {
    "SecretKey": "CHANGE_THIS_SECRET_KEY_IN_PRODUCTION_MIN_32_CHARS",
    "Issuer": "YourAppAPI",
    "Audience": "YourAppClients",
    "ExpirationHours": 12
  },
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": "587",
    "Username": "your-email@example.com",
    "Password": "YOUR_APP_PASSWORD_HERE",
    "From": "noreply@yourapp.com"
  }
}
```

### 4️⃣ Documentación

- [ ] `TEMPLATE-README.md` está completo
- [ ] `QUICKSTART.md` tiene instrucciones claras
- [ ] `docs/ARCHITECTURE.md` está actualizado
- [ ] `docs/HOW-TO-CREATE-ENTITY.md` incluye ejemplos
- [ ] Todos los archivos markdown tienen formato correcto

### 5️⃣ Código del Template

- [ ] Proyecto compila sin errores (`dotnet build`)
- [ ] Todas las pruebas pasan (si hay tests)
- [ ] No hay warnings críticos
- [ ] Script `setup-new-project.ps1` funciona correctamente
- [ ] Verificar que el sistema de usuarios funciona (login, register)

### 6️⃣ Git y GitHub

- [ ] Crear repositorio en GitHub (público o privado según necesites)
- [ ] Configurar archivo `.gitignore` adecuadamente
- [ ] Crear branch `main` o `master`
- [ ] Considerar crear branch `template-base` para mantener versión limpia

```powershell
# Inicializar repositorio
git init
git add .
git commit -m "feat: Initial commit - Clean Architecture Template v1.0"
git branch -M main
git remote add origin https://github.com/tu-usuario/dotnet-clean-template.git
git push -u origin main
```

### 7️⃣ GitHub Repository Setup

- [ ] Configurar descripción del repositorio
- [ ] Agregar topics/tags: `dotnet`, `clean-architecture`, `cqrs`, `ddd`, `template`
- [ ] Crear README.md principal (o renombrar TEMPLATE-README.md)
- [ ] Configurar LICENSE (MIT, Apache 2.0, etc.)
- [ ] Crear archivo CONTRIBUTING.md si aceptarás contribuciones
- [ ] Configurar GitHub Actions (opcional)
- [ ] Habilitar Issues y Discussions

### 8️⃣ Releases y Versionado

- [ ] Crear primer release (v1.0.0)
- [ ] Agregar CHANGELOG.md
- [ ] Documentar breaking changes
- [ ] Crear tags de versión

```powershell
git tag -a v1.0.0 -m "Release version 1.0.0 - Initial template"
git push origin v1.0.0
```

### 9️⃣ Opcional: Publicar como Template Oficial de .NET

Si quieres que esté disponible vía `dotnet new`:

- [ ] Crear archivo `.template.config/template.json`
- [ ] Empaquetar como NuGet package
- [ ] Publicar en NuGet.org
- [ ] Documentar instalación vía `dotnet new --install`

### 🔟 Testing Final

- [ ] Clonar template en directorio limpio
- [ ] Ejecutar `setup-new-project.ps1` con nombre de prueba
- [ ] Verificar que migración se crea correctamente
- [ ] Verificar que proyecto nuevo compila
- [ ] Verificar que Swagger funciona
- [ ] Probar login con usuario SuperAdmin

```powershell
# Test completo
cd C:\temp
git clone https://github.com/tu-usuario/dotnet-clean-template.git TestProyecto
cd TestProyecto
.\setup-new-project.ps1 -ProjectName "TestApp" -Verbose
cd src/TestApp.Infrastructure
dotnet ef migrations add TestInitial --startup-project ../TestApp.WebApi
cd ../TestApp.WebApi
dotnet run
# Abrir https://localhost:7000/swagger
```

---

## 📝 Comandos de Publicación

### Publicar en GitHub

```powershell
# 1. Crear repositorio en GitHub primero (vía web)

# 2. Inicializar y subir
git init
git add .
git commit -m "feat: Initial commit - Clean Architecture Template"
git branch -M main
git remote add origin https://github.com/TU-USUARIO/dotnet-clean-template.git
git push -u origin main
```

### Crear Release

```powershell
# Vía web de GitHub o con GitHub CLI:
gh release create v1.0.0 \
  --title "Clean Architecture Template v1.0.0" \
  --notes "Initial release with full user management system"
```

---

## 🎯 Después de Publicar

- [ ] Probar clonar desde GitHub en máquina limpia
- [ ] Verificar que todos los links en documentación funcionan
- [ ] Actualizar README con estadísticas (badges de build, license, etc.)
- [ ] Compartir con equipo para feedback
- [ ] Crear issues para mejoras futuras

---

## 🚀 Mantenimiento Futuro

### Para actualizar el template:

1. Hacer cambios en branch `develop` o `feature/xxx`
2. Probar cambios completamente
3. Merge a `main`
4. Actualizar CHANGELOG.md
5. Crear nuevo tag y release
6. Notificar usuarios del template

---

## 📞 Soporte

**Antes de publicar, configurar:**

- [ ] Email de contacto
- [ ] Crear página de Issues en GitHub
- [ ] Considerar crear Wiki
- [ ] Agregar badge de "Ask me anything"

---

## ⚠️ IMPORTANTE

### Nunca versionar:

- ❌ Contraseñas reales
- ❌ Claves de API
- ❌ Tokens de producción
- ❌ Certificados
- ❌ Datos de clientes
- ❌ Configuraciones de producción con datos sensibles

### Siempre incluir:

- ✅ Documentación clara
- ✅ Ejemplos funcionales
- ✅ Instrucciones de setup
- ✅ Licencia
- ✅ Código de conducta (si es público)

---

**¡Listo para publicar tu template!** 🎉
