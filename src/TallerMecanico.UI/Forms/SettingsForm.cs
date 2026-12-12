using System.Globalization;
using TallerMecanico.Data;
using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.Validation;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.UI.Infrastructure;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Panel de configuración del administrador: edita los parámetros del negocio y las reglas
/// del motor de cálculo, y los guarda en <c>appsettings.json</c>.
/// Los porcentajes se capturan de 0 a 100 y se guardan como tasa (0 a 1).
/// </summary>
public partial class SettingsForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Relaciona cada campo validado con su control, para marcar el error junto al control.</summary>
    private readonly Dictionary<string, Control> _fieldControls;

    /// <summary>
    /// Crea el formulario.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    public SettingsForm(AppServices services)
    {
        _services = services;
        InitializeComponent();
        UiTheme.StylePrimary(btnSaveSettings);
        UiTheme.StyleGrid(dgvTiers);
        dgvTiers.AllowUserToAddRows = true;
        dgvTiers.AllowUserToDeleteRows = true;
        dgvTiers.SelectionMode = DataGridViewSelectionMode.CellSelect;

        _fieldControls = new Dictionary<string, Control>
        {
            [nameof(AppSettings.BusinessName)] = txtBusinessName,
            [nameof(AppSettings.TaxRate)] = nudTaxRate,
            [nameof(AppSettings.ClosingTime)] = dtpClosingTime,
            [nameof(AppSettings.Currency)] = cmbCurrency,
            [nameof(AppSettings.DefaultLanguage)] = cmbDefaultLanguage,
            [nameof(AppSettings.DefaultOrderDurationMinutes)] = nudDefaultDuration,
            [nameof(AppSettings.ConnectionString)] = txtConnectionString,
            [nameof(PricingSettings.VolumeDiscountTiers)] = dgvTiers
        };
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    /// <summary>Copia la configuración vigente a los controles.</summary>
    private void SettingsForm_Load(object sender, EventArgs e)
    {
        AppSettings settings = _services.Settings.Current;
        cmbDefaultLanguage.Items.Add(new ListItem<string>("es", "Español"));
        cmbDefaultLanguage.Items.Add(new ListItem<string>("en", "English"));

        txtBusinessName.Text = settings.BusinessName;
        nudTaxRate.Value = ToPercent(settings.TaxRate);
        dtpOpeningTime.Value = DateTime.Today + settings.OpeningTime.ToTimeSpan();
        dtpClosingTime.Value = DateTime.Today + settings.ClosingTime.ToTimeSpan();
        cmbCurrency.SelectedItem = settings.Currency;
        if (cmbCurrency.SelectedIndex < 0)
        {
            cmbCurrency.Items.Add(settings.Currency);
            cmbCurrency.SelectedItem = settings.Currency;
        }

        ListItem<string>.Select(cmbDefaultLanguage, settings.DefaultLanguage);
        nudDefaultDuration.Value = Math.Clamp(settings.DefaultOrderDurationMinutes, (int)nudDefaultDuration.Minimum, (int)nudDefaultDuration.Maximum);
        txtConnectionString.Text = settings.ConnectionString;
        txtSettingsFilePath.Text = _services.Settings.FilePath;

        PricingSettings pricing = settings.Pricing;
        nudExpressSurcharge.Value = ToPercent(pricing.ExpressSurchargeRate);
        nudAfterHoursSurcharge.Value = ToPercent(pricing.AfterHoursSurchargeRate);
        nudMemberDiscount.Value = ToPercent(pricing.MemberDiscountRate);
        nudWarrantyLabor.Value = ToPercent(pricing.WarrantyLaborCoverageRate);
        nudWarrantyParts.Value = ToPercent(pricing.WarrantyPartsCoverageRate);
        nudMaxDiscount.Value = ToPercent(pricing.MaxDiscountRate);
        foreach (VolumeDiscountTier tier in pricing.VolumeDiscountTiers.OrderBy(t => t.MinQuantity))
        {
            dgvTiers.Rows.Add(tier.MinQuantity.ToString("0.##", CultureInfo.CurrentCulture), ToPercent(tier.Rate).ToString("0.##", CultureInfo.CurrentCulture));
        }
    }

    /// <summary>Prueba la cadena capturada (sin guardarla todavía).</summary>
    private async void btnTestConnection_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
        {
            return;
        }

        btnTestConnection.Enabled = false;
        UseWaitCursor = true;
        string? error;
        try
        {
            error = await new SqlConnectionFactory(txtConnectionString.Text.Trim()).TestConnectionAsync();
        }
        catch (ArgumentException ex)
        {
            error = ex.Message; // Cadena con formato inválido.
        }

        UseWaitCursor = false;
        btnTestConnection.Enabled = true;
        lblConnectionResult.ForeColor = error is null ? UiTheme.Success : UiTheme.Danger;
        lblConnectionResult.Text = error is null ? Localizer.T("Settings_ConnectionOk") : Localizer.F("Settings_ConnectionFailed", error);
    }

    /// <summary>Valida y guarda en appsettings.json; el servicio dispara el evento SettingsChanged.</summary>
    private void btnSaveSettings_Click(object sender, EventArgs e)
    {
        if (!TryReadTiers(out List<VolumeDiscountTier> tiers))
        {
            Dialogs.Validation(this, new ValidationResult().Add(nameof(PricingSettings.VolumeDiscountTiers), "Val_Tiers"),
                errValidation, _fieldControls);
            tabSettings.SelectedTab = tabPricing;
            return;
        }

        AppSettings settings = _services.Settings.Current.Clone();
        settings.BusinessName = txtBusinessName.Text.Trim();
        settings.TaxRate = ToRate(nudTaxRate.Value);
        settings.OpeningTime = TimeOnly.FromDateTime(dtpOpeningTime.Value);
        settings.ClosingTime = TimeOnly.FromDateTime(dtpClosingTime.Value);
        settings.Currency = cmbCurrency.SelectedItem as string ?? settings.Currency;
        settings.DefaultLanguage = ListItem<string>.SelectedValue(cmbDefaultLanguage, settings.DefaultLanguage);
        settings.DefaultOrderDurationMinutes = (int)nudDefaultDuration.Value;
        settings.ConnectionString = txtConnectionString.Text.Trim();
        settings.Pricing.ExpressSurchargeRate = ToRate(nudExpressSurcharge.Value);
        settings.Pricing.AfterHoursSurchargeRate = ToRate(nudAfterHoursSurcharge.Value);
        settings.Pricing.MemberDiscountRate = ToRate(nudMemberDiscount.Value);
        settings.Pricing.WarrantyLaborCoverageRate = ToRate(nudWarrantyLabor.Value);
        settings.Pricing.WarrantyPartsCoverageRate = ToRate(nudWarrantyParts.Value);
        settings.Pricing.MaxDiscountRate = ToRate(nudMaxDiscount.Value);
        settings.Pricing.VolumeDiscountTiers = tiers;

        try
        {
            _services.Settings.Save(settings);
            Dialogs.Info(this, "Msg_SettingsSaved", _services.Settings.FilePath);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is BusinessValidationException or IOException or UnauthorizedAccessException)
        {
            Dialogs.Error(this, ex, errValidation, _fieldControls);
        }
    }

    /// <summary>Lee la tabla de escalones; ignora filas vacías y rechaza valores no numéricos.</summary>
    private bool TryReadTiers(out List<VolumeDiscountTier> tiers)
    {
        tiers = [];
        foreach (DataGridViewRow row in dgvTiers.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            string? quantityText = Convert.ToString(row.Cells[colMinQuantity.Index].Value, CultureInfo.CurrentCulture);
            string? rateText = Convert.ToString(row.Cells[colTierRate.Index].Value, CultureInfo.CurrentCulture);
            if (string.IsNullOrWhiteSpace(quantityText) && string.IsNullOrWhiteSpace(rateText))
            {
                continue;
            }

            if (!decimal.TryParse(quantityText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal quantity)
                || !decimal.TryParse(rateText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal percent)
                || quantity <= 0 || percent is < 0 or > 100)
            {
                return false;
            }

            tiers.Add(new VolumeDiscountTier(quantity, ToRate(percent)));
        }

        return true;
    }

    /// <summary>Convierte una tasa (0.16) en porcentaje (16) para mostrarla.</summary>
    private static decimal ToPercent(decimal rate) => Math.Clamp(rate * 100m, 0m, 100m);

    /// <summary>Convierte un porcentaje capturado (16) en tasa (0.16).</summary>
    private static decimal ToRate(decimal percent) => Math.Round(percent / 100m, 4);
}
