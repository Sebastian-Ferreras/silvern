<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="frontend/brand/svg/logo-horizontal-dark-bg.svg">
  <img src="frontend/brand/svg/logo-horizontal.svg" alt="Silvern" width="320">
</picture>

<h3>Gestor de finanzas personales</h3>

Registra gastos e ingresos, define presupuestos mensuales por categoría<br>y mira en un panel cómo va tu mes.

<br>

[![CI](https://github.com/Sebastian-Ferreras/silvern/actions/workflows/ci.yml/badge.svg)](https://github.com/Sebastian-Ferreras/silvern/actions/workflows/ci.yml)
![versión](https://img.shields.io/badge/versi%C3%B3n-1.0.0-10B981?style=flat-square&labelColor=0F172A)
![.NET](https://img.shields.io/badge/.NET-10-10B981?style=flat-square&labelColor=0F172A&logo=dotnet&logoColor=white)
![Next.js](https://img.shields.io/badge/Next.js-16-10B981?style=flat-square&labelColor=0F172A&logo=nextdotjs&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-EF%20Core-10B981?style=flat-square&labelColor=0F172A&logo=sqlite&logoColor=white)

<sub>Proyecto final de Programación III · Release 1</sub>

<br>

**[Funcionalidades](#funcionalidades)** · **[Tecnologías](#tecnologías)** · **[Cómo ejecutar](#cómo-ejecutar-el-proyecto)** · **[Pruebas](#pruebas)** · **[API](#referencia-de-la-api)** · **[Arquitectura](#arquitectura)** · **[Flujo de trabajo](#flujo-de-trabajo)**

</div>

<p align="center"><img src=".github/assets/divider.svg" alt=""></p>

## Índice

1. [Funcionalidades](#funcionalidades)
2. [Tecnologías](#tecnologías)
3. [Cómo ejecutar el proyecto](#cómo-ejecutar-el-proyecto)
4. [Datos de demo](#datos-de-demo)
5. [Pruebas](#pruebas)
6. [Referencia de la API](#referencia-de-la-api)
7. [Errores](#errores)
8. [Arquitectura](#arquitectura)
9. [Flujo de trabajo](#flujo-de-trabajo)

## Funcionalidades

<table>
<tr>
<td width="33%" valign="top"><b>Cuenta</b><br><sub>Crea una cuenta, inicia y cierra sesión. Cada usuario ve solo sus propios datos</sub></td>
<td width="33%" valign="top"><b>Categorías</b><br><sub>Organiza los gastos y ve su conteo, monto y porcentaje del mes</sub></td>
<td width="33%" valign="top"><b>Gastos</b><br><sub>Registra, edita y elimina gastos; fíltralos por fecha, categoría y método de pago</sub></td>
</tr>
<tr>
<td width="33%" valign="top"><b>Ingresos</b><br><sub>Registra, edita y elimina ingresos; fíltralos por fecha</sub></td>
<td width="33%" valign="top"><b>Presupuestos</b><br><sub>Fija un límite mensual por categoría y ve lo gastado, lo disponible y su estado</sub></td>
<td width="33%" valign="top"><b>Panel</b><br><sub>Ingresos, gastos y balance del mes, el uso de cada presupuesto y las categorías excedidas</sub></td>
</tr>
</table>

La interfaz está en español y se adapta al teléfono.

## Tecnologías

| Capa | Stack |
|---|---|
| API | ![.NET](https://img.shields.io/badge/.NET-10-10B981?style=flat-square&labelColor=0F172A&logo=dotnet&logoColor=white) ![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-10B981?style=flat-square&labelColor=0F172A&logo=dotnet&logoColor=white) ![EF Core](https://img.shields.io/badge/EF%20Core-SQLite-10B981?style=flat-square&labelColor=0F172A&logo=sqlite&logoColor=white) ![JWT](https://img.shields.io/badge/JWT-BCrypt-10B981?style=flat-square&labelColor=0F172A&logo=jsonwebtokens&logoColor=white) ![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-10B981?style=flat-square&labelColor=0F172A&logo=swagger&logoColor=white) |
| Interfaz | ![Next.js](https://img.shields.io/badge/Next.js-16-10B981?style=flat-square&labelColor=0F172A&logo=nextdotjs&logoColor=white) ![React](https://img.shields.io/badge/React-19-10B981?style=flat-square&labelColor=0F172A&logo=react&logoColor=white) ![TypeScript](https://img.shields.io/badge/TypeScript-5-10B981?style=flat-square&labelColor=0F172A&logo=typescript&logoColor=white) ![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-4-10B981?style=flat-square&labelColor=0F172A&logo=tailwindcss&logoColor=white) ![TanStack](https://img.shields.io/badge/TanStack-Query-10B981?style=flat-square&labelColor=0F172A&logo=reactquery&logoColor=white) |
| Pruebas | ![xUnit](https://img.shields.io/badge/xUnit-v3-10B981?style=flat-square&labelColor=0F172A) ![Shouldly](https://img.shields.io/badge/Shouldly-4-10B981?style=flat-square&labelColor=0F172A) ![NSubstitute](https://img.shields.io/badge/NSubstitute-6-10B981?style=flat-square&labelColor=0F172A) ![Playwright](https://img.shields.io/badge/Playwright-E2E-10B981?style=flat-square&labelColor=0F172A&logo=playwright&logoColor=white) |
| CI | ![GitHub Actions](https://img.shields.io/badge/GitHub%20Actions-build%20%C2%B7%20pruebas%20%C2%B7%20E2E-10B981?style=flat-square&labelColor=0F172A&logo=githubactions&logoColor=white) |

<p align="center"><img src=".github/assets/divider.svg" alt=""></p>

## Cómo ejecutar el proyecto

### Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 24](https://nodejs.org) y npm, solo para la interfaz

```bash
git clone https://github.com/Sebastian-Ferreras/silvern.git
cd silvern
```

### 1. Configurar la clave JWT

La API firma los tokens JWT con una clave secreta que no vive en el repositorio. En desarrollo se lee de un archivo `.env` en la raíz, que está en `.gitignore`.

```bash
cp .env.example .env
```

Edita `.env` y reemplaza el valor de `Jwt__Key` por una clave aleatoria de al menos 32 caracteres. Por ejemplo, con PowerShell:

```powershell
[Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }) -as [byte[]])
```

> [!IMPORTANT]
> Sin `Jwt__Key`, o con menos de 32 caracteres, la API no arranca y muestra un mensaje de error sin revelar el valor. En producción no se usa el archivo: se define `Jwt__Key` como variable de entorno real del servidor.

### 2. Arrancar la API

```bash
dotnet run --project backend/Silvern.Api
```

Al arrancar, la API crea la base SQLite `backend/Silvern.Api/silvern.db` y aplica las migraciones pendientes. Swagger queda en <http://localhost:5052/swagger>.

### 3. Arrancar la interfaz

La interfaz es una aplicación Next.js en `frontend/`. Necesita la API en marcha, porque el navegador la llama directamente, así que se arranca en otra terminal desde la raíz del repositorio.

```bash
cd frontend
npm ci
cp .env.example .env.local
npm run dev
```

`.env.local` define `NEXT_PUBLIC_API_URL`, la dirección de la API. Con el valor de la plantilla (`http://localhost:5052`) no hace falta cambiar nada, y está en `.gitignore`.

La interfaz se abre en <http://localhost:3000>, el único origen que la API admite por CORS (`Cors:AllowedOrigins`).

> [!TIP]
> Usa siempre `localhost`, no `127.0.0.1`, o la API rechazará las llamadas por CORS.

La sesión dura lo que el token (60 minutos): al vencer, o si la API responde 401, la interfaz vuelve al login con el aviso "Tu sesión expiró".

<details>
<summary><strong>Otros comandos de la interfaz</strong></summary>

| Comando | Qué hace |
|---|---|
| `npm run lint` | ESLint sin advertencias |
| `npm run typecheck` | Revisión de tipos con TypeScript |
| `npm run build` | Compilación de producción |
| `npm run api:generate` | Regenera `src/lib/api/schema.d.ts` desde el Swagger de la API, que debe estar corriendo; el archivo es generado y no se edita a mano |
| `npm run test:e2e` | Pruebas E2E con Playwright (ver [E2E](#e2e)) |

</details>

### Datos de demo

En desarrollo la API siembra datos ficticios al arrancar, para probar el panel sin cargar nada a mano.

| | |
|---|---|
| Usuario | `demo@silvern.test` |
| Contraseña | `Clave1234` |
| Contenido | 5 categorías, y gastos, ingresos y presupuestos de los dos últimos meses. En el mes actual Alimentación supera su presupuesto |

Si el usuario demo ya existe no se vuelve a sembrar. Para empezar de cero, detén la API, borra `backend/Silvern.Api/silvern.db` y arranca de nuevo.

La siembra se activa con `Seed:Enabled` en `backend/Silvern.Api/appsettings.Development.json`. Para desactivarla, ponlo en `false` o define la variable de entorno `Seed__Enabled=false`. Fuera de Development no hay siembra, porque `appsettings.json` no define `Seed:Enabled`.

<p align="center"><img src=".github/assets/divider.svg" alt=""></p>

## Pruebas

| Tipo | Dónde | Qué cubre |
|---|---|---|
| Unitarias | `backend/Silvern.Tests/Silvern.UnitTests` | Dominio, validators y servicios |
| Integración | `backend/Silvern.Tests/Silvern.IntegrationTests` | La API completa sobre SQLite en memoria: caso feliz, errores y aislamiento entre usuarios |
| E2E | `frontend/e2e` | La interfaz y la API reales en Chromium |

### Backend

No necesitan `.env` ni una base existente.

```bash
dotnet test backend
```

Para correr solo un proyecto:

```bash
dotnet test --project backend/Silvern.Tests/Silvern.UnitTests
dotnet test --project backend/Silvern.Tests/Silvern.IntegrationTests
```

### E2E

Las pruebas levantan solas la API (con una base SQLite nueva en `frontend/e2e/.data`, sin semilla y con una clave JWT de prueba) y la interfaz. No necesitan `.env` ni `.env.local`. La primera vez instala el navegador:

```bash
cd frontend
npx playwright install chromium
npm run test:e2e
```

> [!NOTE]
> Si ya tienes `npm run dev` corriendo en el puerto 3000, las pruebas lo reutilizan. La API de las pruebas usa el puerto 5052 y no reutiliza una existente, así que detén la tuya antes de correrlas.

### Reportes HTML

Al correr `dotnet test` o `npm run test:e2e` los reportes se generan solos en `Reports/`, que está en `.gitignore`, sin añadir ningún flag. La configuración vive en `backend/Silvern.Tests/Directory.Build.targets` y en `frontend/e2e/playwright.config.ts`.

```text
Reports/
├── unit/results.html            Resultados de las pruebas unitarias
├── integration/results.html     Resultados de las pruebas de integración
├── coverage/index.html          Cobertura combinada (paso opcional, ver abajo)
└── e2e/index.html               Resultados de las pruebas E2E, con captura y traza de cada fallo
```

Las carpetas `unit` e `integration` traen además `results.md` y `coverage.cobertura.xml`. Cada corrida sobrescribe la anterior; si quieres conservar un reporte, cópialo antes.

Los HTML del backend se abren con doble clic en cualquier navegador. El reporte E2E se abre con Playwright, que también muestra las trazas:

```bash
cd frontend
npx playwright show-report ../Reports/e2e
```

La cobertura en HTML necesita [ReportGenerator](https://github.com/danielpalme/ReportGenerator), que se instala una vez y se ejecuta después de las pruebas. El CI lo hace por ti:

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:"Reports/**/coverage.cobertura.xml" -targetdir:Reports/coverage -reporttypes:Html
```

### Reportes en GitHub Actions

El CI corre las mismas pruebas en cada push y pull request a `develop` y `main`, en tres jobs: `backend`, `frontend` y `e2e`. Para ver sus reportes:

1. Abre la pestaña **Actions** del repositorio y entra a la ejecución.
2. Arriba de la página está el resumen con los resultados y la cobertura.
3. Abajo, en **Artifacts**, descarga `reports` (se conserva 90 días), descomprímelo y abre los HTML.
4. El job `e2e` sube aparte el artefacto `e2e-report` en cada ejecución, pase o falle. Descomprímelo en una carpeta y ábrelo con `npx playwright show-report <carpeta>`.

### Reportes de cada release

Los artefactos del CI caducan, así que al cerrar un release se copia el reporte final a `Reports/release-X.Y.Z/` (por ejemplo `Reports/release-1.0.0/`), con las carpetas `unit/`, `integration/`, `coverage/` y `e2e/`. Esa carpeta es la única de `Reports/` que se versiona, de modo que se puede abrir directamente al clonar el repositorio.

<p align="center"><img src=".github/assets/divider.svg" alt=""></p>

## Referencia de la API

La documentación interactiva está en Swagger: <http://localhost:5052/swagger>.

### Convenciones

**Autenticación.** Todas las rutas, salvo register y login, requieren el token en la cabecera `Authorization: Bearer <token>`.

**Aislamiento.** Cada usuario solo ve sus propios datos. Un recurso de otro usuario responde 404, igual que uno inexistente.

**Montos.** `amount` y `limitAmount` deben ser mayores que 0 y tener hasta 2 decimales. Más decimales responde 400, no se redondea. La respuesta siempre los devuelve con 2 decimales (`12.50`).

**Fechas.** Formato `yyyy-MM-dd`. Se admiten fechas futuras.

**Paginación.** Los listados reciben `page` (por defecto 1) y `pageSize` (por defecto 20, máximo 100) en la query, por ejemplo `/api/categories?page=2&pageSize=10`. Un valor fuera de rango responde 400. Una página mayor a `totalPages` devuelve `items` vacío. La respuesta trae:

```json
{
  "items": [{ "id": 1, "name": "Comida" }],
  "page": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1
}
```

### Autenticación

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/auth/register` | Crea un usuario (201) |
| `POST` | `/api/auth/login` | Devuelve el token, su expiración y el usuario (200) |
| `GET` | `/api/auth/me` | Devuelve el usuario del token (requiere token) |

La contraseña tiene de 8 a 72 caracteres, con al menos una letra y un número. El token dura 60 minutos y no hay refresh token: al vencer hay que volver a iniciar sesión. Register y login tienen un límite de intentos por minuto y responden 429 si se supera.

<details>
<summary><strong>Probar la autenticación desde Swagger</strong></summary>

1. Registra un usuario en `POST /api/auth/register`.
2. Inicia sesión en `POST /api/auth/login` y copia el valor de `token`.
3. Pulsa **Authorize**, pega el token y confirma.
4. Llama a `GET /api/auth/me`: debe responder 200 con tus datos. Sin token responde 401.

</details>

### Categorías

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/categories` | Lista las categorías paginadas, en orden alfabético (200) |
| `GET` | `/api/categories/{id}` | Devuelve una categoría (200) |
| `POST` | `/api/categories` | Crea una categoría (201) |
| `PUT` | `/api/categories/{id}` | Renombra una categoría (200) |
| `DELETE` | `/api/categories/{id}` | Elimina una categoría (204) |

- El nombre es obligatorio y admite hasta 50 caracteres. Se recortan los espacios de los extremos y se colapsan los repetidos del interior.
- No puede repetirse por usuario sin importar mayúsculas ni espacios: responde 409. Dos usuarios sí pueden tener el mismo nombre.
- Una categoría con gastos o presupuestos no se puede eliminar: responde 409.

### Gastos

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/expenses` | Lista los gastos paginados y filtrados (200) |
| `GET` | `/api/expenses/{id}` | Devuelve un gasto (200) |
| `POST` | `/api/expenses` | Crea un gasto (201) |
| `PUT` | `/api/expenses/{id}` | Edita todos los campos de un gasto (200) |
| `DELETE` | `/api/expenses/{id}` | Elimina un gasto (204) |

Cuerpo de `POST` y `PUT`:

```json
{
  "amount": 12.5,
  "date": "2026-11-15",
  "description": "Almuerzo",
  "categoryId": 1,
  "paymentMethod": "Card"
}
```

| Campo | Reglas |
|---|---|
| `amount` | Obligatorio (ver [Montos](#convenciones)) |
| `date` | Obligatoria |
| `description` | Opcional, hasta 200 caracteres. Se recortan los espacios de los extremos y una descripción vacía se guarda como `null` |
| `categoryId` | Obligatorio y debe ser una categoría del usuario. Una inexistente o ajena responde 400 sin distinguir cuál es |
| `paymentMethod` | Obligatorio: `Cash`, `Card` o `Transfer`. Se envía y se recibe como texto; un valor distinto responde 400 |

La respuesta incluye además `id` y `categoryName`.

**Filtros del listado.** Además de la paginación, `GET /api/expenses` acepta filtros opcionales que se combinan entre sí:

| Parámetro | Descripción |
|---|---|
| `from` | Fecha inicial, incluida |
| `to` | Fecha final, incluida |
| `categoryId` | Solo los gastos de esa categoría |
| `paymentMethod` | Solo los gastos con ese método de pago |

Un `from` posterior a `to` responde 400; si son iguales se obtienen los gastos de ese día. El orden es por fecha descendente y, a igual fecha, por `id` descendente. Ejemplo: `/api/expenses?from=2026-11-01&to=2026-11-30&paymentMethod=Card&page=1&pageSize=10`.

### Ingresos

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/incomes` | Lista los ingresos paginados y filtrados (200) |
| `GET` | `/api/incomes/{id}` | Devuelve un ingreso (200) |
| `POST` | `/api/incomes` | Crea un ingreso (201) |
| `PUT` | `/api/incomes/{id}` | Edita todos los campos de un ingreso (200) |
| `DELETE` | `/api/incomes/{id}` | Elimina un ingreso (204) |

Cuerpo de `POST` y `PUT`:

```json
{
  "amount": 12.5,
  "date": "2026-11-15",
  "source": "Salario",
  "description": "Pago mensual"
}
```

| Campo | Reglas |
|---|---|
| `amount` | Obligatorio (ver [Montos](#convenciones)) |
| `date` | Obligatoria |
| `source` | Obligatoria, hasta 100 caracteres. Se recortan los espacios de los extremos y una fuente con solo espacios responde 400 |
| `description` | Opcional, hasta 200 caracteres. Se recortan los espacios de los extremos y una descripción vacía se guarda como `null` |

La respuesta incluye además `id`.

**Filtros del listado.** Además de la paginación, `GET /api/incomes` acepta `from` y `to` (fechas incluidas), opcionales y combinables. Un `from` posterior a `to` responde 400; si son iguales se obtienen los ingresos de ese día. El orden es por fecha descendente y, a igual fecha, por `id` descendente. Ejemplo: `/api/incomes?from=2026-11-01&to=2026-11-30&page=1&pageSize=10`.

### Presupuestos

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/budgets` | Lista los presupuestos paginados y filtrados (200) |
| `GET` | `/api/budgets/{id}` | Devuelve un presupuesto (200) |
| `POST` | `/api/budgets` | Crea un presupuesto (201) |
| `PUT` | `/api/budgets/{id}` | Edita todos los campos de un presupuesto (200) |
| `DELETE` | `/api/budgets/{id}` | Elimina un presupuesto (204) |

Cuerpo de `POST` y `PUT`:

```json
{
  "categoryId": 1,
  "year": 2026,
  "month": 12,
  "limitAmount": 300.5
}
```

| Campo | Reglas |
|---|---|
| `categoryId` | Obligatorio y debe ser una categoría del usuario. Una inexistente o ajena responde 400 sin distinguir cuál es |
| `year` | Obligatorio, de 2000 a 2100 |
| `month` | Obligatorio, de 1 a 12 |
| `limitAmount` | Obligatorio (ver [Montos](#convenciones)) |

Solo puede haber un presupuesto por categoría, año y mes: repetir la combinación responde 409, tanto al crear como al editar. Al editar se puede cambiar cualquiera de los cuatro campos. La respuesta incluye además `id` y `categoryName`.

**Filtros del listado.** Además de la paginación, `GET /api/budgets` acepta `year` y `month` (1 a 12), opcionales e independientes. Un valor fuera de rango responde 400. El orden es por año descendente, mes descendente, nombre de categoría e `id`. Ejemplo: `/api/budgets?year=2026&month=12&page=1&pageSize=10`.

### Resumen

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/summary/{year}/{month}` | Devuelve el resumen de un mes (200) |

`year` va de 2000 a 2100 y `month` de 1 a 12; fuera de rango responde 400.

**Reglas de cálculo**

- El mes incluye desde el día 1 hasta el último día, ambos inclusive. Los movimientos del último día del mes anterior y del primero del siguiente no cuentan.
- `balance` es `totalIncomes` menos `totalExpenses` y puede ser negativo. Un mes sin movimientos devuelve todo en 0 y las listas vacías.
- `categories` incluye las categorías con gastos en el mes y las que tienen presupuesto, aunque no hayan gastado (`spent` en 0). Se ordena por gasto descendente y luego por nombre.
- Sin presupuesto del mes, `budget` y `usedPercentage` son `null`.
- `usedPercentage` es `spent / budget × 100`, redondeado a 2 decimales (el .5 sube).
- `isOverBudget` es verdadero solo si `spent` supera al presupuesto; gastar exactamente el presupuesto no es exceso. `overBudgetCategories` lista esas categorías con el mismo formato.

<details>
<summary><strong>Ejemplo de respuesta de <code>/api/summary/2026/11</code></strong></summary>

```json
{
  "year": 2026,
  "month": 11,
  "totalExpenses": 90.25,
  "totalIncomes": 300.00,
  "balance": 209.75,
  "categories": [
    {
      "categoryId": 1,
      "categoryName": "Comida",
      "spent": 60.25,
      "budget": 50.00,
      "usedPercentage": 120.50,
      "isOverBudget": true
    },
    {
      "categoryId": 2,
      "categoryName": "Transporte",
      "spent": 30.00,
      "budget": null,
      "usedPercentage": null,
      "isOverBudget": false
    },
    {
      "categoryId": 3,
      "categoryName": "Ocio",
      "spent": 0.00,
      "budget": 80.00,
      "usedPercentage": 0,
      "isOverBudget": false
    }
  ],
  "overBudgetCategories": [
    {
      "categoryId": 1,
      "categoryName": "Comida",
      "spent": 60.25,
      "budget": 50.00,
      "usedPercentage": 120.50,
      "isOverBudget": true
    }
  ]
}
```

</details>

### Errores

Todos los errores responden `application/problem+json` (`ProblemDetails`) con `title` y `detail` en español.

| Código | Cuándo | `title` |
|---|---|---|
| 400 | Campos inválidos, cuerpo mal formado o regla de negocio incumplida. Los campos inválidos vienen en `errors` | La solicitud no es válida |
| 401 | Falta el token, es inválido o venció, o las credenciales son incorrectas | No autorizado |
| 404 | El recurso no existe o es de otro usuario, la ruta no existe o no cumple su restricción (`/api/expenses/abc`) | Recurso no encontrado |
| 405 | La ruta existe pero no admite el método usado; la cabecera `Allow` indica los admitidos | Método no permitido |
| 409 | Conflicto con el estado actual, por ejemplo un correo ya registrado | Conflicto con el estado actual |
| 429 | Se superó el límite de intentos de register o login | Demasiados intentos |
| 500 | Error no controlado; no incluye `detail` | Ocurrió un error inesperado |

<p align="center"><img src=".github/assets/divider.svg" alt=""></p>

## Arquitectura

La API sigue una arquitectura por capas en la que las dependencias apuntan hacia adentro:

```text
Api ──► Application, Infrastructure
Infrastructure ──► Application, Domain
Application ──► Domain
Domain ──► (nadie)
```

```text
backend/
├── Silvern.Domain/          Entidades, enums y reglas de negocio
├── Silvern.Application/     Casos de uso, DTOs, interfaces y validaciones
├── Silvern.Infrastructure/  EF Core, SQLite, repositorios y seguridad
├── Silvern.Api/             Controladores, manejo de errores y configuración
└── Silvern.Tests/           Pruebas unitarias y de integración
frontend/
├── src/                     Interfaz Next.js (app, features, components, lib)
├── e2e/                     Pruebas E2E con Playwright
└── brand/                   Kit de marca (logos y tokens)
```

Las entidades no salen del dominio: la API recibe y devuelve DTOs. Todo dato de usuario se filtra por el usuario del token, nunca por un `UserId` del request. Las contraseñas se guardan con BCrypt.

<p align="center"><img src=".github/assets/divider.svg" alt=""></p>

## Flujo de trabajo

El proyecto usa Git Flow:

| Rama | Nace de | Se integra en | Uso |
|---|---|---|---|
| `main` | | | Solo versiones publicadas; cada merge lleva un tag `vX.Y.Z` |
| `develop` | | | Integración; de aquí nacen las features |
| `feature/*` | `develop` | `develop` | Una historia o un grupo pequeño de historias |
| `release/X.Y.Z` | `develop` | `main` y `develop` | Congela la versión: número de versión, README y correcciones menores |
| `hotfix/*` | `main` | `main` y `develop` | Corrección urgente sobre una versión publicada |

Todo entra por pull request, con el CI en verde, y se cierra con merge commit. Los commits siguen [Conventional Commits](https://www.conventionalcommits.org/es/) en español (`feat`, `fix`, `test`, `refactor`, `docs`, `chore`). Las versiones siguen SemVer.
