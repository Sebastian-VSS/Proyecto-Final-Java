using TallerMecanico.Domain.Entities;
using TallerMecanico.UI.Infrastructure;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Diálogo modal para registrar o editar un vehículo de un cliente.
/// </summary>
public partial class VehicleDialog : LocalizedForm
{
    private readonly AppServices _services;
    private readonly Vehicle _vehicle;
    private readonly Dictionary<string, Control> _fieldControls;

    /// <summary>
    /// Crea el diálogo.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    /// <param name="vehicle">Vehículo nuevo (Id = 0) o existente.</param>
    public VehicleDialog(AppServices services, Vehicle vehicle)
    {
        _services = services;
        _vehicle = vehicle;
        InitializeComponent();
        UiTheme.StylePrimary(btnAccept);
        nudYear.Maximum = DateTime.Today.Year + 1;
        _fieldControls = new Dictionary<string, Control>
        {
            [nameof(Vehicle.Plate)] = txtPlate,
            [nameof(Vehicle.Make)] = txtMake,
            [nameof(Vehicle.Model)] = txtModel,
            [nameof(Vehicle.Year)] = nudYear,
            [nameof(Vehicle.Vin)] = txtVin
        };
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        base.ApplyLanguage();
        Text = _vehicle.IsNew ? Localizer.T("Vehicle_NewTitle") : Localizer.F("Vehicle_EditTitle", _vehicle.Plate);
    }

    private void VehicleDialog_Load(object sender, EventArgs e)
    {
        txtPlate.Text = _vehicle.Plate;
        txtMake.Text = _vehicle.Make;
        txtModel.Text = _vehicle.Model;
        nudYear.Value = Math.Clamp(_vehicle.Year, (int)nudYear.Minimum, (int)nudYear.Maximum);
        txtVin.Text = _vehicle.Vin;
        txtColor.Text = _vehicle.Color;
    }

    /// <summary>Valida y guarda; el diálogo solo se cierra si el guardado fue exitoso.</summary>
    private async void btnAccept_Click(object sender, EventArgs e)
    {
        Vehicle edited = new()
        {
            Id = _vehicle.Id,
            CustomerId = _vehicle.CustomerId,
            Plate = txtPlate.Text,
            Make = txtMake.Text.Trim(),
            Model = txtModel.Text.Trim(),
            Year = (int)nudYear.Value,
            Vin = txtVin.Text,
            Color = txtColor.Text.Trim()
        };

        btnAccept.Enabled = false;
        if (await RunAsync(() => _services.Customers.SaveVehicleAsync(edited), errValidation, _fieldControls))
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        btnAccept.Enabled = true;
    }
}
