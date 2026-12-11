using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Settings;

namespace TallerMecanico.Tests;

/// <summary>
/// Datos y fábricas reutilizables en las pruebas.
/// </summary>
internal static class TestData
{
    /// <summary>Lunes de referencia para que las pruebas no dependan de la fecha real.</summary>
    public static readonly DateTime Day = new(2026, 12, 7);

    public static DateTime At(int hour, int minute = 0) => Day.AddHours(hour).AddMinutes(minute);

    public static AppSettings Settings() => new()
    {
        TaxRate = 0.16m,
        OpeningTime = new TimeOnly(8, 0),
        ClosingTime = new TimeOnly(19, 0),
        Pricing = new PricingSettings
        {
            ExpressSurchargeRate = 0.25m,
            AfterHoursSurchargeRate = 0.15m,
            MemberDiscountRate = 0.10m,
            WarrantyLaborCoverageRate = 1.00m,
            WarrantyPartsCoverageRate = 0.50m,
            MaxDiscountRate = 0.30m,
            VolumeDiscountTiers = [new(5, 0.05m), new(10, 0.08m), new(20, 0.12m)]
        }
    };

    public static ServiceOrderLine Labor(decimal price, decimal quantity = 1, int catalogId = 1) => new()
    {
        CatalogItemId = catalogId,
        Code = "MO-" + catalogId,
        Description = "Mano de obra",
        ItemType = CatalogItemType.Labor,
        UnitPrice = price,
        Quantity = quantity
    };

    public static ServiceOrderLine Part(decimal price, decimal quantity, int catalogId = 100) => new()
    {
        CatalogItemId = catalogId,
        Code = "REF-" + catalogId,
        Description = "Refacción",
        ItemType = CatalogItemType.Part,
        UnitPrice = price,
        Quantity = quantity
    };
}
