# Exceptions

Esta carpeta contendrá las excepciones del dominio de DConceptos.

## Excepciones planificadas:

- **DomainException.cs** - Excepción base del dominio
- **BusinessRuleException.cs** - Para violaciones de reglas de negocio
- **EntityNotFoundException.cs** - Cuando no se encuentra una entidad
- **InvalidEntityStateException.cs** - Cuando una entidad está en estado inválido

## Cuándo usar excepciones vs Result Pattern:

### Usar Result Pattern (preferido para lógica de negocio):

- Validaciones de entrada de usuario
- Reglas de negocio esperadas
- Operaciones que pueden fallar naturalmente

### Usar Excepciones:

- Errores técnicos inesperados
- Violaciones graves de invariantes
- Situaciones que no deberían ocurrir en operación normal
