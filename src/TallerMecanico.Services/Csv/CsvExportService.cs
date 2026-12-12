using System.Globalization;
using System.Text;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Services.Csv;

/// <summary>
/// Exporta reportes a CSV (UTF-8 con BOM para que Excel muestre acentos correctamente).
/// Los encabezados y los nombres de estatus/tipo los provee la UI ya traducidos al idioma activo.
/// </summary>
public sealed class CsvExportService
{
    /// <summary>Separador de campos de los archivos exportados.</summary>
    private const char Delimiter = ',';

    /// <summary>
    /// Escribe el reporte de órdenes cerradas.
    /// </summary>
    /// <param name="writer">Destino (el llamador lo libera).</param>
    /// <param name="orders">Órdenes a exportar.</param>
    /// <param name="headers">Encabezados en el idioma activo (11 columnas).</param>
    /// <param name="serviceTypeName">Función que traduce el tipo de servicio.</param>
    public void WriteClosedOrders(
        TextWriter writer,
        IEnumerable<ServiceOrder> orders,
        IReadOnlyList<string> headers,
        Func<Domain.Enums.ServiceType, string> serviceTypeName)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(serviceTypeName);

        WriteRow(writer, headers);
        foreach (ServiceOrder order in orders)
        {
            WriteRow(writer,
            [
                order.Id.ToString(CultureInfo.InvariantCulture),
                order.ClosedAt?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? string.Empty,
                order.CustomerName,
                order.VehicleDescription,
                order.TechnicianName,
                serviceTypeName(order.ServiceType),
                Money(order.Subtotal),
                Money(order.DiscountAmount),
                Money(order.SurchargeAmount),
                Money(order.TaxAmount),
                Money(order.Total)
            ]);
        }
    }

    /// <summary>
    /// Escribe el corte de caja del día con una fila de totales al final.
    /// </summary>
    /// <param name="writer">Destino.</param>
    /// <param name="lines">Renglones del corte.</param>
    /// <param name="headers">Encabezados en el idioma activo (7 columnas).</param>
    /// <param name="serviceTypeName">Función que traduce el tipo de servicio.</param>
    /// <param name="totalLabel">Texto de la fila de totales.</param>
    public void WriteCashCut(
        TextWriter writer,
        IReadOnlyList<CashCutLine> lines,
        IReadOnlyList<string> headers,
        Func<Domain.Enums.ServiceType, string> serviceTypeName,
        string totalLabel)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(serviceTypeName);

        WriteRow(writer, headers);
        foreach (CashCutLine line in lines)
        {
            WriteRow(writer,
            [
                serviceTypeName(line.ServiceType),
                line.OrderCount.ToString(CultureInfo.InvariantCulture),
                Money(line.Subtotal),
                Money(line.Discounts),
                Money(line.Surcharges),
                Money(line.Taxes),
                Money(line.Total)
            ]);
        }

        WriteRow(writer,
        [
            totalLabel,
            lines.Sum(l => l.OrderCount).ToString(CultureInfo.InvariantCulture),
            Money(lines.Sum(l => l.Subtotal)),
            Money(lines.Sum(l => l.Discounts)),
            Money(lines.Sum(l => l.Surcharges)),
            Money(lines.Sum(l => l.Taxes)),
            Money(lines.Sum(l => l.Total))
        ]);
    }

    /// <summary>
    /// Crea un <see cref="StreamWriter"/> UTF-8 con BOM para escribir el archivo destino.
    /// </summary>
    /// <param name="path">Ruta del archivo.</param>
    /// <returns>Escritor que el llamador debe liberar con <c>using</c>.</returns>
    public static StreamWriter CreateFileWriter(string path) =>
        new(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

    /// <summary>
    /// Escapa un campo según RFC 4180 y neutraliza la "inyección de fórmulas" de Excel:
    /// un texto que inicia con =, +, - o @ se precede con un apóstrofo.
    /// </summary>
    /// <param name="value">Valor del campo.</param>
    /// <returns>Campo listo para escribirse.</returns>
    public static string Escape(string? value)
    {
        string text = value ?? string.Empty;
        bool startsLikeFormula = text.Length > 0 && (text[0] is '=' or '+' or '-' or '@');
        if (startsLikeFormula && !decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            text = "'" + text;
        }

        bool mustQuote = text.IndexOfAny([Delimiter, '"', '\r', '\n']) >= 0;
        return mustQuote ? $"\"{text.Replace("\"", "\"\"", StringComparison.Ordinal)}\"" : text;
    }

    /// <summary>Escribe una fila completa.</summary>
    private static void WriteRow(TextWriter writer, IEnumerable<string> fields) =>
        writer.WriteLine(string.Join(Delimiter, fields.Select(Escape)));

    /// <summary>Formato monetario neutral (punto decimal, sin separador de miles) para que cualquier hoja de cálculo lo interprete.</summary>
    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
