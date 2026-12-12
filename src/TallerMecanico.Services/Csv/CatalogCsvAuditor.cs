using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Import;

namespace TallerMecanico.Services.Csv;

/// <summary>
/// RETO LÓGICO 2 (fase 1) — Auditoría y sanitización del CSV de catálogo.
/// <para>
/// Recorre el archivo línea por línea, limpia caracteres inválidos, valida los tipos de datos
/// sin detenerse ante filas corruptas (cada problema se registra en la bitácora con su número de línea)
/// y detecta códigos duplicados en memoria con un diccionario (O(1) por búsqueda).
/// </para>
/// </summary>
public sealed class CatalogCsvAuditor
{
    /// <summary>Longitud máxima de la descripción (igual que la columna en SQL Server).</summary>
    public const int MaxDescriptionLength = 200;

    /// <summary>Precio máximo aceptado (protege contra errores de captura como 1250000).</summary>
    public const decimal MaxPrice = 999_999.99m;

    /// <summary>Encabezados reconocidos para cada columna (sin acentos, en mayúsculas).</summary>
    private static readonly Dictionary<string, string[]> _headerAliases = new()
    {
        ["CODE"] = ["CODIGO", "CODE", "CLAVE", "SKU"],
        ["DESCRIPTION"] = ["DESCRIPCION", "DESCRIPTION", "NOMBRE", "NAME"],
        ["TYPE"] = ["TIPO", "TYPE"],
        ["PRICE"] = ["PRECIO", "PRICE", "PRECIO UNITARIO", "UNIT PRICE"],
        ["STOCK"] = ["EXISTENCIA", "STOCK", "CANTIDAD", "QTY"]
    };

    /// <summary>
    /// Audita el contenido CSV.
    /// </summary>
    /// <param name="reader">Lector del archivo (el llamador lo libera).</param>
    /// <returns>Filas válidas sin duplicados y bitácora de errores/advertencias.</returns>
    public CsvAuditResult Audit(TextReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        List<ImportLogEntry> log = [];

        // Diccionario código → posición en la lista de filas: detecta duplicados en O(1)
        // y permite que la última aparición reemplace a la anterior conservando el orden original.
        Dictionary<string, int> indexByCode = new(StringComparer.OrdinalIgnoreCase);
        List<CatalogImportRow> rows = [];

        char delimiter = ',';
        Dictionary<string, int> columns = DefaultColumnMap();
        int lineNumber = 0;
        int dataLines = 0;
        bool headerResolved = false;
        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(CsvSanitizer.CleanText(line)))
            {
                continue; // Las líneas vacías no son errores.
            }

            // La primera línea con contenido define el delimitador y, si es encabezado, el orden de columnas.
            if (!headerResolved)
            {
                headerResolved = true;
                delimiter = CsvLineParser.DetectDelimiter(line);
                List<string> headerFields = CsvLineParser.Split(line, delimiter, out _);
                if (TryMapHeader(headerFields, out Dictionary<string, int>? mapped))
                {
                    columns = mapped;
                    continue;
                }

                log.Add(new ImportLogEntry(lineNumber, LogSeverity.Warning, "Csv_NoHeader", string.Empty));
            }

            dataLines++;
            CatalogImportRow? row = ParseRow(line, lineNumber, delimiter, columns, log);
            if (row is null)
            {
                continue; // Fila corrupta: ya quedó registrada en la bitácora; se continúa con la siguiente.
            }

            if (indexByCode.TryGetValue(row.Code, out int existingIndex))
            {
                // Duplicado dentro del mismo archivo: gana la última aparición.
                log.Add(new ImportLogEntry(lineNumber, LogSeverity.Warning, "Csv_DuplicateCode",
                    $"{row.Code} ({rows[existingIndex].LineNumber})"));
                rows[existingIndex] = row;
            }
            else
            {
                indexByCode[row.Code] = rows.Count;
                rows.Add(row);
            }
        }

        if (dataLines == 0)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_Empty", string.Empty));
        }

        return new CsvAuditResult(rows, log, dataLines);
    }

    /// <summary>
    /// Convierte y valida una línea. Devuelve <c>null</c> si la fila debe descartarse.
    /// </summary>
    private static CatalogImportRow? ParseRow(
        string line, int lineNumber, char delimiter, Dictionary<string, int> columns, List<ImportLogEntry> log)
    {
        List<string> fields = CsvLineParser.Split(line, delimiter, out bool unclosedQuote);
        if (unclosedQuote)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_UnclosedQuote", Truncate(line, 60)));
            return null;
        }

        int requiredColumns = columns.Where(c => c.Key != "STOCK").Max(c => c.Value) + 1;
        if (fields.Count < requiredColumns)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_ColumnCount", fields.Count.ToString()));
            return null;
        }

        // Una fila puede tener varios errores: se acumulan todos para que el usuario los corrija de una vez.
        bool isValid = true;

        string code = CsvSanitizer.NormalizeCode(fields[columns["CODE"]]);
        if (!CsvSanitizer.IsValidCode(code))
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_InvalidCode", code));
            isValid = false;
        }

        string description = CsvSanitizer.CleanText(fields[columns["DESCRIPTION"]]);
        if (description.Length == 0)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_EmptyDescription", code));
            isValid = false;
        }
        else if (description.Length > MaxDescriptionLength)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Warning, "Csv_DescriptionTruncated", code));
            description = description[..MaxDescriptionLength];
        }

        string rawType = fields[columns["TYPE"]];
        if (!CsvSanitizer.TryParseItemType(rawType, out CatalogItemType itemType))
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_InvalidType", CsvSanitizer.CleanText(rawType)));
            isValid = false;
        }

        string rawPrice = fields[columns["PRICE"]];
        if (!CsvSanitizer.TryParsePrice(rawPrice, out decimal price) || price <= 0 || price > MaxPrice)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_InvalidPrice", CsvSanitizer.CleanText(rawPrice)));
            isValid = false;
        }

        int stock = 0;
        int stockIndex = columns["STOCK"];
        string rawStock = stockIndex < fields.Count ? CsvSanitizer.CleanText(fields[stockIndex]) : string.Empty;
        if (rawStock.Length == 0)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Warning, "Csv_StockDefaulted", code));
        }
        else if (!CsvSanitizer.TryParseStock(rawStock, out stock) || stock < 0)
        {
            log.Add(new ImportLogEntry(lineNumber, LogSeverity.Error, "Csv_InvalidStock", rawStock));
            isValid = false;
        }

        return isValid
            ? new CatalogImportRow(lineNumber, code, description, itemType, Math.Round(price, 2), stock)
            : null;
    }

    /// <summary>
    /// Intenta reconocer la primera línea como encabezado y construir el mapa columna → índice.
    /// </summary>
    private static bool TryMapHeader(List<string> headerFields, out Dictionary<string, int> columns)
    {
        columns = [];
        for (int i = 0; i < headerFields.Count; i++)
        {
            string name = CsvSanitizer.RemoveDiacritics(CsvSanitizer.CleanText(headerFields[i])).ToUpperInvariant();
            foreach ((string key, string[] aliases) in _headerAliases)
            {
                if (aliases.Contains(name) && !columns.ContainsKey(key))
                {
                    columns[key] = i;
                }
            }
        }

        // Es encabezado si reconoce al menos las 4 columnas obligatorias.
        bool isHeader = columns.ContainsKey("CODE") && columns.ContainsKey("DESCRIPTION")
            && columns.ContainsKey("TYPE") && columns.ContainsKey("PRICE");
        if (isHeader && !columns.ContainsKey("STOCK"))
        {
            columns["STOCK"] = int.MaxValue; // Columna opcional ausente.
        }

        return isHeader;
    }

    /// <summary>Orden predeterminado cuando el archivo no tiene encabezado.</summary>
    private static Dictionary<string, int> DefaultColumnMap() => new()
    {
        ["CODE"] = 0,
        ["DESCRIPTION"] = 1,
        ["TYPE"] = 2,
        ["PRICE"] = 3,
        ["STOCK"] = 4
    };

    /// <summary>Recorta un texto largo para la bitácora.</summary>
    private static string Truncate(string text, int length) => text.Length <= length ? text : text[..length] + "…";
}

/// <summary>
/// RETO LÓGICO 2 (fase 2) — Reconciliación CSV ↔ SQL Server.
/// Decide, para cada fila válida, si se inserta, se actualiza el precio/datos o no cambia.
/// </summary>
public static class CatalogReconciler
{
    /// <summary>
    /// Compara las filas del archivo contra los registros existentes en la base de datos.
    /// </summary>
    /// <param name="rows">Filas auditadas (sin duplicados).</param>
    /// <param name="existing">Registros existentes indexados por código.</param>
    /// <returns>Filas con su acción decidida.</returns>
    public static IReadOnlyList<CatalogImportRow> Reconcile(
        IReadOnlyList<CatalogImportRow> rows, IReadOnlyDictionary<string, CatalogItem> existing)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(existing);

        // Un solo recorrido, O(n): cada búsqueda por código en el diccionario es O(1).
        List<CatalogImportRow> result = new(rows.Count);
        foreach (CatalogImportRow row in rows)
        {
            // Caso 1: el código no existe en la base, así que el concepto es nuevo.
            if (!existing.TryGetValue(row.Code, out CatalogItem? current))
            {
                result.Add(row with { Action = ImportAction.Insert, CurrentPrice = null });
                continue;
            }

            // Casos 2 y 3: el código ya existe. Se actualiza si cambió cualquier dato o si estaba dado
            // de baja; si todo es igual no se toca. Se guarda el precio actual para mostrar la diferencia.
            bool changed = current.UnitPrice != row.UnitPrice
                || current.Stock != row.Stock
                || current.ItemType != row.ItemType
                || !current.IsActive
                || !string.Equals(current.Description, row.Description, StringComparison.Ordinal);

            result.Add(row with
            {
                Action = changed ? ImportAction.Update : ImportAction.NoChange,
                CurrentPrice = current.UnitPrice
            });
        }

        return result;
    }
}
