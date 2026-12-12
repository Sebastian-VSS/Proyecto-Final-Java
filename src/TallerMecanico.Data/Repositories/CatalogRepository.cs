using System.Data;
using Microsoft.Data.SqlClient;
using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Import;

namespace TallerMecanico.Data.Repositories;

/// <summary>
/// Repositorio ADO.NET del catálogo de servicios y refacciones.
/// </summary>
public sealed class CatalogRepository : ICatalogRepository
{
    /// <summary>Columnas que leen todas las consultas del catálogo.</summary>
    private const string SelectColumns =
        "SELECT CatalogItemId, Code, Description, ItemType, UnitPrice, Stock, IsActive, UpdatedAt FROM dbo.CatalogItems";

    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _connectionFactory;

    /// <summary>
    /// Crea el repositorio.
    /// </summary>
    /// <param name="connectionFactory">Fábrica de conexiones.</param>
    public CatalogRepository(SqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<CatalogItem>> SearchAsync(string term)
    {
        const string sql = SelectColumns + """

            WHERE IsActive = 1 AND (@Term = N'' OR Code LIKE @Pattern OR Description LIKE @Pattern)
            ORDER BY ItemType, Code;
            """;

        term ??= string.Empty;
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddText("@Term", term.Trim(), 200);
        command.AddText("@Pattern", SqlHelpers.ToLikePattern(term), 210);

        List<CatalogItem> items = [];
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(Map(reader));
        }

        return items;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, CatalogItem>> GetByCodesAsync(IEnumerable<string> codes)
    {
        // Se envía la lista de códigos como un único parámetro separado por comas y se divide con
        // STRING_SPLIT en el servidor: una sola consulta parametrizada sin importar cuántos códigos haya.
        string joinedCodes = string.Join(',', codes.Distinct(StringComparer.OrdinalIgnoreCase));
        Dictionary<string, CatalogItem> result = new(StringComparer.OrdinalIgnoreCase);
        if (joinedCodes.Length == 0)
        {
            return result;
        }

        const string sql = SelectColumns + " WHERE Code IN (SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@Codes, ','));";
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Codes", SqlDbType.NVarChar, -1).Value = joinedCodes;

        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            CatalogItem item = Map(reader);
            result[item.Code] = item;
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<ImportSummary> UpsertBatchAsync(IReadOnlyList<CatalogImportRow> rows)
    {
        // Si el código existe se actualiza; si no, se inserta. Devuelve 1 = insertado, 2 = actualizado.
        const string sql = """
            UPDATE dbo.CatalogItems
            SET Description = @Description, ItemType = @ItemType, UnitPrice = @UnitPrice,
                Stock = @Stock, IsActive = 1, UpdatedAt = SYSDATETIME()
            WHERE Code = @Code;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dbo.CatalogItems (Code, Description, ItemType, UnitPrice, Stock)
                VALUES (@Code, @Description, @ItemType, @UnitPrice, @Stock);
                SELECT 1;
            END
            ELSE
                SELECT 2;
            """;

        int inserted = 0;
        int updated = 0;
        int unchanged = 0;

        using SqlConnection connection = await _connectionFactory.OpenAsync();

        // Toda la importación es atómica: si una fila falla, se revierte el lote completo.
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            foreach (CatalogImportRow row in rows)
            {
                if (row.Action == ImportAction.NoChange)
                {
                    unchanged++;
                    continue;
                }

                using SqlCommand command = new(sql, connection, transaction);
                command.AddText("@Code", row.Code, 20);
                command.AddText("@Description", row.Description, 200);
                command.AddByte("@ItemType", (byte)row.ItemType);
                command.AddDecimal("@UnitPrice", row.UnitPrice);
                command.AddInt("@Stock", row.Stock);

                int outcome = (int)(await command.ExecuteScalarAsync())!;
                if (outcome == 1)
                {
                    inserted++;
                }
                else
                {
                    updated++;
                }
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return new ImportSummary(inserted, updated, unchanged);
    }

    /// <summary>Convierte el registro actual del lector en una entidad.</summary>
    private static CatalogItem Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        Description = reader.GetString(2),
        ItemType = (CatalogItemType)reader.GetByte(3),
        UnitPrice = reader.GetDecimal(4),
        Stock = reader.GetInt32(5),
        IsActive = reader.GetBoolean(6),
        UpdatedAt = reader.GetDateTime(7)
    };
}