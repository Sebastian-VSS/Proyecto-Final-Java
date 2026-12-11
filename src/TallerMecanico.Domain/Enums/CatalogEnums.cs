namespace TallerMecanico.Domain.Enums;

/// <summary>
/// Clasificación de un elemento del catálogo.
/// </summary>
public enum CatalogItemType : byte
{
    /// <summary>Mano de obra o servicio (afinación, alineación, diagnóstico...).</summary>
    Labor = 1,

    /// <summary>Refacción o insumo físico (filtros, balatas, aceite...).</summary>
    Part = 2
}

/// <summary>
/// Acción que la reconciliación CSV ↔ SQL Server decidió para una fila importada.
/// </summary>
public enum ImportAction
{
    /// <summary>El código no existe en la base de datos: se insertará.</summary>
    Insert,

    /// <summary>El código existe y el precio (o datos) cambió: se actualizará.</summary>
    Update,

    /// <summary>El código existe con los mismos datos: no se hace nada.</summary>
    NoChange
}

/// <summary>
/// Severidad de una entrada en la bitácora de importación.
/// </summary>
public enum LogSeverity
{
    /// <summary>Información o aviso; la fila sí se procesa.</summary>
    Warning,

    /// <summary>Error; la fila se descarta.</summary>
    Error
}
