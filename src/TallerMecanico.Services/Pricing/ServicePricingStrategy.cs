using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Services.Pricing;

/// <summary>
/// Datos de entrada del motor de cálculo.
/// </summary>
/// <param name="Lines">Renglones de la orden.</param>
/// <param name="IsMember">El cliente tiene membresía.</param>
/// <param name="Schedule">Horario programado (para recargos por horario).</param>
/// <param name="Settings">Parámetros dinámicos leídos de <c>appsettings.json</c>.</param>
public sealed record PricingContext(
    IReadOnlyList<ServiceOrderLine> Lines,
    bool IsMember,
    TimeSlot Schedule,
    AppSettings Settings)
{
    /// <summary>Importe de los renglones de mano de obra.</summary>
    public decimal LaborAmount => Lines.Where(l => l.ItemType == CatalogItemType.Labor).Sum(l => l.LineTotal);

    /// <summary>Importe de los renglones de refacciones.</summary>
    public decimal PartsAmount => Lines.Where(l => l.ItemType == CatalogItemType.Part).Sum(l => l.LineTotal);

    /// <summary>Número total de piezas de refacciones (base del descuento por volumen).</summary>
    public decimal PartsQuantity => Lines.Where(l => l.ItemType == CatalogItemType.Part).Sum(l => l.Quantity);
}

/// <summary>
/// RETO LÓGICO 3 — Motor de cálculo polimórfico.
/// <para>
/// Clase base abstracta que implementa el patrón <em>Template Method</em>: el algoritmo general
/// (subtotal → reglas específicas → tope de descuento → impuestos) es fijo y cada subclase
/// redefine únicamente <see cref="ApplyRules"/> con las reglas de su tipo de servicio.
/// </para>
/// </summary>
public abstract class ServicePricingStrategy
{
    /// <summary>Clave del ajuste que limita el descuento acumulado.</summary>
    public const string DiscountCapRule = "Rule_DiscountCap";

    /// <summary>Tipo de servicio que atiende la estrategia.</summary>
    public abstract ServiceType ServiceType { get; }

    /// <summary>
    /// Indica si los descuentos de esta estrategia están sujetos al tope <see cref="PricingSettings.MaxDiscountRate"/>.
    /// La garantía lo redefine porque su cobertura no es un descuento comercial.
    /// </summary>
    protected virtual bool AppliesDiscountCap => true;

    /// <summary>
    /// Calcula el costo completo de la orden.
    /// </summary>
    /// <param name="context">Datos de la orden y parámetros.</param>
    /// <returns>Desglose inmutable del costo.</returns>
    public CostBreakdown Calculate(PricingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        decimal subtotal = context.Lines.Sum(l => l.LineTotal);
        if (subtotal <= 0)
        {
            return CostBreakdown.Empty;
        }

        // 1. Reglas propias del tipo de servicio (polimorfismo).
        List<CostAdjustment> adjustments = [];
        ApplyRules(context, subtotal, adjustments);

        // 2. Suma de descuentos (importes negativos) y recargos (positivos).
        decimal discount = -adjustments.Where(a => a.Amount < 0).Sum(a => a.Amount);
        decimal surcharge = adjustments.Where(a => a.Amount > 0).Sum(a => a.Amount);

        // 3. Tope de descuento: ningún cliente puede recibir más de MaxDiscountRate del subtotal.
        decimal maxDiscount = Round(subtotal * context.Settings.Pricing.MaxDiscountRate);
        if (AppliesDiscountCap && discount > maxDiscount)
        {
            adjustments.Add(new CostAdjustment(DiscountCapRule, context.Settings.Pricing.MaxDiscountRate, discount - maxDiscount));
            discount = maxDiscount;
        }

        // 4. Impuesto sobre la base gravable.
        decimal taxableBase = Math.Max(0, subtotal - discount + surcharge);
        decimal tax = Round(taxableBase * context.Settings.TaxRate);

        return new CostBreakdown(subtotal, discount, surcharge, tax, adjustments);
    }

    /// <summary>
    /// Agrega a <paramref name="adjustments"/> los descuentos (importe negativo) y recargos (positivo)
    /// propios del tipo de servicio.
    /// </summary>
    /// <param name="context">Datos de la orden.</param>
    /// <param name="subtotal">Subtotal de la orden.</param>
    /// <param name="adjustments">Lista donde se registran los ajustes.</param>
    protected abstract void ApplyRules(PricingContext context, decimal subtotal, List<CostAdjustment> adjustments);

    /// <summary>
    /// Descuento escalonado por volumen: se busca el escalón más alto cuya cantidad mínima
    /// se alcanza con las piezas de refacciones y se aplica su tasa sobre el importe de refacciones.
    /// </summary>
    /// <param name="context">Datos de la orden.</param>
    /// <param name="adjustments">Lista de ajustes.</param>
    /// <returns>Importe descontado (positivo).</returns>
    protected static decimal ApplyVolumeDiscount(PricingContext context, List<CostAdjustment> adjustments)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(adjustments);

        decimal quantity = context.PartsQuantity;
        VolumeDiscountTier? tier = (context.Settings.Pricing.VolumeDiscountTiers ?? [])
            .Where(t => quantity >= t.MinQuantity)
            .MaxBy(t => t.MinQuantity);

        if (tier is null || tier.Rate <= 0)
        {
            return 0;
        }

        decimal amount = Round(context.PartsAmount * tier.Rate);
        adjustments.Add(new CostAdjustment("Rule_VolumeDiscount", tier.Rate, -amount));
        return amount;
    }

    /// <summary>
    /// Descuento por membresía sobre la base indicada (después de otros descuentos).
    /// </summary>
    /// <param name="context">Datos de la orden.</param>
    /// <param name="baseAmount">Importe sobre el que se aplica.</param>
    /// <param name="adjustments">Lista de ajustes.</param>
    /// <returns>Importe descontado (positivo).</returns>
    protected static decimal ApplyMemberDiscount(PricingContext context, decimal baseAmount, List<CostAdjustment> adjustments)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(adjustments);

        decimal rate = context.Settings.Pricing.MemberDiscountRate;
        if (!context.IsMember || rate <= 0 || baseAmount <= 0)
        {
            return 0;
        }

        decimal amount = Round(baseAmount * rate);
        adjustments.Add(new CostAdjustment("Rule_MemberDiscount", rate, -amount));
        return amount;
    }

    /// <summary>Redondeo monetario a 2 decimales (punto medio hacia arriba).</summary>
    /// <param name="value">Valor.</param>
    /// <returns>Valor redondeado.</returns>
    protected static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

/// <summary>
/// Servicio estándar: descuento escalonado por volumen de refacciones y descuento por membresía.
/// </summary>
public sealed class StandardServicePricing : ServicePricingStrategy
{
    /// <inheritdoc />
    public override ServiceType ServiceType => ServiceType.Standard;

    /// <inheritdoc />
    protected override void ApplyRules(PricingContext context, decimal subtotal, List<CostAdjustment> adjustments)
    {
        decimal volumeDiscount = ApplyVolumeDiscount(context, adjustments);
        ApplyMemberDiscount(context, subtotal - volumeDiscount, adjustments);
    }
}

/// <summary>
/// Servicio urgente / express: recargo por prioridad sobre el subtotal y recargo adicional
/// si el trabajo se programa fuera del horario de apertura. Conserva el descuento por membresía,
/// pero no el de volumen (la prioridad no es compatible con precios de mayoreo).
/// </summary>
public sealed class ExpressServicePricing : ServicePricingStrategy
{
    /// <inheritdoc />
    public override ServiceType ServiceType => ServiceType.Express;

    /// <inheritdoc />
    protected override void ApplyRules(PricingContext context, decimal subtotal, List<CostAdjustment> adjustments)
    {
        PricingSettings pricing = context.Settings.Pricing;

        adjustments.Add(new CostAdjustment("Rule_ExpressSurcharge", pricing.ExpressSurchargeRate,
            Round(subtotal * pricing.ExpressSurchargeRate)));

        if (!Scheduling.ScheduleValidator.IsWithinBusinessHours(context.Schedule, context.Settings))
        {
            adjustments.Add(new CostAdjustment("Rule_AfterHoursSurcharge", pricing.AfterHoursSurchargeRate,
                Round(subtotal * pricing.AfterHoursSurchargeRate)));
        }

        ApplyMemberDiscount(context, subtotal, adjustments);
    }
}

/// <summary>
/// Servicio con garantía: la garantía cubre un porcentaje de la mano de obra y de las refacciones.
/// No aplica descuentos comerciales y su cobertura no está sujeta al tope de descuento.
/// </summary>
public sealed class WarrantyServicePricing : ServicePricingStrategy
{
    /// <inheritdoc />
    public override ServiceType ServiceType => ServiceType.Warranty;

    /// <inheritdoc />
    protected override bool AppliesDiscountCap => false;

    /// <inheritdoc />
    protected override void ApplyRules(PricingContext context, decimal subtotal, List<CostAdjustment> adjustments)
    {
        PricingSettings pricing = context.Settings.Pricing;

        decimal laborCoverage = Round(context.LaborAmount * pricing.WarrantyLaborCoverageRate);
        if (laborCoverage > 0)
        {
            adjustments.Add(new CostAdjustment("Rule_WarrantyLabor", pricing.WarrantyLaborCoverageRate, -laborCoverage));
        }

        decimal partsCoverage = Round(context.PartsAmount * pricing.WarrantyPartsCoverageRate);
        if (partsCoverage > 0)
        {
            adjustments.Add(new CostAdjustment("Rule_WarrantyParts", pricing.WarrantyPartsCoverageRate, -partsCoverage));
        }
    }
}

/// <summary>
/// Fábrica que devuelve la estrategia de cálculo correspondiente a cada tipo de servicio.
/// Las instancias no guardan estado, así que se reutilizan.
/// </summary>
public static class ServicePricingFactory
{
    /// <summary>Una estrategia por tipo de servicio, indexada por <see cref="ServiceType"/>.</summary>
    private static readonly Dictionary<ServiceType, ServicePricingStrategy> _strategies =
        new ServicePricingStrategy[] { new StandardServicePricing(), new ExpressServicePricing(), new WarrantyServicePricing() }
            .ToDictionary(s => s.ServiceType);

    /// <summary>
    /// Obtiene la estrategia para un tipo de servicio.
    /// </summary>
    /// <param name="serviceType">Tipo de servicio.</param>
    /// <returns>Estrategia de cálculo.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si el tipo no está soportado.</exception>
    public static ServicePricingStrategy Create(ServiceType serviceType) =>
        _strategies.TryGetValue(serviceType, out ServicePricingStrategy? strategy)
            ? strategy
            : throw new ArgumentOutOfRangeException(nameof(serviceType), serviceType, null);
}
