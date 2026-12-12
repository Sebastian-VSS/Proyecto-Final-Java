using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Import;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Csv;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas del Reto 2: sanitización, auditoría y reconciliación del CSV; y de la exportación.
/// </summary>
public class CsvTests
{
    /// <summary>El precio se interpreta bien en los formatos más comunes.</summary>
    [Theory]
    [InlineData("185", 185.00)]
    [InlineData("$1,250.50", 1250.50)]
    [InlineData("1.250,50", 1250.50)]
    [InlineData("1250,5", 1250.5)]
    [InlineData(" 980.00 MXN ", 980.00)]
    [InlineData("1,250", 1250)]
    public void TryParsePrice_AcceptsCommonFormats(string raw, double expected)
    {
        Assert.True(CsvSanitizer.TryParsePrice(raw, out decimal value));
        Assert.Equal((decimal)expected, value);
    }

    /// <summary>Los precios inválidos se rechazan.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("12-5")]
    public void TryParsePrice_RejectsInvalidValues(string raw)
    {
        Assert.False(CsvSanitizer.TryParsePrice(raw, out _));
    }

    /// <summary>La limpieza de texto quita caracteres de control e invisibles.</summary>
    [Fact]
    public void CleanText_RemovesControlAndInvisibleCharacters()
    {
        string dirty = "﻿  Filtro​ de  aceite\u0007  ";

        Assert.Equal("Filtro de aceite", CsvSanitizer.CleanText(dirty));
    }

    /// <summary>El tipo de concepto se acepta en español y en inglés.</summary>
    [Theory]
    [InlineData("Refacción", CatalogItemType.Part)]
    [InlineData("part", CatalogItemType.Part)]
    [InlineData("2", CatalogItemType.Part)]
    [InlineData("Mano de Obra", CatalogItemType.Labor)]
    [InlineData("SERVICIO", CatalogItemType.Labor)]
    public void TryParseItemType_AcceptsSpanishAndEnglish(string raw, CatalogItemType expected)
    {
        Assert.True(CsvSanitizer.TryParseItemType(raw, out CatalogItemType type));
        Assert.Equal(expected, type);
    }

    /// <summary>La separación de campos respeta delimitadores entre comillas y comillas escapadas.</summary>
    [Fact]
    public void Split_RespectsQuotedDelimitersAndEscapedQuotes()
    {
        List<string> fields = CsvLineParser.Split("A1,\"Balata 12\"\", delantera\",2,100", ',', out bool unclosed);

        Assert.False(unclosed);
        Assert.Equal(["A1", "Balata 12\", delantera", "2", "100"], fields);
    }

    /// <summary>La auditoría sigue después de una fila dañada y registra su número de línea.</summary>
    [Fact]
    public void Audit_ContinuesAfterCorruptRows_AndLogsLineNumbers()
    {
        const string csv = """
            Codigo,Descripcion,Tipo,Precio,Existencia
            REF-001,Filtro de aceite,Refacción,140.00,40
            REF-002,,Refacción,99,1
            REF-003,Bujía,Refacción,abc,10
            REF-004,Balatas,Juguete,980,5
            ?? ,Código inválido,Refacción,10,1

            REF-005,"Aceite 5W-30, litro",REF,185,-3
            MO-001,Alineación,Servicio,650,
            """;

        CsvAuditResult result = new CatalogCsvAuditor().Audit(new StringReader(csv));

        Assert.Equal(7, result.TotalLines); // La línea vacía (7) no cuenta.
        Assert.Equal(["REF-001", "MO-001"], result.Rows.Select(r => r.Code));
        Assert.Contains(result.Log, e => e.LineNumber == 3 && e.MessageKey == "Csv_EmptyDescription");
        Assert.Contains(result.Log, e => e.LineNumber == 4 && e.MessageKey == "Csv_InvalidPrice");
        Assert.Contains(result.Log, e => e.LineNumber == 5 && e.MessageKey == "Csv_InvalidType");
        Assert.Contains(result.Log, e => e.LineNumber == 6 && e.MessageKey == "Csv_InvalidCode");
        Assert.Contains(result.Log, e => e.LineNumber == 8 && e.MessageKey == "Csv_InvalidStock");
        Assert.Contains(result.Log, e => e.LineNumber == 9 && e.Severity == LogSeverity.Warning && e.MessageKey == "Csv_StockDefaulted");
        Assert.Equal(5, result.ErrorCount);
    }

    /// <summary>Con códigos duplicados gana la última aparición y queda en la bitácora.</summary>
    [Fact]
    public void Audit_DuplicateCodes_LastOccurrenceWinsAndIsLogged()
    {
        const string csv = """
            Codigo,Descripcion,Tipo,Precio,Existencia
            REF-001,Filtro viejo,Refacción,100,1
            REF-002,Bujía,Refacción,210,4
            ref-001,Filtro nuevo,Refacción,150,2
            """;

        CsvAuditResult result = new CatalogCsvAuditor().Audit(new StringReader(csv));

        Assert.Equal(2, result.Rows.Count);
        CatalogImportRow first = result.Rows[0];
        Assert.Equal(("REF-001", 150m, 4), (first.Code, first.UnitPrice, first.LineNumber));
        ImportLogEntry duplicate = Assert.Single(result.Log);
        Assert.Equal(("Csv_DuplicateCode", 4), (duplicate.MessageKey, duplicate.LineNumber));
    }

    /// <summary>Se detectan el punto y coma como delimitador y un encabezado con las columnas en otro orden.</summary>
    [Fact]
    public void Audit_SemicolonDelimiterAndReorderedHeader_AreDetected()
    {
        const string csv = """
            Precio;Code;Tipo;Descripción
            1.250,50;KIT-01;Part;Kit de clutch
            """;

        CsvAuditResult result = new CatalogCsvAuditor().Audit(new StringReader(csv));

        CatalogImportRow row = Assert.Single(result.Rows);
        Assert.Equal(("KIT-01", 1250.50m, "Kit de clutch"), (row.Code, row.UnitPrice, row.Description));
    }

    /// <summary>Un archivo vacío se reporta como error.</summary>
    [Fact]
    public void Audit_EmptyFile_ReportsError()
    {
        CsvAuditResult result = new CatalogCsvAuditor().Audit(new StringReader("Codigo,Descripcion,Tipo,Precio\n\n"));

        Assert.Empty(result.Rows);
        Assert.Contains(result.Log, e => e.MessageKey == "Csv_Empty");
    }

    /// <summary>La reconciliación decide si cada concepto es nuevo, se actualiza o no cambia.</summary>
    [Fact]
    public void Reconcile_DecidesInsertUpdateOrNoChange()
    {
        CatalogImportRow[] rows =
        [
            new(2, "NEW-1", "Nuevo", CatalogItemType.Part, 10m, 1),
            new(3, "OLD-1", "Existente", CatalogItemType.Part, 25m, 5),
            new(4, "OLD-2", "Igual", CatalogItemType.Labor, 300m, 0)
        ];
        Dictionary<string, CatalogItem> existing = new(StringComparer.OrdinalIgnoreCase)
        {
            ["OLD-1"] = new() { Code = "OLD-1", Description = "Existente", ItemType = CatalogItemType.Part, UnitPrice = 20m, Stock = 5 },
            ["OLD-2"] = new() { Code = "OLD-2", Description = "Igual", ItemType = CatalogItemType.Labor, UnitPrice = 300m, Stock = 0 }
        };

        IReadOnlyList<CatalogImportRow> result = CatalogReconciler.Reconcile(rows, existing);

        Assert.Equal([ImportAction.Insert, ImportAction.Update, ImportAction.NoChange], result.Select(r => r.Action));
        Assert.Equal(20m, result[1].CurrentPrice);
    }

    /// <summary>Al exportar se siguen las reglas de RFC 4180 y se bloquea la inyección de fórmulas.</summary>
    [Theory]
    [InlineData("simple", "simple")]
    [InlineData("con, coma", "\"con, coma\"")]
    [InlineData("dice \"hola\"", "\"dice \"\"hola\"\"\"")]
    [InlineData("=HYPERLINK(\"x\")", "\"'=HYPERLINK(\"\"x\"\")\"")]
    [InlineData("-12.50", "-12.50")]
    public void Escape_FollowsRfc4180AndBlocksFormulaInjection(string value, string expected)
    {
        Assert.Equal(expected, CsvExportService.Escape(value));
    }

    /// <summary>El corte de caja exportado agrega un renglón de totales.</summary>
    [Fact]
    public void WriteCashCut_AddsTotalsRow()
    {
        CashCutLine[] lines =
        [
            new(ServiceType.Standard, 2, 1000m, 50m, 0m, 152m, 1102m),
            new(ServiceType.Express, 1, 500m, 0m, 125m, 100m, 725m)
        ];
        using StringWriter writer = new();

        new CsvExportService().WriteCashCut(writer, lines, ["T", "N", "S", "D", "R", "I", "Total"], t => t.ToString(), "TOTAL");

        string[] output = writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(4, output.Length);
        Assert.Equal("TOTAL,3,1500.00,50.00,125.00,252.00,1827.00", output[^1]);
    }
}