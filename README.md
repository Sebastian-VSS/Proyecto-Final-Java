# Sistema de Gestión para Taller Mecánico

[![Pruebas automatizadas](https://github.com/Sebastian-VSS/Proyecto-Final-Java/actions/workflows/pruebas.yml/badge.svg)](https://github.com/Sebastian-VSS/Proyecto-Final-Java/actions/workflows/pruebas.yml)

Aplicación de escritorio en **C# / Windows Forms** con **SQL Server** para administrar un taller mecánico: clientes y vehículos, agenda de órdenes de servicio por técnico, catálogo de servicios y refacciones, cálculo automático de costos, reportes y corte de caja. Funciona en español e inglés, y el idioma se cambia en tiempo real.

![Tablero de órdenes](docs/img/01-tablero.png)

## Funciones principales

- **Clientes y vehículos:** alta, edición, búsqueda en vivo y baja lógica con validaciones.
- **Órdenes de servicio:** agenda por técnico sin traslapes, ciclo de vida (pendiente → en proceso → finalizada / cancelada) y tablero con código de colores por urgencia.
- **Motor de cálculo:** descuentos por volumen y membresía, recargo express y fuera de horario, cobertura de garantía, tope de descuento e impuestos, todo configurable.
- **Catálogo:** importación masiva desde CSV con auditoría de errores línea por línea y reconciliación con la base de datos.
- **Reportes:** órdenes cerradas y corte de caja del día, exportables a CSV.
- **Configuración** en `appsettings.json`, editable desde la aplicación.

## Instalación

Para usar el sistema sin compilarlo, ejecute el instalador `TallerMecanico-Setup-1.0.0.exe`: incluye .NET, detecta SQL Server y puede crear la base de datos con datos de ejemplo. Los pasos están en el [Manual de instalación](docs/manual-instalacion.md). El instalador se genera con `installer\construir-instalador.ps1` (requiere [Inno Setup 6](https://jrsoftware.org/isinfo.php)).

## Inicio rápido (desde el código fuente)

Requisitos: Windows, [.NET SDK 10.0.400](https://dotnet.microsoft.com/download) o posterior y SQL Server Express.

```powershell
# 1. Crear la base de datos con datos de prueba
sqlcmd -S .\SQLEXPRESS -E -i database\TallerMecanicoDB.sql

# 2. Compilar y ejecutar
dotnet build TallerMecanico.sln
dotnet run --project src\TallerMecanico.UI

# 3. Ejecutar las pruebas (unitarias y de integración con LocalDB)
dotnet test TallerMecanico.sln

# 4. Pruebas con reporte HTML de resultados y de cobertura (en TestResults\)
powershell -ExecutionPolicy Bypass -File tests\ejecutar-pruebas.ps1 -Abrir
```

GitHub Actions ejecuta las mismas pruebas en cada push y en cada pull request ([`.github/workflows/pruebas.yml`](.github/workflows/pruebas.yml)).

En Visual Studio 2026, abra `TallerMecanico.sln`, establezca **TallerMecanico.UI** como proyecto de inicio y presione **F5**.

## Documentación

| Documento | Contenido |
|---|---|
| [Manual de instalación](docs/manual-instalacion.md) | Requisitos, instalación de SQL Server Express, uso del instalador, creación de la base de datos, desinstalación y solución de problemas. |
| [Manual técnico](docs/manual-tecnico.md) | Arquitectura por capas, POO, base de datos, retos lógicos, archivos JSON/CSV, eventos, pruebas y convenciones. |
| [Manual de usuario](docs/manual-usuario.md) | Uso de cada pantalla paso a paso, atajos de teclado y solución de problemas. |
| [Evidencia de pruebas automatizadas](docs/evidencia-pruebas.md) | Cómo se automatizaron las pruebas, reportes de resultados y cobertura, y ejecuciones en GitHub Actions. |

Las versiones en Word están en la carpeta [`docs/`](docs/): el manual de usuario, el manual técnico, la evidencia de pruebas automatizadas y el *Manual de instalación y descripción técnica*, que reúne el manual de instalación y el técnico en un solo documento.

## Estructura

```text
src/TallerMecanico.Domain/    Entidades, enumeraciones, objetos de valor e interfaces
src/TallerMecanico.Data/      Repositorios ADO.NET (SQL Server)
src/TallerMecanico.Services/  Reglas de negocio, retos lógicos, CSV y JSON
src/TallerMecanico.UI/        Aplicación Windows Forms
tests/TallerMecanico.Tests/   99 pruebas xUnit (unitarias e integración)
tests/ejecutar-pruebas.ps1    Pruebas con reportes de resultados y cobertura
.github/workflows/            Integración continua (GitHub Actions)
database/                     Script de la base de datos
installer/                    Instalador (Inno Setup) y creación de la base de datos
samples/                      CSV de ejemplo para la importación
docs/                         Manuales
```

## Equipo

| Integrante | Módulo |
|---|---|
| Sebastian | Clientes, vehículos, agenda y base de datos |
| Samuel | Catálogo, idiomas y tablero |
| Valeria | Órdenes de servicio y motor de cálculo |
