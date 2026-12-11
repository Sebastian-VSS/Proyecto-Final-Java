using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Domain.Settings;

/// <summary>
/// Parámetros del negocio que se leen y guardan en <c>appsettings.json</c>.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Nombre comercial mostrado en la barra de título y en reportes.</summary>
    public string BusinessName { get; set; } = "Taller Mecánico El Pistón";

    /// <summary>Tasa de impuesto vigente (0.16 = 16 % de IVA).</summary>
    public decimal TaxRate { get; set; } = 0.16m;

    /// <summary>Hora de apertura del taller.</summary>
    public TimeOnly OpeningTime { get; set; } = new(8, 0);

    /// <summary>Hora de cierre del taller.</summary>
    public TimeOnly ClosingTime { get; set; } = new(19, 0);

    /// <summary>Código de moneda (MXN, USD...).</summary>
    public string Currency { get; set; } = "MXN";

    /// <summary>Idioma por defecto de la interfaz: "es" o "en".</summary>
    public string DefaultLanguage { get; set; } = "es";

    /// <summary>Duración predeterminada (minutos) de una nueva orden.</summary>
    public int DefaultOrderDurationMinutes { get; set; } = 60;

    /// <summary>Cadena de conexión a Microsoft SQL Server.</summary>
    public string ConnectionString { get; set; } =
        @"Server=.\SQLEXPRESS;Database=TallerMecanicoDB;Trusted_Connection=True;TrustServerCertificate=True";

    /// <summary>Reglas del motor de cálculo de costos.</summary>
    public PricingSettings Pricing { get; set; } = new();

    /// <summary>
    /// Crea una copia profunda para editar en el panel de configuración sin afectar la instancia activa.
    /// </summary>
    /// <returns>Una copia independiente.</returns>
    public AppSettings Clone()
    {
        AppSettings copy = (AppSettings)MemberwiseClone();
        copy.Pricing = Pricing.Clone();
        return copy;
    }
}

/// <summary>
/// Parámetros dinámicos del motor de cálculo polimórfico.
/// </summary>
public sealed class PricingSettings
{
    /// <summary>Recargo por servicio urgente/express (0.25 = 25 %).</summary>
    public decimal ExpressSurchargeRate { get; set; } = 0.25m;

    /// <summary>Recargo adicional cuando un servicio express sale del horario de apertura/cierre.</summary>
    public decimal AfterHoursSurchargeRate { get; set; } = 0.15m;

    /// <summary>Descuento para clientes con membresía.</summary>
    public decimal MemberDiscountRate { get; set; } = 0.10m;

    /// <summary>Porcentaje de las refacciones que cubre la garantía (1 = 100 %).</summary>
    public decimal WarrantyPartsCoverageRate { get; set; } = 0.50m;

    /// <summary>Porcentaje de la mano de obra que cubre la garantía.</summary>
    public decimal WarrantyLaborCoverageRate { get; set; } = 1.00m;

    /// <summary>Tope máximo de descuento acumulado sobre el subtotal.</summary>
    public decimal MaxDiscountRate { get; set; } = 0.30m;

    /// <summary>Escalones de descuento por volumen de refacciones.</summary>
    public List<VolumeDiscountTier> VolumeDiscountTiers { get; set; } =
    [
        new(5, 0.05m),
        new(10, 0.08m),
        new(20, 0.12m)
    ];

    /// <summary>
    /// Copia profunda de las reglas.
    /// </summary>
    /// <returns>Una copia independiente.</returns>
    public PricingSettings Clone()
    {
        PricingSettings copy = (PricingSettings)MemberwiseClone();
        copy.VolumeDiscountTiers = [.. VolumeDiscountTiers];
        return copy;
    }
}
