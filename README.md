# Sistema de Gestión para Taller Mecánico

Aplicación de escritorio en **C# / Windows Forms** con **SQL Server** para administrar un taller mecánico: clientes y vehículos, agenda de órdenes de servicio por técnico, catálogo de servicios y refacciones, cálculo automático de costos, reportes y corte de caja. Funciona en español e inglés, y el idioma se cambia en tiempo real.

![Tablero de órdenes](docs/img/01-tablero.png)

## Funciones principales

- **Clientes y vehículos:** alta, edición, búsqueda en vivo y baja lógica con validaciones.
- **Órdenes de servicio:** agenda por técnico sin traslapes, ciclo de vida (pendiente → en proceso → finalizada / cancelada) y tablero con código de colores por urgencia.
- **Motor de cálculo:** descuentos por volumen y membresía, recargo express y fuera de horario, cobertura de garantía, tope de descuento e impuestos, todo configurable.
- **Catálogo:** importación masiva desde CSV con auditoría de errores línea por línea y reconciliación con la base de datos.
- **Reportes:** órdenes cerradas y corte de caja del día, exportables a CSV.
- **Configuración** en `appsettings.json`, editable desde la aplicación.

## Inicio rápido

Requisitos: Windows, [.NET SDK 10.0.400](https://dotnet.microsoft.com/download) o posterior y SQL Server Express.

```powershell
# 1. Crear la base de datos con datos de prueba
sqlcmd -S .\SQLEXPRESS -E -i database\TallerMecanicoDB.sql

# 2. Compilar y ejecutar
dotnet build TallerMecanico.sln
dotnet run --project src\TallerMecanico.UI

# 3. Ejecutar las pruebas (unitarias y de integración con LocalDB)
dotnet test TallerMecanico.sln
```

En Visual Studio 2026, abra `TallerMecanico.sln`, establezca **TallerMecanico.UI** como proyecto de inicio y presione **F5**.

## Documentación

| Documento | Contenido |
|---|---|
| [Manual técnico](docs/manual-tecnico.md) | Arquitectura por capas, POO, base de datos, retos lógicos, archivos JSON/CSV, eventos, pruebas y convenciones. |
| [Manual de usuario](docs/manual-usuario.md) | Uso de cada pantalla paso a paso, atajos de teclado y solución de problemas. |

Las versiones en Word de ambos manuales están en la carpeta [`docs/`](docs/).

## Estructura

```text
src/TallerMecanico.Domain/    Entidades, enumeraciones, objetos de valor e interfaces
src/TallerMecanico.Data/      Repositorios ADO.NET (SQL Server)
src/TallerMecanico.Services/  Reglas de negocio, retos lógicos, CSV y JSON
src/TallerMecanico.UI/        Aplicación Windows Forms
tests/TallerMecanico.Tests/   99 pruebas xUnit (unitarias e integración)
database/                     Script de la base de datos
samples/                      CSV de ejemplo para la importación
docs/                         Manuales
```

## Equipo

| Integrante | Módulo |
|---|---|
| Sebastian | Clientes, vehículos, agenda y base de datos |
| Samuel | Catálogo, idiomas y tablero |
| Valeria | Órdenes de servicio y motor de cálculo |
