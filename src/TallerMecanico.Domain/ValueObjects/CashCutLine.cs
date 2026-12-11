namespace TallerMecanico.Domain.ValueObjects;

/// <summary>
/// Renglón del corte de caja: totales cobrados agrupados por tipo de servicio.
/// </summary>
/// <param name="ServiceType">Tipo de servicio.</param>
/// <param name="OrderCount">Número de órdenes finalizadas.</param>
/// <param name="Subtotal">Suma de subtotales.</param>
/// <param name="Discounts">Suma de descuentos.</param>
/// <param name="Surcharges">Suma de recargos.</param>
/// <param name="Taxes">Suma de impuestos.</param>
/// <param name="Total">Suma de totales cobrados.</param>
public sealed record CashCutLine(
    Enums.ServiceType ServiceType,
    int OrderCount,
    decimal Subtotal,
    decimal Discounts,
    decimal Surcharges,
    decimal Taxes,
    decimal Total);
