using TallerMecanico.Domain.Enums;

namespace TallerMecanico.Domain.Import;

/// <summary>
/// Fila del CSV de catálogo ya sanitizada y validada.
/// </summary>
/// <param name="LineNumber">Número de línea en el archivo original (1 = encabezado).</param>
/// <param name="Code">Código único del elemento.</param>
/// <param name="Description">Descripción.</param>
/// <param name="ItemType">Mano de obra o refacción.</param>
/// <param name="UnitPrice">Precio unitario.</param>
/// <param name="Stock">Existencia.</param>
public sealed record CatalogImportRow(
    int LineNumber,
    string Code,
    string Description,
    CatalogItemType ItemType,
    decimal UnitPrice,
    int Stock)
{
    /// <summary>
    /// Acción decidida por la reconciliación con SQL Server.
    /// </summary>
    public ImportAction Action { get; init; } = ImportAction.Insert;

    /// <summary>
    /// Precio actual en la base de datos (si el código ya existía).
    /// </summary>
    public decimal? CurrentPrice { get; init; }
}

/// <summary>
/// Entrada de la bitácora de auditoría de la importación.
/// </summary>
/// <param name="LineNumber">Línea del archivo donde ocurrió.</param>
/// <param name="Severity">Error (fila descartada) o advertencia (fila procesada).</param>
/// <param name="MessageKey">Clave de recurso localizable del mensaje (ej. <c>Csv_InvalidPrice</c>).</param>
/// <param name="Detail">Dato concreto que provocó el mensaje (valor, columna...).</param>
public sealed record ImportLogEntry(int LineNumber, LogSeverity Severity, string MessageKey, string Detail);

/// <summary>
/// Resultado de la fase de auditoría/sanitización del CSV.
/// </summary>
/// <param name="Rows">Filas válidas, sin duplicados (gana la última aparición).</param>
/// <param name="Log">Bitácora de errores y advertencias por número de línea.</param>
/// <param name="TotalLines">Número de líneas de datos leídas (sin encabezado ni vacías).</param>
public sealed record CsvAuditResult(
    IReadOnlyList<CatalogImportRow> Rows,
    IReadOnlyList<ImportLogEntry> Log,
    int TotalLines)
{
    /// <summary>Número de filas descartadas por error.</summary>
    public int ErrorCount => Log.Count(e => e.Severity == LogSeverity.Error);

    /// <summary>Número de advertencias.</summary>
    public int WarningCount => Log.Count(e => e.Severity == LogSeverity.Warning);
}

/// <summary>
/// Resumen de la sincronización aplicada en SQL Server.
/// </summary>
/// <param name="Inserted">Registros nuevos.</param>
/// <param name="Updated">Registros actualizados.</param>
/// <param name="Unchanged">Registros sin cambios.</param>
public sealed record ImportSummary(int Inserted, int Updated, int Unchanged);
