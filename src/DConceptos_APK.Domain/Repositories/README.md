# 📂 Repositories - Contratos del Dominio

## ¿Qué son los Repositories?

Los **Repositories** son **interfaces** (contratos) que definen cómo acceder a las entidades del dominio. Son parte del **Domain Layer** pero se implementan en **Infrastructure Layer**.

## ✅ Patrón Repository: Separación de Responsabilidades

```
┌─────────────────────────────────────────────────────────────┐
│ DOMAIN LAYER (Este proyecto)                               │
├─────────────────────────────────────────────────────────────┤
│ Define QUÉ necesito:                                        │
│                                                              │
│ public interface IUserRepository                         │
│ {                                                            │
│     Task<User?> GetByIdAsync(int id);                    │
│     void Add(User usuario);                              │
│ }                                                            │
└─────────────────────────────────────────────────────────────┘
                            ▲
                            │ Implementa
                            │
┌─────────────────────────────────────────────────────────────┐
│ INFRASTRUCTURE LAYER                                        │
├─────────────────────────────────────────────────────────────┤
│ Define CÓMO lo hago:                                        │
│                                                              │
│ public class UserRepository : IUserRepository         │
│ {                                                            │
│     private readonly ApplicationDbContext _context;         │
│                                                              │
│     public async Task<User?> GetByIdAsync(int id)        │
│     {                                                        │
│         return await _context.Users                      │
│             .FindAsync(id);                                 │
│     }                                                        │
│ }                                                            │
└─────────────────────────────────────────────────────────────┘
```

## 🎯 Ventajas de este Enfoque

### 1. **Inversión de Dependencias** (SOLID)

```
❌ MAL - Domain depende de Infrastructure:
┌─────────────┐
│   Domain    │──depende──▶│ Infrastructure │
└─────────────┘             └────────────────┘
                            (EF Core, SQL)

✅ BIEN - Infrastructure depende de Domain:
┌─────────────┐             ┌────────────────┐
│   Domain    │◀──implementa──│ Infrastructure │
└─────────────┘             └────────────────┘
  (Interfaz)                  (Implementación)
```

### 2. **Independencia de Tecnología**

```csharp
// Domain no sabe si uso EF Core, Dapper, MongoDB, etc.
// Solo conoce la interfaz:

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
}

// Puedo cambiar de tecnología sin tocar Domain:
// - UserRepositoryEF (Entity Framework)
// - UserRepositoryDapper (Dapper)
// - UserRepositoryMongo (MongoDB)
```

### 3. **Testeable**

```csharp
// En tests unitarios, puedo usar un mock:
var mockRepo = new Mock<IUserRepository>();
mockRepo.Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(new User(...));

// No necesito base de datos real para probar
```

## 📋 Repositorios Implementados

| Interfaz               | Entidad   | Operaciones Principales                       |
| ---------------------- | --------- | --------------------------------------------- |
| `IUserRepository`      | User      | GetByEmail, ExistsByEmail, GetAll             |
| `ISolicitudRepository` | Solicitud | GetByCliente, GetByProfesional, GetPendientes |
| `IProyectoRepository`  | Proyecto  | GetByIdWithDetails, GetByCliente              |
| `IObraRepository`      | Obra      | GetByProyecto, GetActivas                     |

## 🔄 Flujo de Uso en Application Layer

```csharp
// 1. Command Handler recibe la interfaz por DI
public class CrearUserCommandHandler
{
    private readonly IUserRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CrearUserCommandHandler(
        IUserRepository usuarioRepository,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(...)
    {
        // 2. Verificar si existe
        if (await _usuarioRepository.ExistsByEmailAsync(email))
            return Result<int>.Failure(...);

        // 3. Crear entidad (Domain)
        var usuarioResult = User.Crear(...);
        if (!usuarioResult.IsSuccess)
            return Result<int>.Failure(...);

        // 4. Agregar al repositorio
        _usuarioRepository.Add(usuarioResult.Value);

        // 5. Guardar cambios (UnitOfWork)
        await _unitOfWork.SaveChangesAsync();

        return Result<int>.Success(usuarioResult.Value.Id);
    }
}
```

## 🎨 Convenciones

### Nomenclatura

- ✅ `IUserRepository` (prefijo I + Entidad + Repository)
- ❌ `UserRepo`, `RepositoryUser`

### Métodos de Consulta

- ✅ `GetByIdAsync`, `GetByEmailAsync`
- ✅ `ExistsByEmailAsync`
- ❌ `Find`, `Select`, `Query`

### Métodos de Modificación

- ✅ `Add`, `Update`, `Remove` (síncronos, operan en memoria)
- ❌ `AddAsync`, `SaveAsync` (guardar es responsabilidad de UnitOfWork)

## ❓ Preguntas Frecuentes

### ¿Por qué Add/Update son void y no async?

```csharp
void Add(User usuario); // ✅ Correcto

// Porque solo agregan a DbSet (operación en memoria)
// El guardado real es:
await _unitOfWork.SaveChangesAsync(); // Aquí sí es async
```

### ¿Por qué no hay métodos como AddAsync?

Entity Framework agrega entidades en **memoria** (operación síncrona). Solo `SaveChangesAsync()` es asíncrono porque escribe en la base de datos.

### ¿Cuándo usar GetByIdWithDetails?

```csharp
// GetByIdAsync - Solo la entidad principal
var proyecto = await _proyectoRepository.GetByIdAsync(1);
// proyecto.Fases es null (no cargado)

// GetByIdWithDetails - Con relaciones cargadas
var proyecto = await _proyectoRepository.GetByIdWithDetailsAsync(1);
// proyecto.Fases tiene datos (eager loading)
```

## 🚀 Próximos Pasos

1. **Infrastructure**: Implementar repositorios con EF Core
2. **Unit of Work**: Coordinar transacciones
3. **Application**: Usar repositorios en Command Handlers

---

**Regla de Oro:**  
📌 Domain define **QUÉ necesito**  
📌 Infrastructure implementa **CÓMO lo hago**
