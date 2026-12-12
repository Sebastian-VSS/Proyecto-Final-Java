using System.Globalization;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Scheduling;
using TallerMecanico.UI.Infrastructure;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Alta y edición de órdenes de servicio: vincula cliente, vehículo, técnico y horario,
/// muestra en vivo la disponibilidad del técnico (Reto 1) y el costo calculado por la
/// estrategia polimórfica del tipo de servicio (Reto 3).
/// </summary>
public partial class ServiceOrderForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Orden que se está capturando o editando.</summary>
    private readonly ServiceOrder _order;
    /// <summary>Fuente de datos de la tabla de renglones.</summary>
    private readonly BindingSource _linesSource = new();
    /// <summary>Relaciona cada campo validado con su control, para marcar el error junto al control.</summary>
    private readonly Dictionary<string, Control> _fieldControls;
    /// <summary>Indica que el formulario está cargando datos; evita recalcular y marcar cambios.</summary>
    private bool _isLoading = true;
    /// <summary>Indica si hay cambios sin guardar.</summary>
    private bool _isDirty;
    /// <summary>Número de la última revisión de disponibilidad; descarta resultados de revisiones anteriores.</summary>
    private int _availabilityVersion;

    /// <summary>
    /// Crea el formulario.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    /// <param name="order">Orden a editar (con renglones) o <c>null</c> para una nueva.</param>
    public ServiceOrderForm(AppServices services, ServiceOrder? order)
    {
        _services = services;
        _order = order ?? CreateDefaultOrder();
        InitializeComponent();
        UiTheme.StyleGrid(dgvLines);
        dgvLines.ReadOnly = false; // Solo la columna de cantidad es editable.
        UiTheme.StylePrimary(btnSaveOrder);
        dgvLines.DataSource = _linesSource;

        _fieldControls = new Dictionary<string, Control>
        {
            [nameof(ServiceOrder.CustomerId)] = cmbCustomer,
            [nameof(ServiceOrder.VehicleId)] = cmbVehicle,
            [nameof(ServiceOrder.TechnicianId)] = cmbTechnician,
            [nameof(ServiceOrder.ScheduledStart)] = dtpStartTime,
            [nameof(ServiceOrder.ScheduledEnd)] = nudDuration,
            [nameof(ServiceOrder.Diagnosis)] = txtDiagnosis,
            [nameof(ServiceOrder.Lines)] = cmbCatalogItem,
            [nameof(ServiceOrder.Status)] = cmbStatus
        };
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    // =====================================================================
    //  Ciclo de vida
    // =====================================================================

    /// <summary>Carga catálogos (clientes, técnicos, conceptos) y copia la orden a los controles.</summary>
    private async void ServiceOrderForm_Load(object sender, EventArgs e)
    {
        IReadOnlyList<Customer> customers = [];
        IReadOnlyList<Technician> technicians = [];
        IReadOnlyList<CatalogItem> catalog = [];

        bool loaded = await RunAsync(async () =>
        {
            customers = await _services.Customers.SearchAsync(string.Empty, includeInactive: !_order.IsNew);
            technicians = await _services.Orders.GetTechniciansAsync();
            catalog = await _services.Catalog.SearchAsync(string.Empty);
        });

        if (!loaded)
        {
            Close();
            return;
        }

        cmbCustomer.Items.AddRange([.. customers.Where(c => c.IsActive || c.Id == _order.CustomerId)]);
        cmbTechnician.Items.AddRange([.. technicians]);
        cmbCatalogItem.Items.AddRange([.. catalog]);

        await BindOrderAsync();
        _isLoading = false;
        Recalculate();
        RestartAvailabilityCheck();
        (_order.IsNew ? (Control)cmbCustomer : txtDiagnosis).Focus();
    }

    /// <summary>Avisa si hay cambios sin guardar.</summary>
    private void ServiceOrderForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (DialogResult != DialogResult.OK && _isDirty && !Dialogs.Confirm(this, "Msg_DiscardChanges"))
        {
            e.Cancel = true;
            return;
        }

        tmrAvailability.Stop();
    }

    /// <summary>Atajo Ctrl+S para guardar.</summary>
    private void ServiceOrderForm_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.S)
        {
            e.SuppressKeyPress = true;
            btnSaveOrder.PerformClick();
        }
    }

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        bool wasLoading = _isLoading;
        _isLoading = true;
        base.ApplyLanguage();
        Text = _order.IsNew ? Localizer.T("Order_NewTitle") : Localizer.F("Order_EditTitle", _order.Id);
        ListItem<ServiceType>.Fill(cmbServiceType, Enum.GetValues<ServiceType>());
        FillStatusCombo();
        _isLoading = wasLoading;
        dgvLines.Invalidate();
        if (!_isLoading)
        {
            Recalculate();
            RestartAvailabilityCheck();
        }
    }

    // =====================================================================
    //  Enlace entre la entidad y los controles
    // =====================================================================

    /// <summary>Orden nueva con el siguiente horario disponible redondeado a media hora.</summary>
    private ServiceOrder CreateDefaultOrder()
    {
        DateTime now = DateTime.Now;
        DateTime start = now.Date.AddHours(now.Hour).AddMinutes(now.Minute < 30 ? 30 : 60);
        TimeOnly opening = _services.Settings.Current.OpeningTime;
        if (TimeOnly.FromDateTime(start) < opening)
        {
            start = start.Date + opening.ToTimeSpan();
        }
        else if (TimeOnly.FromDateTime(start) >= _services.Settings.Current.ClosingTime)
        {
            start = start.Date.AddDays(1) + opening.ToTimeSpan();
        }

        return new ServiceOrder
        {
            ScheduledStart = start,
            ScheduledEnd = start.AddMinutes(_services.Settings.Current.DefaultOrderDurationMinutes)
        };
    }

    /// <summary>Copia la orden a los controles.</summary>
    private async Task BindOrderAsync()
    {
        cmbCustomer.SelectedItem = cmbCustomer.Items.OfType<Customer>().FirstOrDefault(c => c.Id == _order.CustomerId);
        await LoadVehiclesAsync();
        cmbVehicle.SelectedItem = cmbVehicle.Items.OfType<Vehicle>().FirstOrDefault(v => v.Id == _order.VehicleId);
        cmbTechnician.SelectedItem = cmbTechnician.Items.OfType<Technician>().FirstOrDefault(t => t.Id == _order.TechnicianId);
        ListItem<ServiceType>.Select(cmbServiceType, _order.ServiceType);
        dtpDate.Value = _order.ScheduledStart.Date;
        dtpStartTime.Value = DateTime.Today + _order.ScheduledStart.TimeOfDay;
        nudDuration.Value = Math.Clamp((decimal)_order.Slot.Duration.TotalMinutes, nudDuration.Minimum, nudDuration.Maximum);
        txtDiagnosis.Text = _order.Diagnosis;
        FillStatusCombo();
        RefreshLines();

        // Una orden finalizada o cancelada se muestra en modo de solo lectura.
        bool editable = _order.IsOpen;
        grpGeneral.Enabled = editable;
        flpAddLine.Enabled = editable;
        dgvLines.ReadOnly = !editable;
        btnSaveOrder.Visible = editable;
    }

    /// <summary>Copia los controles a la entidad (antes de calcular, validar o guardar).</summary>
    private void ReadIntoOrder()
    {
        Customer? customer = cmbCustomer.SelectedItem as Customer;
        _order.CustomerId = customer?.Id ?? 0;
        _order.CustomerName = customer?.FullName ?? string.Empty;
        _order.CustomerIsMember = customer?.IsMember ?? false;
        _order.VehicleId = (cmbVehicle.SelectedItem as Vehicle)?.Id ?? 0;
        _order.TechnicianId = (cmbTechnician.SelectedItem as Technician)?.Id ?? 0;
        _order.ServiceType = ListItem<ServiceType>.SelectedValue(cmbServiceType, ServiceType.Standard);

        TimeSpan time = new(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0);
        _order.ScheduledStart = dtpDate.Value.Date + time;
        _order.ScheduledEnd = _order.ScheduledStart.AddMinutes((double)nudDuration.Value);
        _order.Diagnosis = txtDiagnosis.Text.Trim();
    }

    /// <summary>El combo de estatus solo ofrece las transiciones permitidas por el dominio.</summary>
    private void FillStatusCombo()
    {
        OrderStatus[] allowed = _order.IsNew
            ? [OrderStatus.Pending]
            : Enum.GetValues<OrderStatus>().Where(_order.CanChangeStatusTo).ToArray();
        ListItem<OrderStatus>.Fill(cmbStatus, allowed);
        if (cmbStatus.SelectedItem is null || _isLoading)
        {
            ListItem<OrderStatus>.Select(cmbStatus, _order.Status);
        }

        cmbStatus.Enabled = allowed.Length > 1;
    }

    // =====================================================================
    //  Eventos de captura
    // =====================================================================

    /// <summary>Al cambiar de cliente se cargan solo sus vehículos y se recalcula (membresía).</summary>
    private async void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        await LoadVehiclesAsync();
        OrderField_Changed(sender, e);
    }

    /// <summary>Carga los vehículos del cliente elegido.</summary>
    private async Task LoadVehiclesAsync()
    {
        cmbVehicle.Items.Clear();
        if (cmbCustomer.SelectedItem is not Customer customer)
        {
            return;
        }

        IReadOnlyList<Vehicle> vehicles = [];
        await RunAsync(async () => vehicles = await _services.Customers.GetVehiclesAsync(customer.Id));
        cmbVehicle.Items.AddRange([.. vehicles]);
        if (cmbVehicle.Items.Count == 1)
        {
            cmbVehicle.SelectedIndex = 0;
        }
    }

    /// <summary>Cualquier cambio de datos: marca la orden como modificada y recalcula el costo.</summary>
    private void OrderField_Changed(object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        _isDirty = true;
        Recalculate();
    }

    /// <summary>Cambio que afecta la agenda: además se vuelve a verificar la disponibilidad del técnico.</summary>
    private void ScheduleField_Changed(object? sender, EventArgs e)
    {
        OrderField_Changed(sender, e);
        if (!_isLoading)
        {
            RestartAvailabilityCheck();
        }
    }

    // =====================================================================
    //  Renglones
    // =====================================================================

    /// <summary>Agrega el concepto elegido como renglón.</summary>
    private void btnAddLine_Click(object sender, EventArgs e) => AddSelectedLine();

    /// <summary>Enter en el concepto o la cantidad agrega el renglón (evento de teclado).</summary>
    private void AddLineInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            AddSelectedLine();
        }
    }

    /// <summary>Agrega a la orden el concepto elegido con la cantidad indicada y recalcula el costo.</summary>
    private void AddSelectedLine()
    {
        if (cmbCatalogItem.SelectedItem is not CatalogItem item)
        {
            Dialogs.Warning(this, "Msg_SelectCatalogItem");
            cmbCatalogItem.Focus();
            return;
        }

        _order.AddLine(ServiceOrderLine.FromCatalogItem(item, nudQuantity.Value));
        RefreshLines();
        nudQuantity.Value = 1;
        cmbCatalogItem.SelectedIndex = -1;
        cmbCatalogItem.Text = string.Empty;
        cmbCatalogItem.Focus();
        OrderField_Changed(this, EventArgs.Empty);
    }

    /// <summary>Quita el renglón seleccionado.</summary>
    private void btnRemoveLine_Click(object sender, EventArgs e) => RemoveSelectedLine();

    /// <summary>Supr elimina el renglón seleccionado.</summary>
    private void dgvLines_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && !dgvLines.IsCurrentCellInEditMode)
        {
            e.Handled = true;
            RemoveSelectedLine();
        }
    }

    /// <summary>Quita el renglón seleccionado si la orden sigue abierta.</summary>
    private void RemoveSelectedLine()
    {
        if (!_order.IsOpen || dgvLines.CurrentRow?.DataBoundItem is not ServiceOrderLine line)
        {
            return;
        }

        _order.RemoveLine(line);
        RefreshLines();
        OrderField_Changed(this, EventArgs.Empty);
    }

    /// <summary>Vuelve a mostrar los renglones de la orden en la tabla.</summary>
    private void RefreshLines()
    {
        _linesSource.DataSource = _order.Lines.ToList();
        _linesSource.ResetBindings(false);
    }

    /// <summary>Valida la cantidad capturada directamente en la tabla.</summary>
    private void dgvLines_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex != colLineQuantity.Index || !dgvLines.IsCurrentCellInEditMode)
        {
            return;
        }

        bool valid = decimal.TryParse(Convert.ToString(e.FormattedValue, CultureInfo.CurrentCulture),
            NumberStyles.Number, CultureInfo.CurrentCulture, out decimal quantity) && quantity > 0 && quantity <= 999;
        if (!valid)
        {
            e.Cancel = true;
            dgvLines.Rows[e.RowIndex].ErrorText = Localizer.T("Val_Quantity");
        }
    }

    /// <summary>Al terminar de editar una cantidad, limpia el error de la fila y recalcula el costo.</summary>
    private void dgvLines_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        dgvLines.Rows[e.RowIndex].ErrorText = string.Empty;
        OrderField_Changed(sender, e);
        dgvLines.InvalidateRow(e.RowIndex);
    }

    /// <summary>Evita el cuadro de error predeterminado de la tabla (el mensaje lo pone CellValidating).</summary>
    private void dgvLines_DataError(object sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;

    /// <summary>Traduce el tipo de concepto y da formato de moneda a los importes.</summary>
    private void dgvLines_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is CatalogItemType type)
        {
            e.Value = Localizer.EnumText(type);
            e.FormattingApplied = true;
        }
        else if ((e.ColumnIndex == colLineUnitPrice.Index || e.ColumnIndex == colLineTotal.Index) && e.Value is decimal amount)
        {
            e.Value = Localizer.Money(amount);
            e.FormattingApplied = true;
        }
    }

    // =====================================================================
    //  Cálculo y disponibilidad
    // =====================================================================

    /// <summary>
    /// Recalcula con la estrategia del tipo de servicio y muestra el desglose y las reglas aplicadas.
    /// </summary>
    private void Recalculate()
    {
        ReadIntoOrder();
        CostBreakdown cost = _order.IsOpen
            ? _services.Orders.CalculateCost(_order)
            : new CostBreakdown(_order.Subtotal, _order.DiscountAmount, _order.SurchargeAmount, _order.TaxAmount, []);

        lblSubtotalValue.Text = Localizer.Money(cost.Subtotal);
        lblDiscountValue.Text = Localizer.Money(-cost.DiscountAmount);
        lblSurchargeValue.Text = Localizer.Money(cost.SurchargeAmount);
        lblTaxValue.Text = Localizer.Money(cost.TaxAmount);
        lblTotalValue.Text = Localizer.Money(cost.Total);
        lblEndTimeValue.Text = _order.ScheduledEnd.ToString("t", CultureInfo.CurrentCulture);

        lstAdjustments.BeginUpdate();
        lstAdjustments.Items.Clear();
        foreach (CostAdjustment adjustment in cost.Adjustments)
        {
            lstAdjustments.Items.Add($"{Localizer.T(adjustment.RuleKey)} ({adjustment.Rate:P0}): {Localizer.Money(adjustment.Amount)}");
        }

        if (lstAdjustments.Items.Count == 0)
        {
            lstAdjustments.Items.Add(Localizer.T("Rule_None"));
        }

        lstAdjustments.EndUpdate();
    }

    /// <summary>Reinicia el temporizador: la consulta a SQL Server se hace cuando el usuario deja de escribir.</summary>
    private void RestartAvailabilityCheck()
    {
        tmrAvailability.Stop();
        tmrAvailability.Start();
    }

    /// <summary>
    /// RETO 1 en vivo: consulta la agenda del técnico y muestra si el horario está libre o con qué orden se traslapa.
    /// </summary>
    private async void tmrAvailability_Tick(object sender, EventArgs e)
    {
        tmrAvailability.Stop();
        if (!_order.IsOpen || _order.TechnicianId <= 0)
        {
            lblAvailability.Text = string.Empty;
            return;
        }

        int version = ++_availabilityVersion;
        try
        {
            ScheduledSlot? conflict = await _services.Orders.FindScheduleConflictAsync(_order);
            if (version != _availabilityVersion || IsDisposed)
            {
                return; // Llegó una respuesta vieja: el usuario ya cambió el horario.
            }

            if (conflict is not null)
            {
                lblAvailability.ForeColor = UiTheme.Danger;
                lblAvailability.Text = Localizer.F("Availability_Conflict", conflict.ServiceOrderId,
                    conflict.Slot.Start.ToString("t", CultureInfo.CurrentCulture), conflict.Slot.End.ToString("t", CultureInfo.CurrentCulture));
            }
            else if (_order.ServiceType != ServiceType.Express
                     && !ScheduleValidator.IsWithinBusinessHours(_order.Slot, _services.Settings.Current))
            {
                lblAvailability.ForeColor = Color.DarkOrange;
                lblAvailability.Text = Localizer.T("Availability_OutsideHours");
            }
            else
            {
                lblAvailability.ForeColor = UiTheme.Success;
                lblAvailability.Text = Localizer.T("Availability_Free");
            }
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or InvalidOperationException)
        {
            lblAvailability.ForeColor = UiTheme.Danger;
            lblAvailability.Text = Localizer.T("Availability_Unknown");
        }
    }

    // =====================================================================
    //  Guardado
    // =====================================================================

    /// <summary>
    /// Aplica el cambio de estatus (si lo hubo), valida la agenda y guarda encabezado y renglones en una transacción.
    /// </summary>
    private async void btnSaveOrder_Click(object sender, EventArgs e)
    {
        if (dgvLines.IsCurrentCellInEditMode && !dgvLines.EndEdit())
        {
            return;
        }

        ReadIntoOrder();
        OrderStatus previousStatus = _order.Status;
        DateTime? previousClosedAt = _order.ClosedAt;
        OrderStatus newStatus = ListItem<OrderStatus>.SelectedValue(cmbStatus, _order.Status);
        if (newStatus != _order.Status)
        {
            if (newStatus is OrderStatus.Completed or OrderStatus.Cancelled
                && !Dialogs.Confirm(this, newStatus == OrderStatus.Completed ? "Msg_ConfirmComplete" : "Msg_ConfirmCancel", _order.Id))
            {
                return;
            }

            _order.ChangeStatus(newStatus, DateTime.Now);
        }

        btnSaveOrder.Enabled = false;
        if (await RunAsync(() => _services.Orders.SaveAsync(_order), errValidation, _fieldControls))
        {
            _isDirty = false;
            Dialogs.Info(this, "Msg_OrderSaved", _order.Id, Localizer.Money(_order.Total));
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        // Si no se pudo guardar, la orden en memoria regresa a su estatus original para poder reintentar.
        _order.RestorePersistedState(previousStatus, previousClosedAt,
            new CostBreakdown(_order.Subtotal, _order.DiscountAmount, _order.SurchargeAmount, _order.TaxAmount, []));
        btnSaveOrder.Enabled = true;
    }
}
