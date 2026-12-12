# Arquitectura — E-commerce de ropa (Clean Architecture, .NET 8)

> Vista previa en VS Code: `Ctrl + Shift + V`. Los diagramas Mermaid también se ven en GitHub.
> Versión visual e interactiva: [`diagramas.html`](diagramas.html).

## 1. Capas y regla de dependencia

Las dependencias apuntan **solo hacia adentro**. `Domain` no conoce a nadie.

```mermaid
flowchart TB
    subgraph P["Presentation · MiApp.WebApi"]
        direction TB
        subgraph I["Infrastructure · MiApp.Infrastructure"]
            direction TB
            subgraph A["Application · MiApp.Application"]
                direction TB
                D(["Domain · MiApp.Domain<br/>(núcleo)"])
            end
        end
    end
```

| Capa | Proyecto | Qué contiene | Conoce a |
|---|---|---|---|
| Presentation | `MiApp.WebApi` | Controllers, `Program.cs` (DI, JWT, pipeline), Swagger | Application, Infrastructure |
| Infrastructure | `MiApp.Infrastructure` | `ApplicationDbContext`, Repositorios, Migraciones, `JwtTokenService`, `BCryptPasswordHasher`, `GlobalExceptionHandler` | Application, Domain |
| Application | `MiApp.Application` | Commands/Queries + Handlers, Validators, `ValidationBehavior`, interfaces de repositorio | Domain |
| Domain | `MiApp.Domain` | Entidades, `BaseEntity`, `EstadoPedido`, excepciones de dominio | Nadie (sin paquetes NuGet) |

## 2. Mapa de proyectos

Flecha llena = referencia de proyecto. Flecha punteada = Infrastructure **implementa** las interfaces de Application (DIP).

```mermaid
flowchart LR
    WebApi["MiApp.WebApi<br/>Controllers · Program.cs"]
    Infra["MiApp.Infrastructure<br/>DbContext · Repositories · JWT · BCrypt"]
    App["MiApp.Application<br/>Handlers · Validators · Contracts"]
    Dom["MiApp.Domain<br/>Entities · Exceptions"]

    WebApi --> App
    WebApi --> Infra
    Infra --> App
    Infra --> Dom
    App --> Dom
    Infra -. "implementa IPrendaRepository,<br/>IUnitOfWork, ITokenService,<br/>IPasswordHasher" .-> App
```

## 3. Flujo de un pedido — `POST /api/pedidos`

```mermaid
sequenceDiagram
    autonumber
    actor C as Cliente
    participant W as WebApi
    participant A as Application
    participant D as Domain
    participant I as Infrastructure
    participant DB as Base de datos

    C->>W: POST /api/pedidos + Bearer token
    W->>W: UseAuthentication valida JWT
    W->>A: mediator.Send(CrearPedidoCommand)
    A->>A: ValidationBehavior (CrearPedidoCommandValidator)
    A->>I: IPrendaRepository.GetByIdsAsync
    I->>DB: SELECT Prendas
    A->>D: Pedido.Create + AgregarItem()
    D->>D: Prenda.DescontarStock()
    A->>I: IUnitOfWork.SaveChangesAsync
    I->>DB: INSERT Pedido/Detalles + UPDATE stock (1 transacción)
    A-->>W: CrearPedidoResponse (DTO)
    W-->>C: 201 Created
```

### Flujo de error (ejemplo: sin stock)

```mermaid
sequenceDiagram
    autonumber
    actor C as Cliente
    participant W as WebApi
    participant G as GlobalExceptionHandler
    participant A as Application
    participant D as Domain

    C->>W: POST /api/pedidos (cantidad: 50)
    W->>A: mediator.Send(command)
    A->>D: Pedido.AgregarItem()
    D-->>A: InsufficientStockException
    A-->>G: la excepción sube (sin try/catch)
    Note over A: Nunca se llamó a SaveChanges:<br/>la BD no se modificó
    G-->>C: 422 ProblemDetails
```

## 4. Excepciones → códigos HTTP

| Excepción / situación | HTTP | Quién la produce |
|---|---|---|
| `ValidationException` | 400 | `ValidationBehavior` (FluentValidation) |
| `InvalidCredentialsException` | 401 | `LoginCommandHandler` |
| Sin token / token inválido | 401 | `UseAuthentication` + `[Authorize]` |
| Token válido sin el rol | 403 | `[Authorize(Roles = "Admin")]` |
| `NotFoundException` | 404 | Handlers (el repositorio devolvió `null`) |
| `DomainException` (`InsufficientStock`, `DomainRule`) | 422 | Entidades del dominio |
| Cualquier otra | 500 | Bug inesperado (se loguea, no se expone el stacktrace) |

## 5. Frases clave para explicar

- **Regla de dependencia:** las dependencias del código apuntan solo hacia adentro.
- **DIP:** Application define `IPrendaRepository`; Infrastructure la implementa con EF Core.
- **El handler orquesta, la entidad decide:** el stock lo valida `Prenda.DescontarStock()`, no el handler.
- **Unit of Work:** un solo `SaveChanges` por caso de uso, así se guarda todo junto o nada.
- **CQRS:** los Commands modifican y las Queries solo leen (`AsNoTracking`).
- **Errores centralizados:** excepción tipada → `GlobalExceptionHandler` → ProblemDetails (RFC 7807).
