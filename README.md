# Silvern

Gestor de finanzas personales: registra gastos e ingresos, define presupuestos mensuales por categoría y muestra el balance del mes.

Proyecto de la Tarea 3 de Programación III.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)

## Configuración

La API firma los tokens JWT con una clave secreta que no vive en el repositorio. En desarrollo se lee de un archivo `.env` en la raíz, que está en `.gitignore`.

1. Copia la plantilla:

   ```bash
   cp .env.example .env
   ```

2. Edita `.env` y reemplaza el valor de `Jwt__Key` por una clave aleatoria de al menos 32 caracteres. Por ejemplo, con PowerShell:

   ```powershell
   [Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }) -as [byte[]])
   ```

Sin `Jwt__Key`, o con menos de 32 caracteres, la API no arranca y muestra un mensaje de error sin revelar el valor.

En producción no se usa el archivo: se define `Jwt__Key` como variable de entorno real del servidor.

## Cómo ejecutar

```bash
git clone <url-del-repositorio>
cd silvern
dotnet run --project backend/Silvern.Api
```

Al arrancar, la API crea la base SQLite `silvern.db` y aplica las migraciones pendientes. Swagger queda disponible en `http://localhost:5052/swagger`.

## Pruebas

Hay pruebas unitarias (dominio, validators y servicios) y de integración (la API completa sobre SQLite en memoria). No necesitan `.env` ni una base existente.

```bash
dotnet test backend
```

Para correr solo un proyecto:

```bash
dotnet test --project backend/Silvern.Tests/Silvern.UnitTests
dotnet test --project backend/Silvern.Tests/Silvern.IntegrationTests
```

Para generar la cobertura, que excluye las migraciones y el código generado:

```bash
dotnet test backend --coverage --coverage-output-format cobertura --coverage-settings backend/Silvern.Tests/coverage.runsettings
```

Cada proyecto deja un `*.cobertura.xml` en `TestResults/`. Para verlo como HTML hace falta [ReportGenerator](https://github.com/danielpalme/ReportGenerator):

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:"TestResults/**/*.cobertura.xml" -targetdir:coverage-report -reporttypes:Html
```

Abre `coverage-report/index.html`. GitHub Actions corre las mismas pruebas en cada push y pull request a `develop` y `main`, y publica el reporte como artefacto `coverage-report`.

## Autenticación

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/auth/register` | Crea un usuario (201) |
| `POST` | `/api/auth/login` | Devuelve el token, su expiración y el usuario (200) |
| `GET` | `/api/auth/me` | Devuelve el usuario del token (requiere token) |

Para probarla desde Swagger:

1. Registra un usuario en `POST /api/auth/register` (contraseña de 8 a 72 caracteres, con al menos una letra y un número).
2. Inicia sesión en `POST /api/auth/login` y copia el valor de `token`.
3. Pulsa **Authorize**, pega el token y confirma.
4. Llama a `GET /api/auth/me`: debe responder 200 con tus datos. Sin token responde 401.

El token dura 60 minutos y no hay refresh token: al vencer hay que volver a iniciar sesión. Register y login tienen un límite de intentos por minuto y responden 429 si se supera.

## Estructura

```text
backend/
├── Silvern.Domain/          Entidades, enums y reglas de negocio
├── Silvern.Application/     Casos de uso, DTOs, interfaces y validaciones
├── Silvern.Infrastructure/  EF Core, SQLite, repositorios y seguridad
├── Silvern.Api/             Controladores, manejo de errores y configuración
└── Silvern.Tests/           Pruebas unitarias y de integración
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
