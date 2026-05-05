# Events

Esta carpeta contendrá todos los eventos del dominio (Domain Events) de DConceptos.

## Eventos planificados:

### Solicitud Events

- **SolicitudCreadaEvent** - Cuando se crea una solicitud
- **SolicitudAsignadaEvent** - Cuando se asigna un profesional
- **SolicitudAprobadaEvent** - Cuando se aprueba una solicitud
- **SolicitudRechazadaEvent** - Cuando se rechaza una solicitud

### Proyecto Events

- **ProyectoCreadoEvent** - Cuando se crea un proyecto
- **ProyectoCompletadoEvent** - Cuando se completa un proyecto
- **ProyectoCanceladoEvent** - Cuando se cancela un proyecto
- **FaseCompletadaEvent** - Cuando se completa una fase
- **EntregableAprobadoEvent** - Cuando se aprueba un entregable

### User Events

- **UserRegistradoEvent** - Cuando se registra un usuario
- **UserRolCambiadoEvent** - Cuando cambia el rol de un usuario
- **UserDesactivadoEvent** - Cuando se desactiva un usuario
- **UserActivadoEvent** - Cuando se activa un usuario

### Pago Events

- **PagoRecibidoEvent** - Cuando se recibe un pago
- **PagoRechazadoEvent** - Cuando se rechaza un pago
- **FacturaGeneradaEvent** - Cuando se genera una factura

### Obra Events

- **ObraIniciadaEvent** - Cuando se inicia una obra
- **ObraFinalizadaEvent** - Cuando se finaliza una obra
- **ObraPausadaEvent** - Cuando se pausa una obra
