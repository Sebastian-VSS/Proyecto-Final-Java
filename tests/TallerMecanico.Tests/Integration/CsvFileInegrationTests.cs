using System.Text;
using TallerMecanico.Services.Csv;

namespace TallerMecanico.Tests.Integration;

/// <summary>
/// Prueba de integración con el sistema de archivos: lectura del CSV de ejemplo que se entrega con el proyecto.
/// </summary>
[Trait("Category", "Integration")]
public sealed class CsvFileIntegrationTests
{
    /// <summary>El CSV de ejemplo del proyecto produce filas válidas y una bitácora con sus errores intencionales.</summary>
    [Fact]
    public void SampleCsv_ShippedWithProject_ProducesRowsAndAuditLog()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "catalogo_refacciones.csv");
        using StreamReader reader = new(path, Encoding.UTF8);

        var result = new CatalogCsvAuditor().Audit(reader);

        Assert.True(result.Rows.Count >= 10);
        Assert.True(result.ErrorCount >= 3, "El archivo de ejemplo incluye filas corruptas a propósito para la demostración.");
    }
}
