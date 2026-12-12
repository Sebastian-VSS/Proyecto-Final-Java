using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Pricing;
using static TallerMecanico.Tests.TestData;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas del Reto 3: motor de cálculo polimórfico y descuentos escalonados.
/// </summary>
public class PricingTests
{
    /// <summary>Horario dentro del horario de apertura: de 10:00 a 12:00.</summary>
    private static readonly TimeSlot _inHours = new(At(10), At(12));

    /// <summary>Calcula el costo con la estrategia del tipo de servicio indicado.</summary>
    private static CostBreakdown Calculate(ServiceType type, bool isMember, TimeSlot slot, params ServiceOrderLine[] lines) =>
        ServicePricingFactory.Create(type).Calculate(new PricingContext(lines, isMember, slot, Settings()));

    /// <summary>La fábrica devuelve la estrategia correcta para cada tipo de servicio.</summary>
    [Theory]
    [InlineData(ServiceType.Standard, typeof(StandardServicePricing))]
    [InlineData(ServiceType.Express, typeof(ExpressServicePricing))]
    [InlineData(ServiceType.Warranty, typeof(WarrantyServicePricing))]
    public void Factory_ReturnsStrategyForEachType(ServiceType type, Type expected)
    {
        ServicePricingStrategy strategy = ServicePricingFactory.Create(type);

        Assert.IsType(expected, strategy);
        Assert.Equal(type, strategy.ServiceType);
    }

    /// <summary>Servicio estándar sin descuentos: solo se suma el impuesto.</summary>
    [Fact]
    public void Standard_NoDiscounts_AddsOnlyTax()
    {
        CostBreakdown cost = Calculate(ServiceType.Standard, false, _inHours, Labor(1000), Part(100, 2));

        Assert.Equal(1200m, cost.Subtotal);
        Assert.Equal(0m, cost.DiscountAmount);
        Assert.Equal(192m, cost.TaxAmount);
        Assert.Equal(1392m, cost.Total);
    }

    /// <summary>El descuento por volumen usa el escalón más alto alcanzado.</summary>
    [Theory]
    [InlineData(4, 0)]       // No alcanza el primer escalón.
    [InlineData(5, 0.05)]    // Primer escalón exacto.
    [InlineData(12, 0.08)]   // Segundo escalón.
    [InlineData(25, 0.12)]   // Escalón más alto.
    public void Standard_VolumeDiscount_UsesHighestReachedTier(int pieces, double expectedRate)
    {
        CostBreakdown cost = Calculate(ServiceType.Standard, false, _inHours, Labor(500), Part(100, pieces));

        decimal expected = Math.Round(pieces * 100m * (decimal)expectedRate, 2);
        Assert.Equal(expected, cost.DiscountAmount);
    }

    /// <summary>El descuento por membresía se aplica después del descuento por volumen.</summary>
    [Fact]
    public void Standard_MemberDiscount_AppliesAfterVolumeDiscount()
    {
        // Refacciones: 10 × 100 = 1000 → 8 % = 80. Base para membresía: 1500 − 80 = 1420 → 10 % = 142.
        CostBreakdown cost = Calculate(ServiceType.Standard, true, _inHours, Labor(500), Part(100, 10));

        Assert.Equal(222m, cost.DiscountAmount);
        Assert.Contains(cost.Adjustments, a => a.RuleKey == "Rule_VolumeDiscount" && a.Amount == -80m);
        Assert.Contains(cost.Adjustments, a => a.RuleKey == "Rule_MemberDiscount" && a.Amount == -142m);
        Assert.Equal(Math.Round(1278m * 0.16m, 2), cost.TaxAmount);
    }

    /// <summary>El descuento acumulado no pasa del tope configurado.</summary>
    [Fact]
    public void Standard_DiscountIsCappedAtMaxRate()
    {
        var settings = Settings();
        settings.Pricing.VolumeDiscountTiers = [new(1, 0.50m)];
        settings.Pricing.MemberDiscountRate = 0.20m;
        PricingContext context = new([Part(100, 10)], true, _inHours, settings);

        CostBreakdown cost = new StandardServicePricing().Calculate(context);

        Assert.Equal(300m, cost.DiscountAmount); // 30 % de 1000.
        Assert.Contains(cost.Adjustments, a => a.RuleKey == ServicePricingStrategy.DiscountCapRule);
    }

    /// <summary>Express en horario: solo se cobra el recargo por prioridad.</summary>
    [Fact]
    public void Express_InHours_AddsPrioritySurchargeOnly()
    {
        CostBreakdown cost = Calculate(ServiceType.Express, false, _inHours, Labor(1000));

        Assert.Equal(250m, cost.SurchargeAmount);
        Assert.DoesNotContain(cost.Adjustments, a => a.RuleKey == "Rule_AfterHoursSurcharge");
        Assert.Equal(1450m, cost.Total); // (1000 + 250) × 1.16
    }

    /// <summary>Express fuera de horario: se cobran los dos recargos.</summary>
    [Fact]
    public void Express_AfterHours_AddsBothSurcharges()
    {
        CostBreakdown cost = Calculate(ServiceType.Express, false, new TimeSlot(At(18), At(20)), Labor(1000));

        Assert.Equal(400m, cost.SurchargeAmount); // 25 % + 15 %
    }

    /// <summary>Express no da descuento por volumen, pero sí por membresía.</summary>
    [Fact]
    public void Express_IgnoresVolumeDiscountButKeepsMembership()
    {
        CostBreakdown cost = Calculate(ServiceType.Express, true, _inHours, Part(100, 20));

        Assert.DoesNotContain(cost.Adjustments, a => a.RuleKey == "Rule_VolumeDiscount");
        Assert.Equal(200m, cost.DiscountAmount);
        Assert.Equal(500m, cost.SurchargeAmount);
    }

    /// <summary>La garantía cubre la mano de obra y la mitad de las refacciones, sin tope de descuento.</summary>
    [Fact]
    public void Warranty_CoversLaborAndHalfOfParts_WithoutCap()
    {
        CostBreakdown cost = Calculate(ServiceType.Warranty, true, _inHours, Labor(800), Part(400, 1));

        Assert.Equal(1000m, cost.DiscountAmount); // 800 de mano de obra + 200 de refacciones.
        Assert.Equal(200m, cost.TaxableBase);
        Assert.Equal(232m, cost.Total);
        Assert.DoesNotContain(cost.Adjustments, a => a.RuleKey == "Rule_MemberDiscount");
    }

    /// <summary>Una orden sin renglones da un desglose vacío.</summary>
    [Fact]
    public void NoLines_ReturnsEmptyBreakdown()
    {
        Assert.Equal(0m, Calculate(ServiceType.Standard, true, _inHours).Total);
    }

    /// <summary>Polimorfismo: la misma orden da totales distintos según el tipo de servicio.</summary>
    [Fact]
    public void Polymorphism_SameOrderDifferentTypes_ProduceDifferentTotals()
    {
        ServiceOrderLine[] lines = [Labor(1000), Part(100, 5)];

        decimal standard = Calculate(ServiceType.Standard, false, _inHours, lines).Total;
        decimal express = Calculate(ServiceType.Express, false, _inHours, lines).Total;
        decimal warranty = Calculate(ServiceType.Warranty, false, _inHours, lines).Total;

        Assert.True(warranty < standard && standard < express);
    }
}
