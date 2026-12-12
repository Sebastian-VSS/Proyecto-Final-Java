using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Import;
using TallerMecanico.Services.Csv;

namespace TallerMecanico.Services.Business;

/// <summary>
/// Lógica del catálogo: consulta y flujo de importación CSV (auditar → reconciliar → sincronizar).
/// </summary>
public sealed class CatalogService
{
    /// <summary>Repositorio del catálogo.</summary>
    private readonly ICatalogRepository _catalogRepository;
    /// <summary>Revisa y reconcilia los archivos CSV antes de importarlos (reto 2).</summary>
    private readonly CatalogCsvAuditor _auditor = new();

    /// <summary>
    /// Crea el servicio.
    /// </summary>
    /// <param name="catalogRepository">Repositorio del catálogo.</param>
    public CatalogService(ICatalogRepository catalogRepository) => _catalogRepository = catalogRepository;

    /// <summary>Busca elementos activos del catálogo.</summary>
    /// <param name="term">Texto a buscar.</param>
    /// <returns>Elementos encontrados.</returns>
    public Task<IReadOnlyList<CatalogItem>> SearchAsync(string term) => _catalogRepository.SearchAsync(term);

    /// <summary>
    /// Fase 1 y 2 de la importación: audita el archivo y decide la acción de cada fila
    /// comparando contra SQL Server. No modifica la base de datos (es la previsualización).
    /// </summary>
    /// <param name="filePath">Ruta del archivo CSV.</param>
    /// <returns>Resultado de auditoría con las filas reconciliadas.</returns>
    public async Task<CsvAuditResult> PreviewImportAsync(string filePath)
    {
        CsvAuditResult audit;

        // detectEncodingFromByteOrderMarks reconoce UTF-8/UTF-16 con BOM; sin BOM se asume UTF-8.
        using (StreamReader reader = new(filePath, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
        {
            audit = _auditor.Audit(reader);
        }

        if (audit.Rows.Count == 0)
        {
            return audit;
        }

        IReadOnlyDictionary<string, CatalogItem> existing =
            await _catalogRepository.GetByCodesAsync(audit.Rows.Select(r => r.Code));

        return audit with { Rows = CatalogReconciler.Reconcile(audit.Rows, existing) };
    }

    /// <summary>
    /// Fase 3: sincroniza en SQL Server las filas que requieren inserción o actualización (transacción única).
    /// </summary>
    /// <param name="rows">Filas reconciliadas.</param>
    /// <returns>Resumen de la sincronización.</returns>
    public async Task<ImportSummary> ApplyImportAsync(IReadOnlyList<CatalogImportRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        int unchanged = rows.Count(r => r.Action == ImportAction.NoChange);
        List<CatalogImportRow> pending = rows.Where(r => r.Action != ImportAction.NoChange).ToList();
        if (pending.Count == 0)
        {
            return new ImportSummary(0, 0, unchanged);
        }

        ImportSummary summary = await _catalogRepository.UpsertBatchAsync(pending);
        return summary with { Unchanged = unchanged };
    }
}
