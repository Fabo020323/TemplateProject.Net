# 📝 CÓMO CREAR UNA NUEVA ENTIDAD - GUÍA PASO A PASO

## 🎯 Objetivo

Esta guía te mostrará cómo agregar una nueva entidad de dominio siguiendo las convenciones y mejores prácticas del proyecto.

## 📋 Ejemplo: Crear entidad "Product"

Vamos a crear un sistema de productos con las siguientes características:

- Nombre del producto
- Descripción
- Precio
- Categoría
- Stock disponible
- Estado (activo/inactivo)

---

## ✅ CHECKLIST COMPLETA

- [ ] **PASO 1:** Crear entidad en Domain
- [ ] **PASO 2:** Crear value objects (si aplica)
- [ ] **PASO 3:** Crear enumeraciones (si aplica)
- [ ] **PASO 4:** Crear eventos de dominio
- [ ] **PASO 5:** Crear interfaz de repositorio en Domain
- [ ] **PASO 6:** Crear DTOs en Application
- [ ] **PASO 7:** Crear Commands y Queries en Application
- [ ] **PASO 8:** Crear Validators
- [ ] **PASO 9:** Crear Handlers
- [ ] **PASO 10:** Crear AutoMapper profiles
- [ ] **PASO 11:** Crear configuración EF en Infrastructure
- [ ] **PASO 12:** Implementar repositorio en Infrastructure
- [ ] **PASO 13:** Registrar DbSet en ApplicationDbContext
- [ ] **PASO 14:** Registrar repositorio en DependencyInjection
- [ ] **PASO 15:** Crear contratos de API en WebApi
- [ ] **PASO 16:** Crear controller en WebApi
- [ ] **PASO 17:** Crear migración
- [ ] **PASO 18:** Aplicar migración
- [ ] **PASO 19:** Probar endpoints en Swagger

---

## 📦 PASO 1: Crear Entidad en Domain

**Ubicación:** `src/[ProjectName].Domain/Entities/Product.cs`

```csharp
using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Events.Product;

namespace DConceptos_APK.Domain.Entities;

public sealed class Product : BaseEntity
{
    // Propiedades
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public ProductCategory Category { get; private set; }
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }

    // Constructor privado para EF Core
    private Product() { }

    // Constructor privado para lógica de negocio
    private Product(
        string name,
        string? description,
        decimal price,
        ProductCategory category,
        int initialStock)
    {
        Name = name;
        Description = description;
        Price = price;
        Category = category;
        Stock = initialStock;
        IsActive = true;
    }

    // Factory Method con validaciones
    public static Product Create(
        string name,
        string? description,
        decimal price,
        ProductCategory category,
        int initialStock)
    {
        // Validaciones de negocio
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidValueException(
                "PRODUCT_NAME_REQUIRED",
                "El nombre del producto es requerido");

        if (name.Length < 3 || name.Length > 200)
            throw new InvalidValueException(
                "PRODUCT_NAME_LENGTH",
                "El nombre debe tener entre 3 y 200 caracteres");

        if (price <= 0)
            throw new InvalidValueException(
                "PRODUCT_INVALID_PRICE",
                "El precio debe ser mayor a 0");

        if (initialStock < 0)
            throw new InvalidValueException(
                "PRODUCT_INVALID_STOCK",
                "El stock no puede ser negativo");

        var product = new Product(name, description, price, category, initialStock);

        // Publicar evento de dominio
        product.AddDomainEvent(new ProductCreatedEvent(product.Id, name, price));

        return product;
    }

    // Métodos de negocio
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new InvalidValueException(
                "PRODUCT_INVALID_PRICE",
                "El precio debe ser mayor a 0");

        var oldPrice = Price;
        Price = newPrice;

        AddDomainEvent(new ProductPriceChangedEvent(Id, oldPrice, newPrice));
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidValueException(
                "PRODUCT_INVALID_QUANTITY",
                "La cantidad debe ser mayor a 0");

        Stock += quantity;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidValueException(
                "PRODUCT_INVALID_QUANTITY",
                "La cantidad debe ser mayor a 0");

        if (Stock < quantity)
            throw new BusinessRuleViolationException(
                "PRODUCT_INSUFFICIENT_STOCK",
                $"Stock insuficiente. Disponible: {Stock}, Solicitado: {quantity}");

        Stock -= quantity;

        if (Stock == 0)
            AddDomainEvent(new ProductOutOfStockEvent(Id, Name));
    }

    public void Activate()
    {
        if (IsActive)
            throw new InvalidOperationException("El producto ya está activo");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("El producto ya está inactivo");

        IsActive = false;
    }

    public void UpdateDetails(string name, string? description, ProductCategory category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidValueException(
                "PRODUCT_NAME_REQUIRED",
                "El nombre del producto es requerido");

        Name = name;
        Description = description;
        Category = category;
    }
}
```

---

## 🏷️ PASO 2: Crear Enumeraciones

**Ubicación:** `src/[ProjectName].Domain/Enums/ProductCategory.cs`

```csharp
namespace DConceptos_APK.Domain.Enums;

public enum ProductCategory
{
    Electronics = 1,
    Clothing = 2,
    Food = 3,
    Books = 4,
    Home = 5,
    Sports = 6,
    Toys = 7,
    Other = 99
}
```

---

## 📢 PASO 3: Crear Eventos de Dominio

**Ubicación:** `src/[ProjectName].Domain/Events/Product/ProductCreatedEvent.cs`

```csharp
using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.Product;

public record ProductCreatedEvent(
    Guid ProductId,
    string ProductName,
    decimal Price) : IDomainEvent;
```

**Ubicación:** `src/[ProjectName].Domain/Events/Product/ProductPriceChangedEvent.cs`

```csharp
using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.Product;

public record ProductPriceChangedEvent(
    Guid ProductId,
    decimal OldPrice,
    decimal NewPrice) : IDomainEvent;
```

**Ubicación:** `src/[ProjectName].Domain/Events/Product/ProductOutOfStockEvent.cs`

```csharp
using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.Product;

public record ProductOutOfStockEvent(
    Guid ProductId,
    string ProductName) : IDomainEvent;
```

---

## 🗄️ PASO 4: Crear Interfaz de Repositorio

**Ubicación:** `src/[ProjectName].Domain/Repositories/IProductRepository.cs`

```csharp
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;

namespace DConceptos_APK.Domain.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<List<Product>> GetAllAsync(CancellationToken ct);
    Task<List<Product>> GetByCategoryAsync(ProductCategory category, CancellationToken ct);
    Task<List<Product>> GetActiveProductsAsync(CancellationToken ct);
    void Add(Product product);
    void Update(Product product);
    void Delete(Product product);
}
```

---

## 📦 PASO 5: Crear DTOs

**Ubicación:** `src/[ProjectName].Application/DTOs/ProductDto.cs`

```csharp
namespace DConceptos_APK.Application.DTOs;

public sealed record ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public string Category { get; init; } = string.Empty;
    public int Stock { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
```

---

## 🎯 PASO 6: Crear Command

**Ubicación:** `src/[ProjectName].Application/Features/Products/Commands/CreateProduct/CreateProductCommand.cs`

```csharp
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Enums;
using MediatR;

namespace DConceptos_APK.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    ProductCategory Category,
    int InitialStock
) : IRequest<Result<ProductDto>>;
```

---

## ✅ PASO 7: Crear Validator

**Ubicación:** `src/[ProjectName].Application/Features/Products/Commands/CreateProduct/CreateProductCommandValidator.cs`

```csharp
using FluentValidation;

namespace DConceptos_APK.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0");

        RuleFor(x => x.InitialStock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Categoría inválida");
    }
}
```

---

## ⚙️ PASO 8: Crear Handler

**Ubicación:** `src/[ProjectName].Application/Features/Products/Commands/CreateProduct/CreateProductCommandHandler.cs`

```csharp
using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Repositories;
using MediatR;

namespace DConceptos_APK.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IApplicationDbContext context,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ProductDto>> Handle(
        CreateProductCommand request,
        CancellationToken ct)
    {
        try
        {
            // 1. Crear entidad con factory method
            var product = Product.Create(
                request.Name,
                request.Description,
                request.Price,
                request.Category,
                request.InitialStock);

            // 2. Persistir
            _productRepository.Add(product);
            await _context.SaveChangesAsync(ct);

            // 3. Mapear y retornar
            var dto = _mapper.Map<ProductDto>(product);
            return Result<ProductDto>.Success(dto);
        }
        catch (InvalidValueException ex)
        {
            return Result<ProductDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<ProductDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.Failure(
                Error.Validation(
                    "PRODUCT_CREATE_ERROR",
                    $"Error al crear producto: {ex.Message}"));
        }
    }
}
```

---

## 🗺️ PASO 9: Crear AutoMapper Profile

**Actualizar:** `src/[ProjectName].Application/Mappings/MappingProfile.cs`

```csharp
// Agregar al constructor de MappingProfile:
CreateMap<Product, ProductDto>()
    .ForMember(dest => dest.Category,
        opt => opt.MapFrom(src => src.Category.ToString()));
```

---

## 🔧 PASO 10: Configuración EF Core

**Ubicación:** `src/[ProjectName].Infrastructure/Persistence/Configurations/ProductConfiguration.cs`

```csharp
using DConceptos_APK.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DConceptos_APK.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.Category)
            .IsRequired()
            .HasConversion<string>(); // Guardar como string en BD

        builder.Property(p => p.Stock)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Índices
        builder.HasIndex(p => p.Category);
        builder.HasIndex(p => p.IsActive);

        // Auditoría
        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        // Ignorar eventos de dominio
        builder.Ignore(p => p.DomainEvents);
    }
}
```

---

## 🏪 PASO 11: Implementar Repositorio

**Ubicación:** `src/[ProjectName].Infrastructure/Repositories/ProductRepository.cs`

```csharp
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DConceptos_APK.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.Products.FindAsync(new object[] { id }, ct);
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken ct)
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }

    public async Task<List<Product>> GetByCategoryAsync(
        ProductCategory category,
        CancellationToken ct)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Category == category)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }

    public async Task<List<Product>> GetActiveProductsAsync(CancellationToken ct)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }
}
```

---

## 💉 PASO 12: Registrar Servicios

**Actualizar:** `src/[ProjectName].Infrastructure/DependencyInjection.cs`

```csharp
// Agregar en el método AddInfrastructure:
services.AddScoped<IProductRepository, ProductRepository>();
```

**Actualizar:** `src/[ProjectName].Infrastructure/Persistence/ApplicationDbContext.cs`

```csharp
// Agregar DbSet:
public DbSet<Product> Products => Set<Product>();
```

---

## 🌐 PASO 13: Crear Contratos de API

**Ubicación:** `src/[ProjectName].WebApi/Contracts/Products/CreateProductRequest.cs`

```csharp
using DConceptos_APK.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DConceptos_APK.WebApi.Contracts.Products;

public sealed record CreateProductRequest
{
    [Required]
    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; init; }

    [Required]
    public ProductCategory Category { get; init; }

    [Required]
    [Range(0, int.MaxValue)]
    public int InitialStock { get; init; }
}
```

---

## 🎮 PASO 14: Crear Controller

**Ubicación:** `src/[ProjectName].WebApi/Controllers/ProductsController.cs`

```csharp
using DConceptos_APK.Application.Features.Products.Commands.CreateProduct;
using DConceptos_APK.WebApi.Contracts.Products;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DConceptos_APK.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken ct)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price,
            request.Category,
            request.InitialStock);

        var result = await _mediator.Send(command, ct);

        if (result.IsSuccess)
        {
            return Created($"/api/products/{result.Value.Id}", result.Value);
        }

        return BadRequest(new { error = result.Error?.Message });
    }
}
```

---

## 🗃️ PASO 15: Crear Migración

```powershell
cd src/[ProjectName].Infrastructure
dotnet ef migrations add AddProductEntity --startup-project ../ [ProjectName].WebApi
```

## 🚀 PASO 16: Aplicar Migración

```powershell
dotnet ef database update --startup-project ../[ProjectName].WebApi
```

---

## ✅ VERIFICACIÓN FINAL

### 1. Compilar el proyecto

```powershell
dotnet build
```

### 2. Ejecutar

```powershell
cd src/[ProjectName].WebApi
dotnet run
```

### 3. Probar en Swagger

**Ir a:** `https://localhost:7000/swagger`

**Probar endpoint:**

```
POST /api/products
{
  "name": "Laptop HP",
  "description": "Laptop HP i7 16GB RAM",
  "price": 1299.99,
  "category": 1,
  "initialStock": 10
}
```

---

## 📚 Próximos Pasos

Ahora puedes crear:

- ✅ Queries (GetProductById, GetAllProducts, GetProductsByCategory)
- ✅ Commands adicionales (UpdateProduct, DeleteProduct, UpdateStock)
- ✅ Event Handlers para notificaciones
- ✅ Validaciones más complejas

---

**¡Felicidades! Has creado tu primera entidad siguiendo Clean Architecture.** 🎉
