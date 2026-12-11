using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Import;

namespace TallerMecanico.Domain.Abstractions;

/// <summary>Contrato de acceso a datos del catálogo de servicios y refacciones.</summary>
public interface ICatalogRepository
{
    /// <summary>Busca elementos por código o descripción.</summary>
    /// <param name="term">Texto a buscar; vacío devuelve todos.</param>
    /// <returns>Elementos activos.</returns>
    Task<IReadOnlyList<CatalogItem>> SearchAsync(string term);

    /// <summary>
    /// Devuelve los elementos existentes cuyos códigos están en la lista (para la reconciliación CSV).
    /// </summary>
    /// <param name="codes">Códigos a buscar.</param>
    /// <returns>Diccionario código → elemento.</returns>
    Task<IReadOnlyDictionary<string, CatalogItem>> GetByCodesAsync(IEnumerable<string> codes);

    /// <summary>
    /// Inserta o actualiza en bloque las filas importadas dentro de una sola transacción.
    /// Si cualquier fila falla se revierte todo.
    /// </summary>
    /// <param name="rows">Filas reconciliadas (Insert/Update).</param>
    /// <returns>Resumen de la sincronización.</returns>
    Task<ImportSummary> UpsertBatchAsync(IReadOnlyList<CatalogImportRow> rows);
}
