# Manual técnico — Sistema de Gestión para Taller Mecánico

**Versión del sistema:** 1.0.0

**Equipo de desarrollo:** Sebastian, Samuel y Valeria

**Repositorio:** <https://github.com/Sebastian-VSS/Proyecto-Final-Java>

---

## Contenido

1. [Introducción](#1-introducción)
2. [Requisitos y puesta en marcha](#2-requisitos-y-puesta-en-marcha)
3. [Estructura de la solución](#3-estructura-de-la-solución)
4. [Arquitectura por capas](#4-arquitectura-por-capas)
5. [Modelo de dominio y programación orientada a objetos](#5-modelo-de-dominio-y-programación-orientada-a-objetos)
6. [Base de datos](#6-base-de-datos)
7. [Capa de acceso a datos](#7-capa-de-acceso-a-datos)
8. [Servicios de negocio y validaciones](#8-servicios-de-negocio-y-validaciones)
9. [Retos lógicos](#9-retos-lógicos)
10. [Manejo de archivos: JSON y CSV](#10-manejo-de-archivos-json-y-csv)
11. [Interfaz gráfica, eventos e idiomas](#11-interfaz-gráfica-eventos-e-idiomas)
12. [Pruebas automatizadas](#12-pruebas-automatizadas)
13. [Control de versiones](#13-control-de-versiones)
14. [Convenciones de código](#14-convenciones-de-código)

---

## 1. Introducción

### 1.1 Propósito

El sistema administra la operación diaria de un taller mecánico: registro de clientes y sus vehículos, agenda de órdenes de servicio por técnico, catálogo de servicios y refacciones, cálculo automático del costo de cada orden, reportes y corte de caja.

Este manual describe cómo está construido el sistema, para que otro desarrollador pueda instalarlo, entenderlo, mantenerlo y extenderlo. Para el uso diario de las pantallas consulte el [Manual de usuario](manual-usuario.md).

### 1.2 Alcance funcional

| Módulo | Funciones principales | Responsable |
|---|---|---|
| Clientes, vehículos, agenda y base de datos | Alta, edición, búsqueda y baja lógica de clientes y vehículos; validación de agenda sin traslapes; script de base de datos | Sebastian |
| Catálogo, idiomas y tablero | Catálogo de servicios y refacciones, importación CSV con auditoría, tablero de órdenes con código de colores, cambio de idioma en tiempo real | Samuel |
| Órdenes de servicio y cálculos | Captura de órdenes, ciclo de vida (estatus), motor de cálculo de costos, reportes y corte de caja | Valeria |

### 1.3 Tecnologías

| Componente | Tecnología |
|---|---|
| Lenguaje | C# (versión más reciente del SDK, `LangVersion=latest`) |
| Plataforma | .NET 10 (`net10.0` en las bibliotecas, `net10.0-windows` en la interfaz) |
| Interfaz | Windows Forms |
| Base de datos | Microsoft SQL Server (Express o LocalDB) |
| Acceso a datos | ADO.NET con `Microsoft.Data.SqlClient` 8.0.0 |
| Configuración | JSON (`System.Text.Json`) |
| Pruebas | xUnit 2.9.3; cobertura con coverlet y ReportGenerator |
| Integración continua | GitHub Actions |
| Control de versiones | Git y GitHub |

---

## 2. Requisitos y puesta en marcha

### 2.1 Requisitos

| Requisito | Versión |
|---|---|
| Windows | 10 u 11 |
| .NET SDK | 10.0.400 o posterior de la misma serie (fijado en `global.json`) |
| SQL Server | SQL Server Express (instancia `.\SQLEXPRESS`) o cualquier edición compatible |
| SQL Server LocalDB | Solo para ejecutar las pruebas de integración (se instala con Visual Studio) |
| IDE (opcional) | Visual Studio 2026 (versión 18) con la carga de trabajo "Desarrollo de escritorio de .NET" |
| Inno Setup (opcional) | 6.x, solo para generar el instalador (punto 2.6) |

### 2.2 Crear la base de datos

El script [`database/TallerMecanicoDB.sql`](../database/TallerMecanicoDB.sql) crea la base `TallerMecanicoDB`, sus tablas, llaves, restricciones, índices y datos de prueba.

```powershell
sqlcmd -S .\SQLEXPRESS -E -i database\TallerMecanicoDB.sql
```

También puede abrirse en SQL Server Management Studio y ejecutarse con **F5**.

> **Advertencia:** si la base de datos ya existe, el script la **elimina y la vuelve a crear**. Las fechas de las órdenes de ejemplo se calculan a partir del día en que se ejecuta el script, para que el tablero siempre tenga información de "hoy" en una demostración.

### 2.3 Configurar la conexión

La cadena de conexión está en `src/TallerMecanico.UI/appsettings.json`:

```json
"ConnectionString": "Server=.\\SQLEXPRESS;Database=TallerMecanicoDB;Trusted_Connection=True;TrustServerCertificate=True"
```

Si el servidor tiene otro nombre, se cambia aquí o desde la pantalla **Configuración → Base de datos**, que además permite probar la conexión antes de guardar.

### 2.4 Compilar y ejecutar

Desde la línea de comandos, en la raíz del repositorio:

```powershell
dotnet build TallerMecanico.sln
dotnet run --project src\TallerMecanico.UI
```

Desde Visual Studio: abrir `TallerMecanico.sln`, confirmar que **TallerMecanico.UI** es el proyecto de inicio (aparece en negritas; si no, clic derecho → *Establecer como proyecto de inicio*) y presionar **F5**.

### 2.5 Ejecutar las pruebas

```powershell
dotnet test TallerMecanico.sln
```

Las pruebas de integración crean su propia base `TallerMecanicoDB_Tests` en LocalDB ejecutando el mismo script del punto 2.2. Para usar otro servidor se define la variable de entorno `TALLER_TEST_SERVER`:

```powershell
$env:TALLER_TEST_SERVER = '.\SQLEXPRESS'; dotnet test TallerMecanico.sln
```

Para obtener además los reportes HTML de resultados y de cobertura (carpeta `TestResults`), se usa el script de pruebas:

```powershell
powershell -ExecutionPolicy Bypass -File tests\ejecutar-pruebas.ps1 -Abrir
```

GitHub Actions ejecuta el mismo script en cada *push* y en cada *pull request* (`.github/workflows/pruebas.yml`).

### 2.6 Generar el instalador

El instalador para usuarios finales se genera con Inno Setup a partir de la carpeta `installer/`:

```powershell
powershell -ExecutionPolicy Bypass -File installer\construir-instalador.ps1
```

El script publica la aplicación autocontenida para Windows x64 (incluye .NET), compila `installer\TallerMecanico.iss` y deja en `installer\Output` el instalador `TallerMecanico-Setup-<versión>.exe` y el .ZIP de entrega. La versión sale de la propiedad `<Version>` del proyecto de la interfaz. El funcionamiento del instalador (detección de SQL Server, configuración de la cadena de conexión y creación de la base de datos) se describe en el [Manual de instalación](manual-instalacion.md), sección 11.

---

## 3. Estructura de la solución

```text
Proyecto-Final-Java/
├── .github/workflows/            Integración continua (GitHub Actions)
├── TallerMecanico.sln            Solución de Visual Studio
├── Directory.Build.props         Configuración común (nullable, documentación XML, versión)
├── global.json                   Versión del SDK de .NET
├── dotnet-tools.json             Herramientas locales de .NET (ReportGenerator)
├── database/
│   └── TallerMecanicoDB.sql      Creación de la base de datos y datos de prueba
├── samples/
│   └── catalogo_refacciones.csv  Archivo CSV de ejemplo (incluye errores a propósito)
├── docs/                         Esta documentación
├── installer/                    Instalador (Inno Setup) y script que crea la base de datos
├── src/
│   ├── TallerMecanico.Domain/    Entidades, enumeraciones, objetos de valor, contratos
│   ├── TallerMecanico.Data/      Repositorios ADO.NET para SQL Server
│   ├── TallerMecanico.Services/  Reglas de negocio, retos lógicos, CSV y JSON
│   └── TallerMecanico.UI/        Aplicación Windows Forms
└── tests/
    ├── ejecutar-pruebas.ps1      Ejecuta las pruebas y genera los reportes
    ├── cobertura.runsettings     Configuración de la medición de cobertura
    └── TallerMecanico.Tests/     Pruebas unitarias y de integración (xUnit)
```

| Proyecto | Tipo | Depende de | Contenido |
|---|---|---|---|
| `TallerMecanico.Domain` | Biblioteca | — | `Common/`, `Entities/`, `Enums/`, `ValueObjects/`, `Abstractions/` (interfaces de repositorio), `Validation/`, `Settings/`, `Import/` |
| `TallerMecanico.Data` | Biblioteca | Domain | `SqlConnectionFactory`, `SqlHelpers`, `Repositories/` |
| `TallerMecanico.Services` | Biblioteca | Domain | `Business/`, `Pricing/`, `Scheduling/`, `Csv/`, `Settings/` |
| `TallerMecanico.UI` | Ejecutable WinForms (`TallerMecanico.exe`) | Domain, Data, Services | `Forms/`, `Infrastructure/`, `Resources/` (textos en español e inglés e ícono de la aplicación), `appsettings.json` |
| `TallerMecanico.Tests` | Pruebas xUnit | Todos los anteriores | `Unit/`, `Integration/` |

---

## 4. Arquitectura por capas

### 4.1 Capas y dependencias

```text
┌───────────────────────────────────────────────────────────┐
│  TallerMecanico.UI  (Windows Forms)                       │
│  Formularios · Localizer · Dialogs · AppServices          │
└───────────────┬───────────────────────────┬───────────────┘
                │ usa                       │ crea (raíz de composición)
┌───────────────▼───────────────┐ ┌─────────▼───────────────┐
│  TallerMecanico.Services      │ │  TallerMecanico.Data    │
│  Reglas de negocio, cálculo,  │ │  Repositorios ADO.NET   │
│  agenda, CSV, configuración   │ │  (SQL Server)           │
└───────────────┬───────────────┘ └─────────┬───────────────┘
                │ depende de interfaces     │ implementa interfaces
┌───────────────▼───────────────────────────▼───────────────┐
│  TallerMecanico.Domain                                     │
│  Entidades · Enums · Objetos de valor · ICustomerRepository│
│  IServiceOrderRepository · ICatalogRepository · ...        │
└───────────────────────────────────────────────────────────┘
```

Reglas que respeta el código:

- **El dominio no depende de nadie.** Define las entidades y los contratos (`Abstractions/`) que las demás capas usan o implementan.
- **Los servicios dependen de interfaces, no de SQL Server.** `CustomerService`, `ServiceOrderService`, `CatalogService` y `ReportService` reciben repositorios por constructor (inyección de dependencias). Por eso las reglas de negocio se prueban con repositorios en memoria, sin base de datos.
- **Los formularios no acceden a la base de datos.** Solo llaman a servicios. La única excepción es *Probar conexión* en Configuración, que usa `SqlConnectionFactory` para validar una cadena todavía no guardada.
- **Raíz de composición única.** `UI/Infrastructure/AppServices.cs` crea una sola vez la configuración, los repositorios y los servicios, y los entrega a cada formulario.

### 4.2 Flujo de una operación: guardar una orden

1. `ServiceOrderForm` copia los datos de los controles a la entidad `ServiceOrder` y llama a `ServiceOrderService.SaveAsync`.
2. El servicio valida los campos (`ValidateFields`), el horario laboral y que el técnico no tenga otra orden en ese horario (`ScheduleValidator`, reto 1).
3. Calcula el costo con la estrategia del tipo de servicio (`ServicePricingFactory`, reto 3).
4. Llama a `IServiceOrderRepository.InsertAsync` o `UpdateAsync`; el repositorio guarda la orden y sus renglones en **una sola transacción**.
5. El servicio dispara el evento `OrderSaved`; el tablero (`MainForm`) está suscrito y se actualiza solo.
6. Si alguna regla falla se lanza `BusinessValidationException` con la lista de errores; `Dialogs` la muestra traducida al idioma activo.

---

## 5. Modelo de dominio y programación orientada a objetos

### 5.1 Jerarquía de entidades

```text
EntityBase (abstracta)                 Id, IsNew, igualdad por Id
├── Person (abstracta)                 FullName, Phone, ToString()
│   ├── Customer                       Email, Address, IsMember, IsActive, VehicleCount
│   └── Technician                     Specialty, IsActive
├── Vehicle                            Plate, Make, Model, Year, Vin, Color, DisplayName
├── CatalogItem                        Code, Description, ItemType, UnitPrice, Stock
├── ServiceOrder                       Cliente, vehículo, técnico, horario, estatus, renglones, costo
└── ServiceOrderLine                   Concepto, tipo, cantidad, precio unitario, LineTotal
```

### 5.2 Principios de POO aplicados

| Principio | Dónde se aplica |
|---|---|
| **Herencia** | `EntityBase` → `Person` → `Customer`/`Technician`; `LocalizedForm` → todos los formularios; `ServicePricingStrategy` → `Standard`, `Express`, `Warranty`. |
| **Polimorfismo** | `ServicePricingStrategy.ApplyRules` es abstracto y cada tipo de servicio lo redefine; `AppliesDiscountCap` es virtual y la garantía lo redefine. `LocalizedForm.ApplyLanguage` se redefine en cada formulario. `ToString`, `Equals` y `GetHashCode` se redefinen en las entidades. |
| **Encapsulamiento** | `ServiceOrder.Status` tiene `private set`: solo cambia con `ChangeStatus`, que valida la transición. El costo se guarda en el objeto de valor inmutable `CostBreakdown`. Los repositorios ocultan el SQL detrás de interfaces. |
| **Abstracción** | Interfaces de repositorio en `Domain/Abstractions`; `ISettingsService` para la configuración. |

### 5.3 Ciclo de vida de una orden

| Estatus actual | Puede pasar a |
|---|---|
| Pendiente | En proceso, Finalizada, Cancelada |
| En proceso | Pendiente, Finalizada, Cancelada |
| Finalizada | — (estado final) |
| Cancelada | — (estado final) |

Al pasar a *Finalizada* o *Cancelada* se registra la fecha de cierre (`ClosedAt`) y la orden ya no puede editarse.

### 5.4 Objetos de valor y enumeraciones

| Tipo | Descripción |
|---|---|
| `TimeSlot` | Intervalo `[inicio, fin)` de una cita. |
| `ScheduledSlot` | Cita existente de un técnico (folio + intervalo) usada por el reto 1. |
| `CostBreakdown` | Subtotal, descuentos, recargos, impuestos, total y lista de ajustes aplicados. |
| `CostAdjustment` | Regla aplicada (clave de texto), tasa e importe. |
| `CashCutLine` | Renglón del corte de caja por tipo de servicio. |
| `OrderStatus` | `Pending=1`, `InProgress=2`, `Completed=3`, `Cancelled=4` (se guarda como `TINYINT`). |
| `ServiceType` | `Standard=1`, `Express=2`, `Warranty=3`. |
| `CatalogItemType` | `Labor=1` (mano de obra), `Part=2` (refacción). |
| `OrderUrgency` | Color del tablero: retrasada, express, en proceso, inicia en menos de 1 h, programada, finalizada, cancelada. |

---

## 6. Base de datos

### 6.1 Tablas

| Tabla | Llave primaria | Relaciones | Notas |
|---|---|---|---|
| `Customers` | `CustomerId` (identidad) | — | `FullName` de 3 a 120 caracteres (CHECK); `IsActive` para baja lógica. |
| `Vehicles` | `VehicleId` | `CustomerId` → `Customers` | Año entre 1950 y 2100 (CHECK); placas únicas entre vehículos activos (índice filtrado). |
| `Technicians` | `TechnicianId` | — | Especialidad y estado activo. |
| `CatalogItems` | `CatalogItemId` | — | `Code` único; `ItemType` 1 o 2; precio y existencia no negativos. |
| `ServiceOrders` | `ServiceOrderId` (inicia en 1000) | `Customers`, `Vehicles`, `Technicians` | `ScheduledEnd > ScheduledStart`; estatus 1–4; tipo 1–3; importes calculados guardados. |
| `ServiceOrderLines` | `ServiceOrderLineId` | `ServiceOrders` (borrado en cascada), `CatalogItems` | Copia descripción, tipo y precio al momento de la orden; cantidad mayor que 0. |

### 6.2 Índices

| Índice | Propósito |
|---|---|
| `IX_Customers_FullName` | Búsqueda de clientes por nombre. |
| `UX_Vehicles_Plate_Active` | Impide placas repetidas entre vehículos activos (índice único filtrado `WHERE IsActive = 1`). |
| `IX_Vehicles_CustomerId` | Vehículos de un cliente. |
| `IX_ServiceOrders_Technician_Start` | Agenda de un técnico por día (reto 1); incluye `ScheduledEnd` y `Status`. |
| `IX_ServiceOrders_Status` | Órdenes abiertas para el tablero. |
| `IX_ServiceOrderLines_Order` | Renglones de una orden. |

### 6.3 Datos de prueba

El script inserta técnicos, 8 clientes, 10 vehículos, el catálogo base y 10 órdenes repartidas en antier, ayer, hoy y mañana (finalizadas, canceladas, en proceso y pendientes), con sus renglones.

---

## 7. Capa de acceso a datos

### 7.1 Componentes

| Clase | Responsabilidad |
|---|---|
| `SqlConnectionFactory` | Abre conexiones con la cadena vigente de la configuración y prueba la conexión (`TestConnectionAsync`). |
| `SqlHelpers` | Métodos de extensión para agregar parámetros tipados: `AddText`, `AddInt`, `AddByte`, `AddBool`, `AddDecimal`, `AddDateTime`. |
| `CustomerRepository`, `VehicleRepository`, `TechnicianRepository`, `CatalogRepository`, `ServiceOrderRepository` | Implementan las interfaces de `Domain/Abstractions`. |

### 7.2 Buenas prácticas aplicadas

- **Consultas parametrizadas:** todas las consultas usan parámetros (`@Id`, `@Term`, etc.) con tipo y tamaño explícitos. No hay SQL armado concatenando texto, lo que evita la inyección de SQL.
- **Bloques `using`:** cada `SqlConnection`, `SqlCommand`, `SqlDataReader` y `SqlTransaction` se libera con `using`, aunque ocurra una excepción.
- **Transacciones** con `Commit`/`Rollback` en las operaciones que modifican varias filas:

| Operación | Repositorio |
|---|---|
| Dar de baja un cliente junto con todos sus vehículos | `CustomerRepository.DeactivateAsync` |
| Guardar una orden nueva con sus renglones | `ServiceOrderRepository.InsertAsync` |
| Actualizar una orden (reemplaza sus renglones) | `ServiceOrderRepository.UpdateAsync` |
| Sincronizar el catálogo importado desde CSV | `CatalogRepository.UpsertBatchAsync` |

- **Baja lógica:** clientes y vehículos no se borran; se marcan con `IsActive = 0` para conservar el historial de órdenes.
- **Manejo de errores:** `SqlException` y errores de conexión se capturan y se muestran con un mensaje traducido (`Dialogs.Error`). Si no hay conexión al iniciar, la aplicación ofrece abrir la configuración en lugar de cerrarse.

---

## 8. Servicios de negocio y validaciones

### 8.1 Servicios

| Servicio | Operaciones |
|---|---|
| `CustomerService` | Buscar clientes, obtener vehículos, validar, guardar cliente o vehículo, dar de baja. |
| `ServiceOrderService` | Técnicos activos, órdenes abiertas o de un día, calcular costo, detectar traslapes, validar, guardar, cambiar estatus, calcular urgencia. Expone el evento `OrderSaved`. |
| `CatalogService` | Buscar en el catálogo, previsualizar una importación CSV (auditoría + reconciliación) y aplicarla. |
| `ReportService` | Órdenes cerradas entre dos fechas y corte de caja de un día agrupado por tipo de servicio. |
| `CsvExportService` | Exporta los reportes a CSV en UTF-8 con BOM (Excel muestra bien los acentos). |
| `JsonSettingsService` | Carga, valida y guarda `appsettings.json`. Expone el evento `SettingsChanged`. |

### 8.2 Reglas de validación

| Dato | Regla |
|---|---|
| Nombre del cliente | De 3 a 120 caracteres. |
| Teléfono | Exactamente 10 dígitos; no puede repetirse entre clientes activos. El campo solo acepta dígitos. |
| Correo | Opcional; si se captura, debe tener formato válido. |
| Domicilio | Máximo 200 caracteres. |
| Placas | De 5 a 10 caracteres: letras mayúsculas, dígitos o guion; únicas entre vehículos activos. |
| Marca y modelo | Obligatorios. |
| Año | Entre 1950 y el año actual + 1. |
| VIN | Opcional; si se captura, 17 caracteres sin I, O ni Q. |
| Orden de servicio | Cliente, vehículo y técnico obligatorios; diagnóstico de 5 a 1000 caracteres; al menos un renglón. |
| Horario de la orden | Fin posterior al inicio; una orden nueva no puede agendarse en el pasado; debe quedar dentro del horario de apertura (solo *Express* puede salir de él); sin traslape con otra orden del mismo técnico. |
| Configuración | Ver la sección 10.1. |

Todas las validaciones devuelven un `ValidationResult` con el campo y la clave del mensaje; la interfaz traduce la clave al idioma activo.

---

## 9. Retos lógicos

Cada reto está marcado en el código con el comentario `RETO LÓGICO` y tiene pruebas unitarias.

### 9.1 Reto 1 — Agenda sin traslapes

**Archivo:** `Services/Scheduling/ScheduleValidator.cs` · **Pruebas:** `ScheduleValidatorTests` (17 casos)

**Problema:** al agendar una orden, el técnico no puede tener otra cita que se encime.

**Algoritmo** (`FindConflict`): dos intervalos `[S, E)` y `[s, e)` se traslapan si `S < e` y `s < E`.

1. Se ordenan las citas existentes del técnico por hora de inicio.
2. Se recorren en orden; las que terminan antes o justo cuando empieza la nueva se ignoran.
3. En cuanto aparece una cita que inicia en o después del fin de la nueva, ninguna posterior puede traslaparse y el recorrido se detiene.
4. Cualquier otra cita cumple la condición y es el conflicto.

**Complejidad:** O(n log n) por el ordenamiento, más un recorrido lineal con salida temprana. Los extremos que solo se tocan (10:00–11:00 y 11:00–12:00) **no** son traslape.

La pantalla de orden ejecuta esta validación en vivo y muestra "Técnico disponible en ese horario" o la orden con la que choca.

### 9.2 Reto 2 — Auditoría y reconciliación del CSV de catálogo

**Archivos:** `Services/Csv/CatalogCsvAuditor.cs`, `CsvLineParser.cs`, `CsvSanitizer.cs` · **Pruebas:** `CsvTests` (27 casos)

**Fase 1 — Auditoría** (`CatalogCsvAuditor.Audit`):

- Lee el archivo línea por línea y **no se detiene** ante filas corruptas: cada problema se anota en una bitácora con su número de línea y severidad (*Error*: la fila se descarta; *Advertencia*: la fila se procesa).
- Detecta el separador (coma o punto y coma, como exporta Excel en español) y respeta campos entre comillas.
- Reconoce encabezados en español o inglés y en cualquier orden (`Codigo/Code/Clave/SKU`, `Descripcion/Nombre`, `Tipo`, `Precio`, `Existencia/Stock`). Si no hay encabezado, asume el orden estándar.
- Limpia los datos: quita espacios repetidos y caracteres inválidos, interpreta precios con `$` o separador de miles (`"1,320.00"`), recorta descripciones de más de 200 caracteres.
- Valida código, descripción, tipo (*Servicio*/*Refacción*), precio (de 0 a 999,999.99) y existencia (entero no negativo; vacía se toma como 0).
- Detecta códigos duplicados con un diccionario (búsqueda O(1)); conserva la última aparición.

**Fase 2 — Reconciliación** (`CatalogReconciler.Reconcile`): compara cada fila válida con lo que ya existe en SQL Server y decide la acción: **Nuevo** (insertar), **Actualizar** (cambió precio o datos) o **Sin cambios**. Al confirmar, todo se aplica en **una sola transacción**.

### 9.3 Reto 3 — Motor de cálculo polimórfico

**Archivo:** `Services/Pricing/ServicePricingStrategy.cs` · **Pruebas:** `PricingTests` (16 casos)

Se aplican los patrones **Template Method** y **Strategy**. La clase abstracta `ServicePricingStrategy.Calculate` fija el algoritmo y cada subclase redefine solo sus reglas:

1. Subtotal = suma de los renglones.
2. Reglas propias del tipo de servicio (`ApplyRules`, polimorfismo).
3. Tope de descuento: el descuento acumulado no puede pasar de `MaxDiscountRate` del subtotal (excepto en garantía, que no es un descuento comercial).
4. Impuesto sobre la base gravable = subtotal − descuentos + recargos.

| Estrategia | Reglas |
|---|---|
| `StandardServicePricing` | Descuento escalonado por volumen de refacciones (5, 10 o 20 piezas) + descuento por membresía sobre el resto. |
| `ExpressServicePricing` | Recargo express sobre el subtotal + recargo adicional si está fuera del horario de apertura + descuento por membresía (sin descuento por volumen). |
| `WarrantyServicePricing` | La garantía cubre un porcentaje de la mano de obra y de las refacciones; no aplica tope de descuento. |

`ServicePricingFactory.Create(tipo)` devuelve la estrategia correcta. Todas las tasas se leen de `appsettings.json`, así que se ajustan sin recompilar.

**Ejemplo (orden #1006 de los datos de prueba):** servicio *Express*, cliente con membresía, diagnóstico $450.00 + batería $2,350.00.

| Concepto | Cálculo | Importe |
|---|---|---|
| Subtotal | 450.00 + 2,350.00 | $2,800.00 |
| Recargo express | 25 % × 2,800.00 | +$700.00 |
| Descuento por membresía | 10 % × 2,800.00 | −$280.00 |
| Base gravable | 2,800.00 − 280.00 + 700.00 | $3,220.00 |
| Impuesto | 16 % × 3,220.00 | $515.20 |
| **Total** | | **$3,735.20** |

---

## 10. Manejo de archivos: JSON y CSV

### 10.1 Configuración JSON (`appsettings.json`)

| Clave | Valor predeterminado | Validación |
|---|---|---|
| `BusinessName` | Taller Mecánico El Pistón | Obligatorio, máximo 100 caracteres |
| `TaxRate` | 0.16 | Tasa entre 0 y 1 |
| `OpeningTime` / `ClosingTime` | 08:00 / 19:00 | La apertura debe ser anterior al cierre |
| `Currency` | MXN | Código de 3 letras |
| `DefaultLanguage` | es | `es` o `en` |
| `DefaultOrderDurationMinutes` | 60 | Entre 15 y 600 |
| `ConnectionString` | `.\SQLEXPRESS`, `TallerMecanicoDB` | Obligatoria |
| `Pricing.ExpressSurchargeRate` | 0.25 | Tasa entre 0 y 1 |
| `Pricing.AfterHoursSurchargeRate` | 0.15 | Tasa entre 0 y 1 |
| `Pricing.MemberDiscountRate` | 0.10 | Tasa entre 0 y 1 |
| `Pricing.WarrantyLaborCoverageRate` | 1.00 | Tasa entre 0 y 1 |
| `Pricing.WarrantyPartsCoverageRate` | 0.50 | Tasa entre 0 y 1 |
| `Pricing.MaxDiscountRate` | 0.30 | Tasa entre 0 y 1 |
| `Pricing.VolumeDiscountTiers` | 5 → 5 %, 10 → 8 %, 20 → 12 % | Cantidad mínima > 0 y tasa entre 0 y 1 |

**Comportamiento de `JsonSettingsService`:**

- Si el archivo no existe, lo crea con los valores predeterminados.
- Si está dañado (JSON inválido) o tiene valores fuera de rango, lo respalda como `appsettings.json.bak`, usa los valores predeterminados y avisa al usuario al iniciar.
- Al guardar, valida todo antes de escribir y dispara `SettingsChanged`; el tablero actualiza el nombre del taller y la moneda sin reiniciar. Si el archivo no es válido, no se modifica.
- **Ubicación:** junto al ejecutable si la carpeta permite escritura. Si la aplicación está instalada en una carpeta protegida (por ejemplo *Archivos de programa*), usa una copia en `%LocalAppData%\TallerMecanico\appsettings.json`.

### 10.2 Importación CSV del catálogo

Formato esperado ([`samples/catalogo_refacciones.csv`](../samples/catalogo_refacciones.csv)):

```text
Codigo,Descripcion,Tipo,Precio,Existencia
REF-ACE5,Aceite sintético 5W-30 (litro),Refacción,195.00,150
REF-FACE,Filtro de aceite,Refacción,$145.50,60
REF-FCOM,Filtro de combustible,Refacción,"1,320.00",15
```

El archivo de ejemplo incluye a propósito filas con errores (precio no numérico, descripción vacía, tipo desconocido, precio negativo, existencia decimal, código inválido y código repetido) para demostrar la auditoría del reto 2.

### 10.3 Exportación CSV

Desde **Reportes** se exportan las órdenes cerradas o el corte de caja. El archivo usa UTF-8 con BOM y escapa comas, comillas y saltos de línea (`CsvExportService.Escape`). Los encabezados se escriben en el idioma activo.

---

## 11. Interfaz gráfica, eventos e idiomas

### 11.1 Infraestructura de la interfaz

| Clase | Función |
|---|---|
| `LocalizedForm` | Formulario base: aplica el estilo común y se suscribe a `Localizer.LanguageChanged` para retraducirse. Cada formulario redefine `ApplyLanguage`. |
| `Localizer` | Lee los textos de `Resources/Strings.resx` (español) y `Strings.en.resx` (inglés), formatea moneda y traduce enumeraciones. |
| `Dialogs` | Cuadros de mensaje siempre traducidos (información, advertencia, confirmación, error, validación). |
| `ListItem<T>` | Elemento de combo que guarda el valor real y muestra el texto traducido. |
| `UiTheme` | Colores y tipografía comunes; colores del tablero con buen contraste. |
| `AppServices` | Raíz de composición (sección 4.1). |

### 11.2 Cambio de idioma en tiempo real

Al elegir otro idioma en el tablero, `Localizer.SetLanguage` cambia la cultura y dispara `LanguageChanged`. Todos los formularios abiertos se retraducen en ese momento: menús, etiquetas, encabezados de columna, estatus, tipos de servicio, formatos de fecha y moneda. No hace falta reiniciar. Los dos archivos de recursos tienen las mismas 313 claves.

### 11.3 Eventos utilizados

| Categoría | Eventos |
|---|---|
| Teclado | `KeyDown` (atajos en todos los formularios), `KeyPress` (el teléfono solo acepta dígitos) |
| Tabla (`DataGridView`) | `CellFormatting` (colores por urgencia, moneda), `CellValidating`, `CellDoubleClick`, `SelectionChanged`, `DataError` |
| Ciclo de vida | `Load`, `Shown` (prueba de conexión al iniciar), `FormClosing` (confirmar salida o cambios sin guardar) |
| Controles | `Click`, `TextChanged` (búsqueda y filtro en vivo), `SelectedIndexChanged`, `ValueChanged`, `Tick` (reloj y búsqueda diferida) |
| Eventos propios | `ServiceOrderService.OrderSaved`, `JsonSettingsService.SettingsChanged`, `Localizer.LanguageChanged` |

### 11.4 Atajos de teclado

| Pantalla | Atajo | Acción |
|---|---|---|
| Tablero | Ctrl+N | Nueva orden |
| Tablero | Ctrl+K / Ctrl+U / Ctrl+R | Clientes / Catálogo / Reportes |
| Tablero | Ctrl+, | Configuración |
| Tablero | F5 | Actualizar órdenes |
| Tablero | Ctrl+F | Ir al filtro rápido |
| Tablero | Esc | Limpiar el filtro |
| Tablero | Enter / doble clic | Abrir la orden seleccionada |
| Tablero | F1 | Acerca de |
| Clientes | Ctrl+N / Ctrl+S / Ctrl+F / Esc | Nuevo / Guardar / Buscar / Cerrar |
| Orden | Ctrl+S | Guardar orden |
| Orden | Enter / Supr | Agregar concepto / Quitar renglón |
| Catálogo | Ctrl+I / Esc | Importar CSV / Cerrar |

---

## 12. Pruebas automatizadas

Proyecto `tests/TallerMecanico.Tests` con xUnit: **99 casos, todos aprobados**.

| Tipo | Clase | Casos | Qué verifica |
|---|---|---|---|
| Unitaria | `CsvTests` | 27 | Separadores, comillas, limpieza, validaciones, duplicados, reconciliación (reto 2) |
| Unitaria | `ScheduleValidatorTests` | 17 | Traslapes, extremos que se tocan, horario laboral (reto 1) |
| Unitaria | `PricingTests` | 16 | Cada estrategia, escalones de volumen, tope de descuento, impuestos (reto 3) |
| Unitaria | `ServiceOrderDomainTests` | 9 | Transiciones de estatus, fecha de cierre, renglones repetidos o en cero, configuración inválida |
| Unitaria | `CustomerValidationTests` | 8 | Reglas de cliente y vehículo |
| Unitaria | `ServiceOrderServiceTests` | 4 | Guardado con totales y evento `OrderSaved`, conflicto de agenda, reprogramar la misma orden, datos faltantes |
| Unitaria | `DashboardAndCatalogTests` | 2 | Colores de urgencia del tablero, precio negativo en el catálogo |
| Integración | `CustomerIntegrationTests` | 7 | CRUD de clientes y vehículos en SQL Server, baja en transacción |
| Integración | `SettingsFileIntegrationTests` | 4 | Archivo inexistente, guardar y volver a leer, archivo dañado con respaldo, configuración inválida que no se guarda |
| Integración | `CatalogIntegrationTests` | 2 | Importación CSV de punta a punta; órdenes cerradas y corte de caja con los datos de prueba |
| Integración | `ServiceOrderIntegrationTests` | 2 | Orden con renglones en transacción; un renglón inválido revierte toda la orden (*rollback*) |
| Integración | `CsvFileIntegrationTests` | 1 | El CSV de ejemplo incluido produce filas válidas y bitácora |

`DatabaseFixture` crea la base `TallerMecanicoDB_Tests` con el mismo script de producción, así que las pruebas también validan el script `.sql`.

**Automatización y cobertura.** El script `tests/ejecutar-pruebas.ps1` ejecuta las pruebas, genera los reportes de resultados (TRX y HTML) y mide la cobertura con coverlet; ReportGenerator la convierte en un reporte HTML. La cobertura de las capas de dominio, datos y servicios es de 92.1 % de líneas, 82.7 % de ramas y 85 % de métodos. El flujo `.github/workflows/pruebas.yml` ejecuta el mismo script en GitHub Actions (Windows Server 2025 con LocalDB) en cada *push* y *pull request*, y guarda los reportes como artefacto. La evidencia completa está en el documento *Evidencia de pruebas automatizadas* ([`evidencia-pruebas.md`](evidencia-pruebas.md)).

---

## 13. Control de versiones

El repositorio está en GitHub y cada integrante trabajó su módulo en una rama propia que se integró a `main` mediante *pull request*:

| Rama | Integrante | Contenido |
|---|---|---|
| `Clientes,-agenda-y-BD---Sebastian` | Sebastian | Clientes, vehículos, agenda y base de datos |
| `Catálogo,-idioma-y-tablero---Samuel` | Samuel | Catálogo, idiomas y tablero (PR #1) |
| `Ordenes-de-servicio-y-calculos---Valeria` | Valeria | Órdenes de servicio y motor de cálculo (PR #2) |
| `Cambios-Generales---Todos` | Equipo | Correcciones generales y documentación (PR #3 en adelante) |

---

## 14. Convenciones de código

- **Nombres** según las convenciones de Microsoft: `PascalCase` para tipos, métodos y propiedades; `camelCase` para variables y parámetros; `_camelCase` para campos privados; interfaces con prefijo `I`; métodos asíncronos con sufijo `Async`.
- **Prefijos de controles** WinForms: `btn`, `lbl`, `txt`, `cmb`, `chk`, `dgv`, `dtp`, `grp`, `tab`, `mnu`, `tsb`.
- **Documentación XML** (`///`) en todo el código público. `GenerateDocumentationFile` está activo y la compilación no muestra ninguna advertencia CS1591, lo que confirma que no falta ningún comentario.
- **Tipos que aceptan null** activados (`Nullable=enable`) en toda la solución.
- **Textos de la interfaz** solo en los archivos `.resx`, nunca escritos directamente en el código.
- **Un archivo por responsabilidad**, agrupado por carpetas de tema.
