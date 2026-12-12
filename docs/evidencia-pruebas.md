# Evidencia de pruebas automatizadas — Sistema de Gestión para Taller Mecánico

**Versión del sistema:** 1.0.0

**Equipo de desarrollo:** Sebastian, Samuel y Valeria

**Repositorio:** <https://github.com/Sebastian-VSS/Proyecto-Final-Java>

---

## Contenido

1. [Introducción](#1-introducción)
2. [Investigación: cómo automatizar pruebas unitarias en .NET](#2-investigación-cómo-automatizar-pruebas-unitarias-en-net)
3. [Herramientas utilizadas](#3-herramientas-utilizadas)
4. [Organización de las pruebas](#4-organización-de-las-pruebas)
5. [Cómo están escritas las pruebas](#5-cómo-están-escritas-las-pruebas)
6. [Automatización de la ejecución](#6-automatización-de-la-ejecución)
7. [Evidencia de ejecución local](#7-evidencia-de-ejecución-local)
8. [Evidencia de que las pruebas detectan errores](#8-evidencia-de-que-las-pruebas-detectan-errores)
9. [Evidencia de integración continua en GitHub Actions](#9-evidencia-de-integración-continua-en-github-actions)
10. [Resultados y cobertura](#10-resultados-y-cobertura)
11. [Cómo reproducir la evidencia](#11-cómo-reproducir-la-evidencia)
12. [Conclusiones](#12-conclusiones)

---

## 1. Introducción

Este documento presenta la evidencia de las pruebas automatizadas del *Sistema de Gestión para Taller Mecánico*. Explica qué se investigó para automatizar las pruebas unitarias, qué herramientas se eligieron, cómo están organizadas las pruebas, cómo se ejecutan sin intervención manual y cuáles fueron los resultados, tanto en la computadora de desarrollo como en el servidor de integración continua de GitHub.

| Indicador | Resultado |
|---|---|
| Pruebas automatizadas | **99** (83 unitarias y 16 de integración) en 12 clases |
| Pruebas aprobadas | **99 de 99 (100 %)** |
| Cobertura de líneas | **92.1 %** (883 de 958 líneas) |
| Cobertura de ramas | **82.7 %** (327 de 395 ramas) |
| Cobertura de métodos | **85 %** (137 de 161 métodos) |
| Tiempo de ejecución de las pruebas | Alrededor de 5 segundos |
| Integración continua | GitHub Actions en cada *push* y *pull request*; las ejecuciones #1 y #2 terminaron con éxito |

Todas las capturas se tomaron el 11 de diciembre de 2026 en Windows 11 con el SDK de .NET 10.0.400 y SQL Server LocalDB.

---

## 2. Investigación: cómo automatizar pruebas unitarias en .NET

### 2.1 Qué es una prueba automatizada

Una **prueba unitaria** es un método que ejecuta una parte pequeña del sistema (un método o una clase) con datos conocidos y comprueba que el resultado sea el esperado. Es **automatizada** porque una herramienta la descubre, la ejecuta y reporta si pasó o falló, sin que nadie tenga que abrir la aplicación y probar a mano. Así, cada vez que se cambia el código se puede volver a comprobar todo el sistema en segundos.

Las pruebas siguen el patrón **AAA**:

1. **Arrange (preparar):** se crean los datos de entrada.
2. **Act (actuar):** se llama al método que se quiere probar.
3. **Assert (verificar):** se compara el resultado con el valor esperado.

Además de las unitarias, el proyecto tiene **pruebas de integración**, que verifican varias piezas juntas con recursos reales: una base de datos SQL Server y archivos en disco.

### 2.2 Piezas necesarias para automatizar las pruebas

En .NET la automatización se arma con cuatro piezas:

| Pieza | Función | Opciones investigadas | Elegida |
|---|---|---|---|
| Marco de pruebas | Define cómo se escribe una prueba (atributos y aserciones) | xUnit, NUnit, MSTest | xUnit |
| Plataforma de ejecución | Descubre y ejecuta las pruebas desde la consola, Visual Studio o un servidor | VSTest (`Microsoft.NET.Test.Sdk`) con el adaptador del marco | VSTest + `xunit.runner.visualstudio` |
| Medición de cobertura | Registra qué líneas y ramas del código se ejecutaron durante las pruebas | coverlet, la cobertura integrada de Visual Studio | coverlet + ReportGenerator |
| Integración continua | Ejecuta las pruebas automáticamente en un servidor cada vez que se sube código | GitHub Actions, Azure Pipelines | GitHub Actions |

Con estas piezas, el comando `dotnet test` compila la solución, encuentra todas las pruebas y las ejecuta. Visual Studio usa la misma plataforma en su **Explorador de pruebas**, y GitHub Actions ejecuta el mismo comando en un servidor.

### 2.3 Comparación de marcos de pruebas

| Aspecto | xUnit | NUnit | MSTest |
|---|---|---|---|
| Prueba simple | `[Fact]` | `[Test]` | `[TestMethod]` |
| Prueba con varios datos | `[Theory]` + `[InlineData]` | `[TestCase]` | `[DataRow]` |
| Preparación antes de cada prueba | Constructor de la clase | `[SetUp]` | `[TestInitialize]` |
| Recurso compartido (por ejemplo, una base de datos) | `IClassFixture` / `ICollectionFixture` | `[OneTimeSetUp]` | `[ClassInitialize]` |
| Instancia de la clase de prueba | Una nueva por cada prueba | Una por clase (predeterminado) | Una nueva por cada prueba |
| Agrupar pruebas | `[Trait]` | `[Category]` | `[TestCategory]` |

Se eligió **xUnit** por estas razones:

- Crea una instancia nueva de la clase para cada prueba, así que una prueba no puede afectar a otra por datos que quedaron en memoria.
- `[Theory]` con `[InlineData]` permite probar muchos casos con un solo método. El proyecto tiene 99 casos escritos en 64 métodos.
- Soporta pruebas asíncronas (`async Task`), necesarias para los repositorios que consultan SQL Server.
- Los *fixtures* de colección permiten crear la base de datos de pruebas una sola vez y compartirla entre todas las pruebas de integración.
- Tiene plantilla oficial (`dotnet new xunit`) y funciona en Visual Studio, en la consola y en GitHub Actions sin configuración extra.

### 2.4 Medición de la cobertura

La **cobertura de código** indica qué porcentaje del código se ejecutó al correr las pruebas. Se mide en tres niveles:

- **Líneas:** cuántas líneas ejecutables se ejecutaron al menos una vez.
- **Ramas:** cuántos caminos posibles de cada `if`, `switch` u operador condicional se recorrieron.
- **Métodos:** cuántos métodos se llamaron al menos una vez.

Se usa **coverlet** (paquete `coverlet.collector`), que se activa con la opción `--collect "XPlat Code Coverage"` de `dotnet test` y genera un archivo en formato Cobertura (XML). Ese archivo no es cómodo de leer, por eso **ReportGenerator** lo convierte en un reporte HTML navegable, con el código fuente marcado en verde (ejecutado) y en rojo (no ejecutado). ReportGenerator se instaló como **herramienta local de .NET** (archivo `dotnet-tools.json`), de modo que cualquier integrante del equipo, o el servidor de integración continua, la obtiene con `dotnet tool restore` sin instalar nada a mano.

### 2.5 Integración continua con GitHub Actions

La **integración continua** consiste en compilar y probar el proyecto automáticamente cada vez que alguien sube cambios al repositorio. Si una prueba falla, el equipo se entera de inmediato y el error no llega a la rama principal.

GitHub Actions lee los flujos de trabajo escritos en YAML dentro de la carpeta `.github/workflows/` y los ejecuta en una máquina virtual nueva (*runner*) en cada evento configurado. Es gratuito para repositorios públicos como este. Se eligió la imagen **Windows Server 2025** (`windows-2025`) porque:

- La solución incluye un proyecto Windows Forms (`net10.0-windows`).
- La imagen trae Visual Studio con **SQL Server LocalDB**, que las pruebas de integración necesitan; LocalDB solo existe en Windows.

---

## 3. Herramientas utilizadas

| Herramienta | Versión | Uso en el proyecto |
|---|---|---|
| SDK de .NET | 10.0.400 (fijada en `global.json`) | Compilar y ejecutar las pruebas con `dotnet test` |
| xUnit | 2.9.3 | Marco de pruebas |
| xunit.runner.visualstudio | 3.1.4 | Adaptador para `dotnet test` y el Explorador de pruebas de Visual Studio |
| Microsoft.NET.Test.Sdk | 17.14.1 | Plataforma de ejecución de pruebas (VSTest) |
| coverlet.collector | 6.0.4 | Medición de la cobertura |
| ReportGenerator | 5.6.3 | Reporte HTML de cobertura (herramienta local en `dotnet-tools.json`) |
| SQL Server LocalDB | Incluido con Visual Studio | Base de datos de las pruebas de integración |
| PowerShell | 5.1 (Windows) o 7 (GitHub Actions) | Script que automatiza la ejecución y los reportes |
| GitHub Actions | Imagen `windows-2025` | Integración continua |

---

## 4. Organización de las pruebas

Las pruebas están en el proyecto `tests/TallerMecanico.Tests`, separado del código de la aplicación y dividido en dos carpetas:

```text
tests/
├── ejecutar-pruebas.ps1          Script que ejecuta las pruebas y genera los reportes
├── cobertura.runsettings         Qué ensamblados mide la cobertura
└── TallerMecanico.Tests/
    ├── Unit/                     Pruebas unitarias (sin base de datos ni archivos)
    ├── Integration/              Pruebas de integración (SQL Server y archivos)
    │   └── DatabaseFixture.cs    Crea la base TallerMecanicoDB_Tests una sola vez
    └── TestData.cs               Datos de apoyo compartidos
```

**Pruebas unitarias.** No usan base de datos ni archivos. Cuando una clase depende de un repositorio, la prueba le entrega una versión en memoria: por ejemplo, `ServiceOrderServiceTests` crea `ServiceOrderService` con `FakeOrderRepository`, `FakeTechnicianRepository` y `FakeSettings`. Esto es posible porque los servicios reciben sus dependencias por constructor. También el reloj se inyecta (`() => At(8)`), así el resultado no depende de la hora en que se ejecuten las pruebas.

**Pruebas de integración.** Están marcadas con `[Trait("Category", "Integration")]` y comparten el *fixture* `DatabaseFixture` mediante `[Collection]`. El *fixture* crea la base `TallerMecanicoDB_Tests` ejecutando el **mismo script** `database/TallerMecanicoDB.sql` que se entrega, por lo que las pruebas también validan el script. Cada prueba crea sus propios datos con valores únicos para no depender del orden de ejecución.

| Tipo | Clase | Métodos | Casos | Qué verifica |
|---|---|---|---|---|
| Unitaria | `CsvTests` | 12 | 27 | Separadores, comillas, limpieza, validaciones, duplicados y reconciliación del catálogo (reto lógico 2) |
| Unitaria | `ScheduleValidatorTests` | 10 | 17 | Traslapes de citas, extremos que se tocan y horario laboral (reto lógico 1) |
| Unitaria | `PricingTests` | 11 | 16 | Cada estrategia de cobro, escalones de volumen, tope de descuento e impuestos (reto lógico 3) |
| Unitaria | `ServiceOrderDomainTests` | 5 | 9 | Transiciones de estatus, fecha de cierre, renglones repetidos o en cero |
| Unitaria | `CustomerValidationTests` | 4 | 8 | Reglas de cliente y vehículo (nombre, teléfono, correo, placas, año, VIN) |
| Unitaria | `ServiceOrderServiceTests` | 4 | 4 | Guardado con totales y evento `OrderSaved`, conflicto de agenda, reprogramar la misma orden |
| Unitaria | `DashboardAndCatalogTests` | 2 | 2 | Colores de urgencia del tablero y precio negativo en el catálogo |
| Integración | `CustomerIntegrationTests` | 7 | 7 | Datos iniciales del script, alta y edición de clientes, búsqueda, baja lógica en transacción, intento de inyección SQL, placa duplicada y conflicto con la agenda real |
| Integración | `SettingsFileIntegrationTests` | 4 | 4 | Archivo de configuración inexistente, guardado y lectura, archivo dañado con respaldo, configuración inválida que no se guarda |
| Integración | `CatalogIntegrationTests` | 2 | 2 | Importación CSV de punta a punta; órdenes cerradas y corte de caja |
| Integración | `ServiceOrderIntegrationTests` | 2 | 2 | Orden con renglones en una transacción; un renglón inválido revierte toda la orden |
| Integración | `CsvFileIntegrationTests` | 1 | 1 | El CSV de ejemplo incluido produce filas válidas y bitácora |
| **Total** | **12 clases** | **64** | **99** | |

Los tres retos lógicos del proyecto tienen su propia clase de pruebas, y juntas suman 60 de los 99 casos.

---

## 5. Cómo están escritas las pruebas

### 5.1 Prueba con varios casos (`[Theory]`)

Un solo método verifica el descuento por volumen de refacciones sin descuento y en sus tres escalones. Cada `[InlineData]` es un caso independiente en los reportes:

```csharp
[Theory]
[InlineData(4, 0)]       // No alcanza el primer escalón.
[InlineData(5, 0.05)]    // Primer escalón exacto.
[InlineData(12, 0.08)]   // Segundo escalón.
[InlineData(25, 0.12)]   // Escalón más alto.
public void Standard_VolumeDiscount_UsesHighestReachedTier(int pieces, double expectedRate)
{
    CostBreakdown cost = Calculate(ServiceType.Standard, false, _inHours, Labor(500), Part(100, pieces));

    decimal expected = Math.Round(pieces * 100m * (decimal)expectedRate, 2);
    Assert.Equal(expected, cost.DiscountAmount);
}
```

### 5.2 Prueba de un caso concreto (`[Fact]`)

El comentario documenta el cálculo esperado, así cualquiera puede comprobar el resultado a mano:

```csharp
[Fact]
public void Standard_MemberDiscount_AppliesAfterVolumeDiscount()
{
    // Refacciones: 10 × 100 = 1000 → 8 % = 80. Base para membresía: 1500 − 80 = 1420 → 10 % = 142.
    CostBreakdown cost = Calculate(ServiceType.Standard, true, _inHours, Labor(500), Part(100, 10));

    Assert.Equal(222m, cost.DiscountAmount);
    Assert.Contains(cost.Adjustments, a => a.RuleKey == "Rule_VolumeDiscount" && a.Amount == -80m);
    Assert.Contains(cost.Adjustments, a => a.RuleKey == "Rule_MemberDiscount" && a.Amount == -142m);
}
```

### 5.3 Prueba de integración con SQL Server

Comprueba que, si un renglón de la orden no se puede guardar, la transacción revierte también el encabezado y la base queda igual que antes:

```csharp
[Fact]
public async Task ServiceOrder_InvalidLine_RollsBackHeader()
{
    (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();
    int before = await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.ServiceOrders");
    // ... se arma una orden válida con un renglón que apunta a un concepto inexistente ...
    order.AddLine(new ServiceOrderLine { CatalogItemId = 999_999, Description = "No existe", Quantity = 1, UnitPrice = 1 });

    await Assert.ThrowsAnyAsync<Exception>(() => _orders.InsertAsync(order));

    Assert.Equal(before, await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.ServiceOrders"));
}
```

---

## 6. Automatización de la ejecución

### 6.1 Script `tests/ejecutar-pruebas.ps1`

Un solo comando ejecuta todas las pruebas y genera todos los reportes:

```powershell
powershell -ExecutionPolicy Bypass -File tests\ejecutar-pruebas.ps1
```

El script hace lo siguiente:

1. Vacía la carpeta `TestResults` para que los reportes correspondan solo a esta ejecución.
2. Ejecuta `dotnet test`, que compila la solución, ejecuta las 99 pruebas y mide la cobertura con coverlet.
3. Genera el reporte HTML de cobertura con ReportGenerator.
4. Lee el archivo de resultados (TRX) y el resumen de cobertura, y muestra un resumen en la consola: en verde si todo pasó y en rojo si alguna prueba falló.
5. En GitHub Actions, además, publica el resultado como resumen y anotación de la ejecución, y una anotación de error por cada prueba fallida.
6. Termina con el mismo código de salida que `dotnet test`: **0** si todas las pruebas pasan y **1** si alguna falla. Así el servidor de integración continua marca la ejecución como fallida.

| Parámetro | Efecto |
|---|---|
| `-SoloUnitarias` | Omite las pruebas de integración (no necesita SQL Server) |
| `-Servidor ".\SQLEXPRESS"` | Usa otro servidor para las pruebas de integración (por omisión, LocalDB) |
| `-Configuracion Release` | Compila en modo Release (lo usa GitHub Actions) |
| `-Abrir` | Abre los dos reportes HTML en el navegador al terminar |

| Archivo generado | Contenido |
|---|---|
| `TestResults\resultados.trx` | Resultados en el formato de Visual Studio |
| `TestResults\resultados.html` | Reporte de resultados para el navegador |
| `TestResults\<id>\coverage.cobertura.xml` | Datos de cobertura en formato Cobertura |
| `TestResults\cobertura\index.html` | Reporte de cobertura navegable |

La carpeta `TestResults` está excluida del repositorio en `.gitignore`, porque se genera en cada ejecución.

### 6.2 Configuración de la cobertura

El archivo `tests/cobertura.runsettings` indica a coverlet que mida solo el código del sistema (`TallerMecanico.Domain`, `TallerMecanico.Data` y `TallerMecanico.Services`) y no el de las pruebas. También excluye el código que genera el compilador y las propiedades automáticas, que no tienen lógica que probar. La interfaz gráfica (`TallerMecanico.UI`) no se mide: el proyecto de pruebas no la referencia, porque los formularios solo invocan la lógica que vive en las capas medidas.

### 6.3 Flujo de GitHub Actions

El archivo `.github/workflows/pruebas.yml` define el flujo **Pruebas automatizadas**. Se ejecuta en cada *push* a cualquier rama, en cada *pull request* hacia `main` y de forma manual desde la pestaña *Actions* (*Run workflow*).

| Paso | Qué hace |
|---|---|
| Obtener el código | Descarga el repositorio en el *runner* (`actions/checkout@v7`) |
| Instalar .NET | Instala la versión del SDK fijada en `global.json` (`actions/setup-dotnet@v6`) |
| Iniciar SQL Server LocalDB | Crea e inicia la instancia `MSSQLLocalDB` para las pruebas de integración |
| Compilar la solución | `dotnet build TallerMecanico.sln -c Release` |
| Ejecutar las pruebas y medir la cobertura | El mismo script `tests/ejecutar-pruebas.ps1` que se usa en local |
| Guardar los reportes | Sube el artefacto `reportes-de-pruebas` (TRX, HTML y cobertura) por 30 días, aunque haya pruebas fallidas (`actions/upload-artifact@v7`) |

El flujo solo tiene permiso de lectura sobre el repositorio y un límite de 20 minutos. El README muestra un distintivo con el estado de la última ejecución.

---

## 7. Evidencia de ejecución local

### 7.1 Ejecución en la consola

Resultado de `.\tests\ejecutar-pruebas.ps1` en PowerShell. Se ven las últimas pruebas ejecutadas, el resumen de `dotnet test` (**total: 99, con errores: 0, correcto: 99**) y el resumen del script con la cobertura:

![Ejecución del script de pruebas en la consola](img/pruebas-01-consola.png)

### 7.2 Reporte de resultados

`TestResults\resultados.html` muestra el total de pruebas, cuántas pasaron, el porcentaje de éxito, la duración y la lista de cada caso con su tiempo. Los casos de `[Theory]` aparecen con sus datos de entrada:

![Reporte HTML de resultados de las pruebas](img/pruebas-02-resultados.png)

### 7.3 Reporte de cobertura

Resumen general de `TestResults\cobertura\index.html`: 3 ensamblados, 41 clases, 92 % de líneas y 82 % de ramas cubiertas:

![Resumen del reporte de cobertura](img/pruebas-03-cobertura-resumen.png)

Cobertura por ensamblado y por clase. En la capa de datos, seis de los siete componentes tienen el 100 % de sus líneas cubiertas:

![Tabla de cobertura por clase](img/pruebas-04-cobertura-tabla.png)

Detalle de una clase: `ScheduleValidator` (reto lógico 1) tiene el 100 % de sus líneas y el 90.9 % de sus ramas cubiertas, con las métricas de cada método:

![Detalle de cobertura de ScheduleValidator](img/pruebas-05-cobertura-clase.png)

El reporte marca cada línea del código fuente. El número a la izquierda indica cuántas veces se ejecutó la línea durante las pruebas; las líneas en verde se ejecutaron:

![Código fuente con las líneas cubiertas](img/pruebas-06-cobertura-codigo.png)

---

## 8. Evidencia de que las pruebas detectan errores

Para comprobar que las pruebas realmente protegen el código, en una **copia temporal** del proyecto se introdujo a propósito un error de límite en el descuento por volumen (`ServicePricingStrategy.cs`, línea 113):

```csharp
// Código correcto
.Where(t => quantity >= t.MinQuantity)

// Código con el error introducido
.Where(t => quantity > t.MinQuantity)
```

Los escalones son de 5, 10 y 20 piezas (5 %, 8 % y 12 %). Con el error, un cliente que compra **exactamente** la cantidad de un escalón recibe el descuento del escalón anterior. Las pruebas detectaron el problema de inmediato:

| Prueba que falló | Esperado | Obtenido | Motivo |
|---|---|---|---|
| `Standard_VolumeDiscount_UsesHighestReachedTier` (5 piezas) | 25.00 | 0 | 5 piezas ya no alcanzan el primer escalón |
| `Standard_MemberDiscount_AppliesAfterVolumeDiscount` | 222 | 195.00 | 10 piezas reciben 5 % en lugar de 8 % |

En la consola el resumen aparece en rojo (**97 correctas, 2 fallidas**) y el script termina con código de salida 1:

![Ejecución con el error introducido](img/pruebas-07-error-consola.png)

El reporte HTML lista las pruebas fallidas con el valor esperado, el valor obtenido y la línea exacta de la prueba:

![Reporte HTML con las pruebas fallidas](img/pruebas-08-error-reporte.png)

El error solo existió en la copia temporal; el código del repositorio no se modificó. En GitHub Actions, ese código de salida marcaría la ejecución como fallida y el script agregaría una anotación de error por cada prueba fallida.

---

## 9. Evidencia de integración continua en GitHub Actions

### 9.1 Ejecución del flujo

Ejecución **#2** del flujo *Pruebas automatizadas* para el commit `9d8e9cd` de la rama `Cambios-Generales---Todos`: estado **Success**, duración total de 1 min 32 s y un artefacto con los reportes. La anotación *Resultado de las pruebas* confirma que en el servidor de GitHub se ejecutaron las **99 pruebas, 99 correctas y 0 fallidas**, incluidas las de integración con LocalDB:

![Resumen de la ejecución en GitHub Actions](img/pruebas-09-github-ejecucion.png)

Enlace: <https://github.com/Sebastian-VSS/Proyecto-Final-Java/actions/runs/48913742473>

La cobertura en GitHub (91.8 % de líneas y 84.4 % de ramas) difiere un poco de la local (92.1 % y 82.7 %), porque el servidor compila en modo **Release**: las optimizaciones del compilador cambian cuántas líneas y ramas se pueden medir. Las pruebas ejecutadas y sus resultados son los mismos.

### 9.2 Pasos del trabajo

Todos los pasos del trabajo *Compilar y probar* terminaron correctamente:

![Pasos del trabajo en GitHub Actions](img/pruebas-10-github-pasos.png)

### 9.3 Historial de ejecuciones

Cada *push* genera una ejecución nueva. Las dos ejecuciones del flujo terminaron con éxito:

![Historial de ejecuciones del flujo](img/pruebas-11-github-historial.png)

### 9.4 Distintivo en el README

El README del repositorio muestra el estado de las pruebas con un distintivo que GitHub actualiza después de cada ejecución:

![Distintivo de pruebas en el README](img/pruebas-12-github-distintivo.png)

---

## 10. Resultados y cobertura

| Ensamblado | Líneas cubiertas | Cobertura de líneas | Cobertura de ramas |
|---|---|---|---|
| `TallerMecanico.Data` | 132 de 136 | 97 % | 83.3 % (10 de 12) |
| `TallerMecanico.Domain` | 130 de 146 | 89 % | 57.5 % (23 de 40) |
| `TallerMecanico.Services` | 621 de 676 | 91.8 % | 85.7 % (294 de 343) |
| **Total** | **883 de 958** | **92.1 %** | **82.7 % (327 de 395)** |

Observaciones:

- Los retos lógicos 1 y 3 tienen el 100 % de sus líneas cubiertas: `ScheduleValidator` (agenda) y todas las clases del motor de cálculo (`ServicePricingStrategy`, `StandardServicePricing`, `ExpressServicePricing`, `WarrantyServicePricing` y `ServicePricingFactory`). En el reto 2, `CsvSanitizer` y `CatalogReconciler` tienen el 100 %, `CsvLineParser` el 95.3 % y `CatalogCsvAuditor` el 93.1 %.
- Los cinco repositorios de SQL Server tienen el 100 % de sus líneas cubiertas gracias a las pruebas de integración. Solo con las pruebas unitarias (`-SoloUnitarias`) la cobertura de líneas es de 66.3 %; las de integración la elevan a 92.1 %.
- Las clases con menos cobertura son `EntityBase` (12.5 %), `SqlConnectionFactory` (50 %), `CsvAuditResult` (50 %), `CsvExportService` (62.6 %) y `CatalogService` (66.6 %). Son áreas a reforzar con pruebas adicionales; no tienen pruebas fallidas.

---

## 11. Cómo reproducir la evidencia

**Requisitos:** SDK de .NET 10.0.400 o posterior de la misma banda (`global.json`) y SQL Server LocalDB, que se instala con Visual Studio. Para usar otro servidor se agrega `-Servidor ".\SQLEXPRESS"`.

Desde la carpeta del repositorio:

```powershell
dotnet tool restore
powershell -ExecutionPolicy Bypass -File tests\ejecutar-pruebas.ps1 -Abrir
```

Solo las pruebas unitarias (no necesitan SQL Server):

```powershell
powershell -ExecutionPolicy Bypass -File tests\ejecutar-pruebas.ps1 -SoloUnitarias
```

Desde Visual Studio: menú **Prueba → Ejecutar todas las pruebas** (Ctrl+R, A); los resultados aparecen en el **Explorador de pruebas**.

En GitHub las pruebas se ejecutan solas en cada *push*. Para lanzarlas a mano: pestaña **Actions** → **Pruebas automatizadas** → **Run workflow**. Los reportes de cada ejecución se descargan desde la sección *Artifacts* de la ejecución.

---

## 12. Conclusiones

- Las pruebas unitarias en .NET se automatizan combinando un marco de pruebas (xUnit), la plataforma VSTest (`dotnet test`), una herramienta de cobertura (coverlet y ReportGenerator) y un servidor de integración continua (GitHub Actions).
- El sistema cuenta con 99 pruebas automatizadas que pasan en su totalidad, con 92.1 % de cobertura de líneas en las capas de dominio, datos y servicios.
- Un solo script ejecuta las pruebas y genera los reportes de resultados y de cobertura, y es el mismo que usa el servidor de integración continua.
- La prueba con un error introducido demostró que las pruebas detectan un cambio incorrecto en una sola condición y señalan la causa exacta.
- GitHub Actions ejecuta todas las pruebas, incluidas las de integración con SQL Server, en cada cambio que se sube al repositorio, de modo que ningún error pasa desapercibido antes de integrarse a `main`.
