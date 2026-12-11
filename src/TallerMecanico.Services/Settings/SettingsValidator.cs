using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.Validation;

namespace TallerMecanico.Services.Settings;

/// <summary>
/// Reglas de validación de los parámetros de <c>appsettings.json</c>.
/// </summary>
public static class SettingsValidator
{
    /// <summary>Idiomas soportados por la interfaz.</summary>
    public static readonly IReadOnlyList<string> SupportedLanguages = ["es", "en"];

    /// <summary>
    /// Valida todos los parámetros.
    /// </summary>
    /// <param name="settings">Configuración a validar.</param>
    /// <returns>Resultado con los errores encontrados.</returns>
    public static ValidationResult Validate(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ValidationResult result = new();
        PricingSettings pricing = settings.Pricing ?? new PricingSettings();

        result
            .AddIf(string.IsNullOrWhiteSpace(settings.BusinessName) || settings.BusinessName.Length > 100,
                nameof(settings.BusinessName), "Val_BusinessName")
            .AddIf(!IsRate(settings.TaxRate), nameof(settings.TaxRate), "Val_Rate")
            .AddIf(settings.OpeningTime >= settings.ClosingTime, nameof(settings.ClosingTime), "Val_BusinessHours")
            .AddIf(string.IsNullOrWhiteSpace(settings.Currency) || settings.Currency.Trim().Length != 3,
                nameof(settings.Currency), "Val_Currency")
            .AddIf(!SupportedLanguages.Contains(settings.DefaultLanguage), nameof(settings.DefaultLanguage), "Val_Language")
            .AddIf(settings.DefaultOrderDurationMinutes is < 15 or > 600,
                nameof(settings.DefaultOrderDurationMinutes), "Val_Duration")
            .AddIf(string.IsNullOrWhiteSpace(settings.ConnectionString), nameof(settings.ConnectionString), "Val_Required")
            .AddIf(!IsRate(pricing.ExpressSurchargeRate), nameof(pricing.ExpressSurchargeRate), "Val_Rate")
            .AddIf(!IsRate(pricing.AfterHoursSurchargeRate), nameof(pricing.AfterHoursSurchargeRate), "Val_Rate")
            .AddIf(!IsRate(pricing.MemberDiscountRate), nameof(pricing.MemberDiscountRate), "Val_Rate")
            .AddIf(!IsRate(pricing.WarrantyPartsCoverageRate), nameof(pricing.WarrantyPartsCoverageRate), "Val_Rate")
            .AddIf(!IsRate(pricing.WarrantyLaborCoverageRate), nameof(pricing.WarrantyLaborCoverageRate), "Val_Rate")
            .AddIf(!IsRate(pricing.MaxDiscountRate), nameof(pricing.MaxDiscountRate), "Val_Rate")
            .AddIf((pricing.VolumeDiscountTiers ?? []).Any(t => t.MinQuantity <= 0 || !IsRate(t.Rate)),
                nameof(pricing.VolumeDiscountTiers), "Val_Tiers");

        return result;
    }

    /// <summary>Una tasa válida está entre 0 y 1 (0 % a 100 %).</summary>
    private static bool IsRate(decimal value) => value is >= 0 and <= 1;
}
