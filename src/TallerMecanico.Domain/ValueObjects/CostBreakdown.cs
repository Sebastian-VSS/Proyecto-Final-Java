namespace TallerMecanico.Domain.ValueObjects;

/// <summary>
/// Escalón de descuento por volumen de refacciones: a partir de <paramref name="MinQuantity"/>
/// piezas se aplica la tasa <paramref name="Rate"/> (0.05 = 5 %).
/// </summary>
/// <param name="MinQuantity">Cantidad mínima de piezas para alcanzar el escalón.</param>
/// <param name="Rate">Tasa de descuento del escalón.</param>
public sealed record VolumeDiscountTier(decimal MinQuantity, decimal Rate);

/// <summary>
/// Ajuste individual aplicado por el motor de cálculo (descuento o recargo).
/// </summary>
/// <param name="RuleKey">Clave de recurso localizable que describe la regla (ej. <c>Rule_MemberDiscount</c>).</param>
/// <param name="Rate">Tasa aplicada (0.10 = 10 %).</param>
/// <param name="Amount">Importe resultante; positivo = recargo, negativo = descuento.</param>
public sealed record CostAdjustment(string RuleKey, decimal Rate, decimal Amount);

/// <summary>
/// Resultado inmutable del motor de cálculo polimórfico.
/// </summary>
/// <param name="Subtotal">Suma de los renglones antes de ajustes.</param>
/// <param name="DiscountAmount">Total de descuentos (valor positivo).</param>
/// <param name="SurchargeAmount">Total de recargos (valor positivo).</param>
/// <param name="TaxAmount">Impuesto calculado sobre la base gravable.</param>
/// <param name="Adjustments">Detalle de cada regla aplicada (para explicar el cálculo al usuario).</param>
public sealed record CostBreakdown(
    decimal Subtotal,
    decimal DiscountAmount,
    decimal SurchargeAmount,
    decimal TaxAmount,
    IReadOnlyList<CostAdjustment> Adjustments)
{
    /// <summary>
    /// Base gravable: subtotal − descuentos + recargos.
    /// </summary>
    public decimal TaxableBase => Subtotal - DiscountAmount + SurchargeAmount;

    /// <summary>
    /// Total a pagar: base gravable + impuestos.
    /// </summary>
    public decimal Total => TaxableBase + TaxAmount;

    /// <summary>
    /// Desglose vacío (orden sin renglones).
    /// </summary>
    public static CostBreakdown Empty { get; } = new(0, 0, 0, 0, []);
}
