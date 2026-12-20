# 🐜 Hormiguita Express — Prueba Técnica Full Stack

Aplicación para la cadena de valor logística: **admisión, liquidación, facturación y consulta de envíos**.

- **Backend:** .NET 10 (LTS) · API REST · Arquitectura Hexagonal · EF Core + PostgreSQL · JWT · ProblemDetails · xUnit
- **Frontend:** Angular 22 · Standalone · DDD · Signals (`signal`, `computed`, `effect`) · Interceptores y Guards funcionales
- **Infraestructura:** Docker Compose (PostgreSQL + API + Frontend)

---

## 🔑 Usuarios de prueba (creados por Data Seeding)

| Usuario | Contraseña | Rol | Permisos |
|---|---|---|---|
| `operador` | `Hormiga2026*` | Operador | Registra envíos e imprime guías y facturas |
| `coordinador` | `Hormiga2026*` | Coordinador | Todo lo anterior + reporte de ventas |

Las contraseñas se guardan **hasheadas** (PBKDF2 con sal, de ASP.NET Core Identity). Nunca en texto plano.

---

## 📁 Estructura

```
backend/
  src/
    Hormiguita.Domain/          Reglas puras: entidades, calculadora, excepciones (sin dependencias)
    Hormiguita.Application/     Casos de uso, DTOs y puertos de entrada/salida (interfaces)
    Hormiguita.Infrastructure/  Adaptadores de salida: EF Core/PostgreSQL, JWT, hash, seeding
    Hormiguita.Api/             Adaptador de entrada: controllers, Swagger, seguridad, errores
  tests/
    Hormiguita.Domain.Tests/    Pruebas unitarias del núcleo (liquidación, límites, excepciones)
frontend/
  src/app/
    core/       Sesión (signals), interceptores, guards, layout, notificaciones
    shared/     Directiva de control de teclado, pipe de moneda COP
    domains/
      auth/       Login
      envios/     domain (modelos, cálculo, validaciones) · data-access (API) · feature (pantallas)
      reportes/   Grid de ventas
docker-compose.yml
```

---

## 🐳 Opción rápida: Docker

Requisito: **Docker Desktop**.

```bash
docker compose up --build
```

| Servicio | Dirección |
|---|---|
| Aplicación | http://localhost:4200 |
| Swagger | http://localhost:5080/swagger |
| PostgreSQL | `localhost:5433` (usuario y contraseña `postgres`) |

Para apagar: `Ctrl + C` y luego `docker compose down`.

---

## ▶️ Opción manual

### Requisitos
- .NET SDK 10
- Node.js 22.12+ (recomendado 24 LTS) y Angular CLI 22 (`npm install -g @angular/cli@22`)
- PostgreSQL en `localhost:5432` (usuario y contraseña `postgres`)
- Herramienta EF Core: `dotnet tool install --global dotnet-ef --version 10.0.*`

La cadena de conexión está en `backend/src/Hormiguita.Api/appsettings.json`.

### 1. Backend
```bash
cd backend
dotnet run --project src/Hormiguita.Api
```
Al arrancar, la API **aplica las migraciones** y ejecuta el **Data Seeding idempotente** (parámetros, rangos, 32 capitales y usuarios de prueba).

Swagger: http://localhost:5080/swagger → `POST /api/auth/login` → copiar el token → botón **Authorize**.

### 2. Pruebas unitarias
```bash
cd backend
dotnet test
```

### 3. Frontend
```bash
cd frontend
npm install
ng serve
```
Abrir http://localhost:4200

---

## 🧪 Escenario de sustentación: cambiar parámetros en vivo

Todos los valores del negocio están en la base de datos. Se pueden cambiar **sin recompilar ni reiniciar**:

```sql
SELECT * FROM parametros_tarifa;
SELECT * FROM rangos_valor_declarado ORDER BY desde;

UPDATE parametros_tarifa SET valor = 50000 WHERE codigo = 'TARIFA_BASE';
UPDATE rangos_valor_declarado SET porcentaje = 2.0 WHERE codigo = 'VD_01';
```

- La siguiente petición ya usa los valores nuevos (el repositorio no usa caché).
- Si se reinicia la API, el seeding **no** los restaura: solo inserta si el código no existe.

| Código | Valor inicial | Descripción |
|---|---|---|
| `TARIFA_BASE` | 45000 | Tarifa fija hasta el peso base (COP) |
| `PESO_BASE_KG` | 5 | Kilos incluidos en la tarifa base |
| `VALOR_KG_ADICIONAL` | 2000 | Valor por kilo adicional (COP) |
| `VOLUMEN_MAXIMO_M3` | 1.2 | Volumen máximo permitido |
| `VALOR_DECLARADO_MAXIMO` | 1500000 | Tope de valor declarado (COP) |
| `TASA_IVA` | 19 | IVA (%) |

---

## ✅ Validación contra los ejemplos del enunciado

| | Ejemplo 1 | Ejemplo 2 | Ejemplo 3 |
|---|---|---|---|
| Peso / Valor declarado | 4 kg / $80.000 | 8 kg / $600.000 | 15 kg / $1.200.000 |
| Valor bruto | $45.000,00 | $51.000,00 | $65.000,00 |
| Cargo valor declarado | $450,00 (1 %) | $1.275,00 (2,5 %) | $2.600,00 (4 %) |
| IVA 19 % | $8.635,50 | $9.932,25 | $12.844,00 |
| **Total** | **$54.085,50** | **$62.207,25** | **$80.444,00** |

Cubiertos por pruebas unitarias, junto con los rechazos: valor declarado > $1.500.000, volumen > 1,2 m³ y datos inválidos.

---

## 🌐 Endpoints

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| POST | `/api/auth/login` | Anónimo (máx. 5 intentos/min) | Emite el JWT |
| GET | `/api/configuracion/tarifas` | Autenticado | Parámetros vigentes desde la BD |
| GET | `/api/configuracion/ciudades` | Autenticado | Capitales de Colombia |
| POST | `/api/envios` | Autenticado | Registra la venta (recalcula en el Dominio) |
| GET | `/api/envios/{numeroRemesa}` | Autenticado | Detalle para guía y factura |
| GET | `/api/reportes/ventas` | Coordinador | Grid de ventas |

**Códigos HTTP:** 400 formato inválido · 401 sin token o vencido · 403 sin permiso · 404 no existe · 422 regla de negocio (volumen o tope) · 429 demasiados intentos · 500 error inesperado.
Todos responden en **ProblemDetails (RFC 7807)** con un campo `codigo` estable.

---

## 🏛️ Decisiones de arquitectura

1. **Hexagonal (Puertos y Adaptadores).** `Domain` no tiene dependencias. `Application` define puertos de entrada (casos de uso) y de salida (repositorios, token, hash). `Infrastructure` implementa los de salida y `Api` usa los de entrada. El mapeo de EF se hace con Fluent API, así el Dominio no conoce EF Core.
2. **Cero confianza en el cliente.** El frontend muestra una vista previa, pero `Envio.Registrar` siempre recalcula con la política leída de la BD. El DTO no recibe totales.
3. **Parámetros en BD, sin caché.** Tarifas, rangos, tope, volumen e IVA viven en `parametros_tarifa` y `rangos_valor_declarado`.
4. **Seeding idempotente solo-inserción.** Verifica existencia por código y nunca sobrescribe valores modificados.
5. **Consecutivo con SECUENCIA de PostgreSQL** (`seq_numero_remesa`, desde 1000001). Es atómica: evita números repetidos con ventas simultáneas, a diferencia de `MAX() + 1`.
6. **Liquidación guardada con el envío**, incluido el % de IVA aplicado: una factura antigua no cambia si mañana se modifica el IVA.
7. **Fracción de kilo = kilo completo** (`Math.Ceiling`): 5,2 kg → 1 kg adicional, práctica habitual en mensajería.
8. **Validación en dos capas.** DataAnnotations + `IValidatableObject` en los DTOs → 400. Topes que dependen de la BD → Dominio → 422. Las expresiones regulares viven en un solo lugar (`PatronesTexto`) y el frontend tiene la copia equivalente.
9. **Manejo global de excepciones** con `IExceptionHandler`. Los controllers no tienen `try/catch` y los errores 500 no exponen detalles internos.
10. **Ciclos de vida de DI.** Casos de uso, repositorios y DbContext: *Scoped*. Generador de tokens y hash: *Singleton* (sin estado). `TimeProvider` inyectado para poder probar fechas.
11. **Roles.** El reporte es solo para coordinadores (`[Authorize(Roles = ...)]` → 403). El guard de Angular es solo visual: la seguridad real está en el backend.
12. **Límite de intentos en el login.** 5 por minuto por IP con el Rate Limiting nativo de .NET → 429 + `Retry-After`, contra fuerza bruta.
13. **Frontend con Signals.** Sesión en un `signal` con un `effect` que la persiste y cierra la sesión al vencer el token (`sessionStorage`; en producción se evaluaría una cookie `HttpOnly` contra XSS). Formulario por pasos con estado en signals, liquidación en vivo con `computed` y control de teclado con una directiva.
14. **Docker Compose** con imágenes multi-stage y healthcheck de PostgreSQL: la API espera a que la base esté lista.
15. **.NET 10 LTS**, como exige el enunciado, por su soporte extendido.