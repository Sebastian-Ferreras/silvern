# Silvern

Gestor de finanzas personales: registra gastos e ingresos, define presupuestos mensuales por categoría y muestra el balance del mes.

Proyecto de la Tarea 3 de Programación III.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 24](https://nodejs.org) y npm, solo para la interfaz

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

## Interfaz web

La interfaz es una aplicación Next.js en `frontend/`. Necesita la API en marcha, porque el navegador la llama directamente.

1. Con la API corriendo (ver [Cómo ejecutar](#cómo-ejecutar)), instala las dependencias y copia la plantilla de variables:

   ```bash
   cd frontend
   npm ci
   cp .env.example .env.local
   ```

2. `.env.local` define `NEXT_PUBLIC_API_URL`, la dirección de la API. Con el valor de la plantilla (`http://localhost:5052`) no hace falta cambiar nada. Está en `.gitignore`.

3. Arranca la interfaz:

   ```bash
   npm run dev
   ```

   Se abre en `http://localhost:3000`, el único origen que la API admite por CORS (`Cors:AllowedOrigins`). Usa siempre `localhost`, no `127.0.0.1`. En desarrollo puedes entrar con el usuario de [Datos de demo](#datos-de-demo).

| Comando | Qué hace |
|---|---|
| `npm run lint` | ESLint sin advertencias |
| `npm run typecheck` | Revisión de tipos con TypeScript |
| `npm run build` | Compilación de producción |
| `npm run api:generate` | Regenera `src/lib/api/schema.d.ts` desde el Swagger de la API, que debe estar corriendo; el archivo es generado y no se edita a mano |
| `npm run test:e2e` | Pruebas E2E con Playwright |

La sesión dura lo que el token (60 minutos): al vencer, o si la API responde 401, la interfaz vuelve al login con el aviso "Tu sesión expiró".

### Pruebas E2E

Las pruebas de `frontend/e2e` levantan solas la API (con una base SQLite nueva en `frontend/e2e/.data`, sin semilla y con una clave JWT de prueba) y la interfaz. No necesitan `.env` ni `.env.local`. La primera vez instala el navegador:

```bash
cd frontend
npx playwright install chromium
npm run test:e2e
```

Si ya tienes `npm run dev` corriendo en el puerto 3000, las pruebas lo reutilizan. La API de las pruebas usa el puerto 5052 y no reutiliza una existente, así que detén la tuya antes de correrlas. Cada corrida deja su reporte HTML en `Reports/e2e` (ver [Reportes HTML](#reportes-html)). En el CI corren en su propio job y suben ese reporte como artefacto.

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

### Reportes HTML

Al correr `dotnet test` o `npm run test:e2e` los reportes se generan solos en `Reports/`, que está en `.gitignore`, sin añadir ningún flag. La configuración vive en `backend/Silvern.Tests/Directory.Build.targets` y en `frontend/e2e/playwright.config.ts`:

```text
Reports/
├── unit/results.html            Resultados de las pruebas unitarias
├── integration/results.html     Resultados de las pruebas de integración
├── coverage/index.html          Cobertura combinada (paso opcional, ver abajo)
└── e2e/index.html               Resultados de las pruebas E2E, con captura y traza de cada fallo
```

Las carpetas `unit` e `integration` traen además `results.md` y `coverage.cobertura.xml`. Cada corrida sobrescribe los archivos de la anterior; si quieres conservar un reporte, cópialo antes. Los HTML del backend se abren con doble clic en cualquier navegador. El reporte E2E se abre con Playwright, que también muestra las trazas:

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

El CI corre las mismas pruebas en cada push y pull request a `develop` y `main`. Para ver sus reportes:

1. Abre la pestaña **Actions** del repositorio y entra a la ejecución.
2. Arriba de la página está el resumen con los resultados y la cobertura.
3. Abajo, en **Artifacts**, descarga `reports` (se conserva 90 días), descomprímelo y abre los HTML.
4. El job `e2e` sube aparte el artefacto `e2e-report` en cada ejecución, pase o falle. Descomprímelo en una carpeta y ábrelo con `npx playwright show-report <carpeta>`.

### Reportes de cada release

Los artefactos del CI caducan, así que al cerrar un release se copia el reporte final a `Reports/release-X.Y.Z/` (por ejemplo `Reports/release-1.0.0/`), con las carpetas `unit/`, `integration/`, `coverage/` y `e2e/`. Esa carpeta es la única de `Reports/` que se versiona, de modo que se puede abrir directamente al clonar el repositorio.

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

## Categorías

Todas las rutas requieren token y solo ven las categorías del usuario autenticado. Una categoría ajena responde 404, igual que una inexistente.

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/categories` | Lista las categorías paginadas, en orden alfabético (200) |
| `GET` | `/api/categories/{id}` | Devuelve una categoría (200) |
| `POST` | `/api/categories` | Crea una categoría (201) |
| `PUT` | `/api/categories/{id}` | Renombra una categoría (200) |
| `DELETE` | `/api/categories/{id}` | Elimina una categoría (204) |

El nombre es obligatorio y admite hasta 50 caracteres. Se recortan los espacios de los extremos y se colapsan los repetidos del interior. No puede repetirse por usuario sin importar mayúsculas ni espacios: responde 409. Dos usuarios sí pueden tener el mismo nombre. Una categoría con gastos o presupuestos no se puede eliminar: responde 409.

### Paginación

Los listados reciben `page` (por defecto 1) y `pageSize` (por defecto 20, máximo 100) en la query, por ejemplo `/api/categories?page=2&pageSize=10`. Un valor fuera de rango responde 400. La respuesta trae:

```json
{
  "items": [{ "id": 1, "name": "Comida" }],
  "page": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1
}
```

Una página mayor a `totalPages` devuelve `items` vacío.

## Gastos

Todas las rutas requieren token y solo ven los gastos del usuario autenticado. Un gasto ajeno responde 404, igual que uno inexistente.

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/expenses` | Lista los gastos paginados y filtrados (200) |
| `GET` | `/api/expenses/{id}` | Devuelve un gasto (200) |
| `POST` | `/api/expenses` | Crea un gasto (201) |
| `PUT` | `/api/expenses/{id}` | Edita todos los campos de un gasto (200) |
| `DELETE` | `/api/expenses/{id}` | Elimina un gasto (204) |

Ejemplo de cuerpo para `POST` y `PUT`:

```json
{
  "amount": 12.5,
  "date": "2026-11-15",
  "description": "Almuerzo",
  "categoryId": 1,
  "paymentMethod": "Card"
}
```

- `amount`: obligatorio, mayor que 0 y con hasta 2 decimales. Más decimales responde 400, no se redondea. La respuesta siempre lo devuelve con 2 decimales (`12.50`).
- `date`: obligatoria, formato `yyyy-MM-dd`. Se admiten fechas futuras.
- `description`: opcional, hasta 200 caracteres. Se recortan los espacios de los extremos y una descripción vacía se guarda como `null`.
- `categoryId`: obligatorio y debe ser una categoría del usuario. Una inexistente o ajena responde 400 sin distinguir cuál es.
- `paymentMethod`: obligatorio, uno de `Cash`, `Card` o `Transfer`. Se envía y se recibe como texto; un valor distinto responde 400.

La respuesta incluye además `id` y `categoryName`.

### Filtros del listado

Además de `page` y `pageSize` (ver [Paginación](#paginación)), `GET /api/expenses` acepta filtros opcionales que se combinan entre sí:

| Parámetro | Descripción |
|---|---|
| `from` | Fecha inicial, incluida (`yyyy-MM-dd`) |
| `to` | Fecha final, incluida (`yyyy-MM-dd`) |
| `categoryId` | Solo los gastos de esa categoría |
| `paymentMethod` | Solo los gastos con ese método de pago |

Un `from` posterior a `to` responde 400; si son iguales se obtiene el gasto de ese día. El orden es por fecha descendente y, a igual fecha, por `id` descendente. Por ejemplo: `/api/expenses?from=2026-11-01&to=2026-11-30&paymentMethod=Card&page=1&pageSize=10`.

## Ingresos

Todas las rutas requieren token y solo ven los ingresos del usuario autenticado. Un ingreso ajeno responde 404, igual que uno inexistente.

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/incomes` | Lista los ingresos paginados y filtrados (200) |
| `GET` | `/api/incomes/{id}` | Devuelve un ingreso (200) |
| `POST` | `/api/incomes` | Crea un ingreso (201) |
| `PUT` | `/api/incomes/{id}` | Edita todos los campos de un ingreso (200) |
| `DELETE` | `/api/incomes/{id}` | Elimina un ingreso (204) |

Ejemplo de cuerpo para `POST` y `PUT`:

```json
{
  "amount": 12.5,
  "date": "2026-11-15",
  "source": "Salario",
  "description": "Pago mensual"
}
```

- `amount`: obligatorio, mayor que 0 y con hasta 2 decimales. Más decimales responde 400, no se redondea. La respuesta siempre lo devuelve con 2 decimales (`12.50`).
- `date`: obligatoria, formato `yyyy-MM-dd`. Se admiten fechas futuras.
- `source`: obligatoria, hasta 100 caracteres. Se recortan los espacios de los extremos y una fuente con solo espacios responde 400.
- `description`: opcional, hasta 200 caracteres. Se recortan los espacios de los extremos y una descripción vacía se guarda como `null`.

La respuesta incluye además `id`.

### Filtros del listado de ingresos

Además de `page` y `pageSize` (ver [Paginación](#paginación)), `GET /api/incomes` acepta filtros opcionales que se combinan entre sí:

| Parámetro | Descripción |
|---|---|
| `from` | Fecha inicial, incluida (`yyyy-MM-dd`) |
| `to` | Fecha final, incluida (`yyyy-MM-dd`) |

Un `from` posterior a `to` responde 400; si son iguales se obtienen los ingresos de ese día. El orden es por fecha descendente y, a igual fecha, por `id` descendente. Por ejemplo: `/api/incomes?from=2026-11-01&to=2026-11-30&page=1&pageSize=10`.

## Presupuestos

Todas las rutas requieren token y solo ven los presupuestos del usuario autenticado. Un presupuesto ajeno responde 404, igual que uno inexistente.

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/budgets` | Lista los presupuestos paginados y filtrados (200) |
| `GET` | `/api/budgets/{id}` | Devuelve un presupuesto (200) |
| `POST` | `/api/budgets` | Crea un presupuesto (201) |
| `PUT` | `/api/budgets/{id}` | Edita todos los campos de un presupuesto (200) |
| `DELETE` | `/api/budgets/{id}` | Elimina un presupuesto (204) |

Ejemplo de cuerpo para `POST` y `PUT`:

```json
{
  "categoryId": 1,
  "year": 2026,
  "month": 12,
  "limitAmount": 300.5
}
```

- `categoryId`: obligatorio y debe ser una categoría del usuario. Una inexistente o ajena responde 400 sin distinguir cuál es.
- `year`: obligatorio, de 2000 a 2100.
- `month`: obligatorio, de 1 a 12.
- `limitAmount`: obligatorio, mayor que 0 y con hasta 2 decimales. Más decimales responde 400, no se redondea. La respuesta siempre lo devuelve con 2 decimales (`300.50`).

Solo puede haber un presupuesto por categoría, año y mes: repetir la combinación responde 409, tanto al crear como al editar. Al editar se puede cambiar cualquiera de los cuatro campos. La respuesta incluye además `id` y `categoryName`.

### Filtros del listado de presupuestos

Además de `page` y `pageSize` (ver [Paginación](#paginación)), `GET /api/budgets` acepta filtros opcionales e independientes:

| Parámetro | Descripción |
|---|---|
| `year` | Solo los presupuestos de ese año |
| `month` | Solo los presupuestos de ese mes (1 a 12) |

Un `year` o `month` fuera de rango responde 400. El orden es por año descendente, mes descendente, nombre de categoría e `id`. Por ejemplo: `/api/budgets?year=2026&month=12&page=1&pageSize=10`.

## Resumen

Requiere token y solo calcula con los datos del usuario autenticado.

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/summary/{year}/{month}` | Devuelve el resumen de un mes (200) |

`year` va de 2000 a 2100 y `month` de 1 a 12; fuera de rango responde 400. Por ejemplo, `/api/summary/2026/11`:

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

Reglas de cálculo:

- El mes incluye desde el día 1 hasta el último día, ambos inclusive. Los movimientos del último día del mes anterior y del primero del siguiente no cuentan.
- `balance` es `totalIncomes` menos `totalExpenses` y puede ser negativo. Un mes sin movimientos devuelve todo en 0 y las listas vacías.
- `categories` incluye las categorías con gastos en el mes y las que tienen presupuesto, aunque no hayan gastado (`spent` en 0). Se ordena por gasto descendente y luego por nombre.
- Sin presupuesto del mes, `budget` y `usedPercentage` son `null`.
- `usedPercentage` es `spent / budget × 100`, redondeado a 2 decimales (el .5 sube).
- `isOverBudget` es verdadero solo si `spent` supera al presupuesto; gastar exactamente el presupuesto no es exceso. `overBudgetCategories` lista esas categorías con el mismo formato.

## Errores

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

## Datos de demo

En desarrollo la API siembra datos ficticios al arrancar para poder probar el resumen sin cargar nada a mano. La siembra está activa por `Seed:Enabled` en `backend/Silvern.Api/appsettings.Development.json`.

- Usuario: `demo@silvern.test`
- Contraseña: `Clave1234`
- Contenido: 5 categorías, y gastos, ingresos y presupuestos de los dos últimos meses. En el mes actual Alimentación supera su presupuesto.

Si el usuario demo ya existe no se vuelve a sembrar. Para empezar de cero, borra `silvern.db` y arranca de nuevo.

Para desactivar la siembra, pon `Seed:Enabled` en `false` en ese archivo o define la variable de entorno `Seed__Enabled=false`. Fuera de Development no hay siembra, porque `appsettings.json` no define `Seed:Enabled`.

## Estructura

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
