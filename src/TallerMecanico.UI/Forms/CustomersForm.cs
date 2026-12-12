using TallerMecanico.Domain.Entities;
using TallerMecanico.UI.Infrastructure;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Módulo de clientes y sus vehículos: búsqueda en tiempo real, alta, edición y baja lógica.
/// El formulario solo captura y muestra datos; las validaciones y la persistencia están en
/// <see cref="Services.Business.CustomerService"/>.
/// </summary>
public partial class CustomersForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Relaciona cada campo validado con su control, para marcar el error junto al control.</summary>
    private readonly Dictionary<string, Control> _fieldControls;
    /// <summary>Cliente que se está editando.</summary>
    private Customer _current = new();
    /// <summary>Indica que se están llenando los controles; evita marcar cambios.</summary>
    private bool _isBinding;
    /// <summary>Indica si hay cambios sin guardar.</summary>
    private bool _isDirty;
    /// <summary>Indica que se está restaurando la selección de la tabla; evita cargar otro cliente.</summary>
    private bool _restoringSelection;

    /// <summary>
    /// Crea el formulario.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    public CustomersForm(AppServices services)
    {
        _services = services;
        InitializeComponent();
        UiTheme.StyleGrid(dgvCustomers);
        UiTheme.StyleGrid(dgvVehicles);
        UiTheme.StylePrimary(btnSaveCustomer);

        // Relación propiedad del dominio → control, para marcar errores de validación con el ErrorProvider.
        _fieldControls = new Dictionary<string, Control>
        {
            [nameof(Customer.FullName)] = txtFullName,
            [nameof(Customer.Phone)] = txtPhone,
            [nameof(Customer.Email)] = txtEmail,
            [nameof(Customer.Address)] = txtAddress
        };
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    /// <summary>Prepara un cliente vacío, carga la lista y pone el foco en la búsqueda.</summary>
    private async void CustomersForm_Load(object sender, EventArgs e)
    {
        BindCustomer(new Customer());
        await SearchAsync();
        txtSearch.Focus();
    }

    /// <summary>Pide confirmación si hay cambios sin guardar.</summary>
    private void CustomersForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_isDirty && !Dialogs.Confirm(this, "Msg_DiscardChanges"))
        {
            e.Cancel = true;
        }
    }

    /// <summary>Atajos: Ctrl+S guardar, Ctrl+N nuevo, Ctrl+F buscar, Esc cerrar.</summary>
    private async void CustomersForm_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.S)
        {
            e.SuppressKeyPress = true;
            await SaveAsync();
        }
        else if (e.Control && e.KeyCode == Keys.N)
        {
            e.SuppressKeyPress = true;
            btnNewCustomer.PerformClick();
        }
        else if (e.Control && e.KeyCode == Keys.F)
        {
            e.SuppressKeyPress = true;
            txtSearch.Focus();
            txtSearch.SelectAll();
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            Close();
        }
    }

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        base.ApplyLanguage();
        UpdateEditTitle();
    }

    // =====================================================================
    //  Búsqueda en tiempo real (con retardo para no consultar en cada tecla)
    // =====================================================================

    /// <summary>Reinicia el temporizador: la búsqueda se hace cuando el usuario deja de escribir.</summary>
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        tmrSearch.Stop();
        tmrSearch.Start();
    }

    /// <summary>Busca cuando vence el temporizador.</summary>
    private async void tmrSearch_Tick(object sender, EventArgs e)
    {
        tmrSearch.Stop();
        await SearchAsync();
    }

    /// <summary>Con Enter busca de inmediato, sin esperar al temporizador.</summary>
    private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            tmrSearch.Stop();
            await SearchAsync();
        }
        else if (e.KeyCode == Keys.Down && dgvCustomers.Rows.Count > 0)
        {
            e.SuppressKeyPress = true;
            dgvCustomers.Focus();
        }
    }

    /// <summary>Repite la búsqueda al mostrar u ocultar los clientes dados de baja.</summary>
    private async void chkIncludeInactive_CheckedChanged(object sender, EventArgs e) => await SearchAsync();

    /// <summary>Consulta clientes y conserva la selección.</summary>
    private async Task SearchAsync(int? selectId = null)
    {
        selectId ??= _current.IsNew ? null : _current.Id;
        IReadOnlyList<Customer> customers = [];
        await RunAsync(async () => customers = await _services.Customers.SearchAsync(txtSearch.Text, chkIncludeInactive.Checked));

        _restoringSelection = true;
        dgvCustomers.DataSource = customers.ToList();
        dgvCustomers.ClearSelection();
        foreach (DataGridViewRow row in dgvCustomers.Rows)
        {
            if (row.DataBoundItem is Customer c && c.Id == selectId)
            {
                row.Selected = true;
                dgvCustomers.CurrentCell = row.Cells[0];
                break;
            }
        }

        _restoringSelection = false;
    }

    /// <summary>Los clientes dados de baja se muestran en gris.</summary>
    private void dgvCustomers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvCustomers.Rows[e.RowIndex].DataBoundItem is Customer { IsActive: false })
        {
            e.CellStyle!.ForeColor = Color.Gray;
            e.CellStyle.Font = new Font(dgvCustomers.Font, FontStyle.Italic);
        }
    }

    /// <summary>Al seleccionar un cliente se cargan sus datos y vehículos (avisando si hay cambios sin guardar).</summary>
    private async void dgvCustomers_SelectionChanged(object sender, EventArgs e)
    {
        // Se usa SelectedRows (no CurrentRow) porque ClearSelection conserva la fila actual.
        if (_restoringSelection
            || dgvCustomers.SelectedRows.Count == 0
            || dgvCustomers.SelectedRows[0].DataBoundItem is not Customer selected
            || selected.Id == _current.Id)
        {
            return;
        }

        if (_isDirty && !Dialogs.Confirm(this, "Msg_DiscardChanges"))
        {
            await SearchAsync(_current.IsNew ? -1 : _current.Id);
            return;
        }

        BindCustomer(selected);
        await LoadVehiclesAsync();
    }

    // =====================================================================
    //  Edición del cliente
    // =====================================================================

    /// <summary>Copia la entidad a los controles.</summary>
    private void BindCustomer(Customer customer)
    {
        _isBinding = true;
        _current = customer;
        txtFullName.Text = customer.FullName;
        txtPhone.Text = customer.Phone;
        txtEmail.Text = customer.Email;
        txtAddress.Text = customer.Address;
        chkIsMember.Checked = customer.IsMember;
        _isBinding = false;

        _isDirty = false;
        errValidation.Clear();
        btnDeactivateCustomer.Enabled = !customer.IsNew && customer.IsActive;
        grpVehicles.Enabled = !customer.IsNew && customer.IsActive;
        if (customer.IsNew)
        {
            dgvVehicles.DataSource = null;
        }

        UpdateEditTitle();
    }

    /// <summary>Copia los controles a una entidad nueva (sin modificar la original hasta guardar).</summary>
    private Customer ReadCustomer() => new()
    {
        Id = _current.Id,
        FullName = txtFullName.Text,
        Phone = txtPhone.Text,
        Email = txtEmail.Text,
        Address = txtAddress.Text,
        IsMember = chkIsMember.Checked,
        IsActive = _current.IsActive,
        CreatedAt = _current.CreatedAt
    };

    /// <summary>Actualiza el título del recuadro de edición; agrega * si hay cambios sin guardar.</summary>
    private void UpdateEditTitle() =>
        grpCustomer.Text = _current.IsNew
            ? Localizer.T("Customer_NewTitle")
            : Localizer.F("Customer_EditTitle", _current.FullName) + (_isDirty ? " *" : string.Empty);

    /// <summary>Marca el formulario como modificado cuando el usuario cambia un campo.</summary>
    private void EditField_Changed(object? sender, EventArgs e)
    {
        if (_isBinding)
        {
            return;
        }

        _isDirty = true;
        UpdateEditTitle();
    }

    /// <summary>El teléfono solo acepta dígitos (evento de teclado).</summary>
    private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
            System.Media.SystemSounds.Beep.Play();
        }
    }

    /// <summary>Limpia el formulario para capturar un cliente nuevo; antes confirma si hay cambios sin guardar.</summary>
    private void btnNewCustomer_Click(object sender, EventArgs e)
    {
        if (_isDirty && !Dialogs.Confirm(this, "Msg_DiscardChanges"))
        {
            return;
        }

        dgvCustomers.ClearSelection();
        BindCustomer(new Customer());
        txtFullName.Focus();
    }

    /// <summary>Guarda el cliente (Ctrl+S).</summary>
    private async void btnSaveCustomer_Click(object sender, EventArgs e) => await SaveAsync();

    /// <summary>Valida y guarda mediante el servicio; los errores se marcan junto a cada campo.</summary>
    private async Task SaveAsync()
    {
        Customer customer = ReadCustomer();
        bool isNew = customer.IsNew;
        if (await RunAsync(() => _services.Customers.SaveAsync(customer), errValidation, _fieldControls))
        {
            _isDirty = false;
            BindCustomer(customer);
            await SearchAsync(customer.Id);
            await LoadVehiclesAsync();
            Dialogs.Info(this, isNew ? "Msg_CustomerCreated" : "Msg_CustomerUpdated", customer.FullName);
        }
    }

    /// <summary>Descarta los cambios y vuelve a mostrar los datos guardados.</summary>
    private void btnCancelEdit_Click(object sender, EventArgs e) => BindCustomer(_current);

    /// <summary>Da de baja lógica al cliente y a sus vehículos, previa confirmación.</summary>
    private async void btnDeactivateCustomer_Click(object sender, EventArgs e)
    {
        if (_current.IsNew || !Dialogs.Confirm(this, "Msg_ConfirmDeactivateCustomer", _current.FullName))
        {
            return;
        }

        int id = _current.Id;
        if (await RunAsync(() => _services.Customers.DeactivateAsync(id)))
        {
            BindCustomer(new Customer());
            await SearchAsync();
        }
    }

    // =====================================================================
    //  Vehículos del cliente
    // =====================================================================

    /// <summary>Carga los vehículos del cliente actual; un cliente nuevo aún no tiene.</summary>
    private async Task LoadVehiclesAsync()
    {
        if (_current.IsNew)
        {
            dgvVehicles.DataSource = null;
            return;
        }

        IReadOnlyList<Vehicle> vehicles = [];
        int customerId = _current.Id;
        await RunAsync(async () => vehicles = await _services.Customers.GetVehiclesAsync(customerId));
        dgvVehicles.DataSource = vehicles.ToList();
        bool hasVehicle = vehicles.Count > 0;
        btnEditVehicle.Enabled = hasVehicle;
        btnDeactivateVehicle.Enabled = hasVehicle;
    }

    /// <summary>Abre el diálogo para registrar un vehículo del cliente actual.</summary>
    private async void btnAddVehicle_Click(object sender, EventArgs e) =>
        await EditVehicleAsync(new Vehicle { CustomerId = _current.Id });

    /// <summary>Abre el vehículo seleccionado para editarlo.</summary>
    private async void btnEditVehicle_Click(object sender, EventArgs e)
    {
        if (dgvVehicles.CurrentRow?.DataBoundItem is Vehicle vehicle)
        {
            await EditVehicleAsync(vehicle);
        }
    }

    /// <summary>Doble clic en un vehículo lo abre para editarlo.</summary>
    private async void dgvVehicles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvVehicles.Rows[e.RowIndex].DataBoundItem is Vehicle vehicle)
        {
            await EditVehicleAsync(vehicle);
        }
    }

    /// <summary>Abre el diálogo de vehículo y recarga la lista si se guardó.</summary>
    private async Task EditVehicleAsync(Vehicle vehicle)
    {
        using VehicleDialog dialog = new(_services, vehicle);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await LoadVehiclesAsync();
            await SearchAsync(_current.Id); // Actualiza el contador de vehículos.
        }
    }

    /// <summary>Da de baja lógica el vehículo seleccionado, previa confirmación.</summary>
    private async void btnDeactivateVehicle_Click(object sender, EventArgs e)
    {
        if (dgvVehicles.CurrentRow?.DataBoundItem is not Vehicle vehicle
            || !Dialogs.Confirm(this, "Msg_ConfirmDeactivateVehicle", vehicle.DisplayName))
        {
            return;
        }

        if (await RunAsync(() => _services.Customers.DeactivateVehicleAsync(vehicle.Id)))
        {
            await LoadVehiclesAsync();
            await SearchAsync(_current.Id);
        }
    }
}
