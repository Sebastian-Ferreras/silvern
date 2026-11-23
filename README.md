# Silvern

Gestor de finanzas personales: registra gastos e ingresos, define presupuestos mensuales por categoría y muestra el balance del mes.

Proyecto de la Tarea 3 de Programación III.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)

## Cómo ejecutar

```bash
git clone <url-del-repositorio>
cd silvern
dotnet run --project src/Silvern.Api
```

Swagger queda disponible en `http://localhost:5052/swagger`.

## Estructura

```text
src/
├── Silvern.Domain/          Entidades, enums y reglas de negocio
├── Silvern.Application/     Casos de uso, DTOs, interfaces y validaciones
├── Silvern.Infrastructure/  EF Core, SQLite, repositorios y seguridad
└── Silvern.Api/             Controladores, manejo de errores y configuración
```

Las dependencias apuntan hacia adentro: Api usa Application e Infrastructure, Infrastructure usa Application y Application usa Domain. Domain no depende de nadie.

## Git Flow

| Rama | Uso |
|---|---|
| `main` | Lo que se entrega |
| `qa` | Verificación antes de main |
| `dev` | Integración diaria |
| `feature/*` | Nacen de dev, una por funcionalidad |
| `hotfix/*` | Nacen de main |

Cada rama feature o hotfix abre 3 pull requests propios, en este orden: a `dev`, a `qa` y a `main`. Todos se cierran con merge commit.
