using TallerMecanico.Data.Repositories;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Import;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Business;

namespace TallerMecanico.Tests.Integration;

/// <summary>
/// Pruebas de integración de la sincronización del catálogo desde CSV y de los reportes exportables.
/// </summary>
[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class CatalogIntegrationTests
{
    /// <summary>Base de datos de prueba compartida por las pruebas de la clase.</summary>
    private readonly DatabaseFixture _db;

    /// <summary>Recibe la base de datos de prueba.</summary>
    public CatalogIntegrationTests(DatabaseFixture db) => _db = db;

    /// <summary>Importa un CSV de punta a punta: inserta conceptos nuevos y actualiza precios en la base.</summary>
    [Fact]
    public async Task CsvImport_EndToEnd_InsertsAndUpdatesPrices()
    {
        string newCode = "IT-" + DatabaseFixture.Unique(6);
        string path = Path.Combine(Path.GetTempPath(), $"catalogo_{Guid.NewGuid():N}.csv");
        await File.WriteAllTextAsync(path, $"""
            Codigo,Descripcion,Tipo,Precio,Existencia
            {newCode},Refacción de integración,Refacción,123.45,7
            REF-LFRE,Líquido de frenos DOT4 (500 ml),Refacción,175.00,22
            MALA FILA SIN COLUMNAS
            """);
        CatalogService service = new(new CatalogRepository(_db.ConnectionFactory));

        CsvAuditResult preview = await service.PreviewImportAsync(path);
        ImportSummary summary = await service.ApplyImportAsync(preview.Rows);

        Assert.Equal(1, preview.ErrorCount);
        Assert.Equal(ImportAction.Insert, preview.Rows.Single(r => r.Code == newCode).Action);
        Assert.Equal(ImportAction.Update, preview.Rows.Single(r => r.Code == "REF-LFRE").Action);
        Assert.Equal((1, 1), (summary.Inserted, summary.Updated));
        Assert.Equal(175.00m, await _db.ScalarAsync<decimal>("SELECT UnitPrice FROM dbo.CatalogItems WHERE Code = N'REF-LFRE'"));

        // Reimportar el mismo archivo ya no cambia nada.
        CsvAuditResult second = await service.PreviewImportAsync(path);
        Assert.All(second.Rows, r => Assert.Equal(ImportAction.NoChange, r.Action));
        File.Delete(path);
    }

    /// <summary>Los reportes de órdenes cerradas y el corte de caja salen de los datos de ejemplo del script.</summary>
    [Fact]
    public async Task Reports_ClosedOrdersAndCashCut_ComeFromSeedData()
    {
        ReportService reports = new(new ServiceOrderRepository(_db.ConnectionFactory));
        DateTime yesterday = DateTime.Today.AddDays(-1);

        IReadOnlyList<ServiceOrder> closed = await reports.GetClosedOrdersAsync(yesterday, yesterday);
        IReadOnlyList<CashCutLine> cut = await reports.GetCashCutAsync(yesterday);

        Assert.All(closed, o => Assert.Equal(OrderStatus.Completed, o.Status));
        Assert.Equal(closed.Sum(o => o.Total), cut.Sum(c => c.Total));
        Assert.Contains(cut, c => c.ServiceType == ServiceType.Express);
    }
}
