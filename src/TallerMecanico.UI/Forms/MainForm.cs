using System.Globalization;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Services.Business;
using TallerMecanico.Services.Settings;
using TallerMecanico.UI.Infrastructure;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Vistas disponibles en el tablero.
/// </summary>
public enum DashboardView
{
    /// <summary>Todas las órdenes Pendientes y En proceso, de cualquier fecha.</summary>
    OpenOrders,

    /// <summary>Todas las órdenes (cualquier estatus) programadas en el día elegido.</summary>
    DaySchedule
}

/// <summary>
/// Ventana principal: tablero de auditoría e inspección visual de órdenes con código de colores
/// y panel lateral de detalle. Es también el punto de acceso a todos los módulos.
/// </summary>
public partial class MainForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Fuente de datos de la tabla; permite aplicar el filtro rápido sin volver a consultar.</summary>
    private readonly BindingSource _ordersSource = new();
    /// <summary>Órdenes cargadas para la vista actual.</summary>
    private List<ServiceOrder> _orders = [];
    /// <summary>Orden seleccionada en la tabla.</summary>
    private ServiceOrder? _selectedOrder;
    /// <summary>Número de la última consulta del detalle; descarta respuestas que llegan después de cambiar la selección.</summary>
    private int _detailRequestVersion;
    /// <summary>Evita que llenar el selector de idioma dispare un cambio de idioma.</summary>
    private bool _suppressLanguageEvent;
    /// <summary>Evita que llenar el selector de vista vuelva a cargar las órdenes.</summary>
    private bool _suppressViewEvent;

    /// <summary>
    /// Crea el tablero.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    public MainForm(AppServices services)
    {
        _services = services;
        InitializeComponent();
        UiTheme.StyleGrid(dgvOrders);
        UiTheme.StyleGrid(dgvDetailLines);
        UiTheme.StylePrimary(btnEditOrder);
        dgvOrders.DataSource = _ordersSource;
        ColorLegend();
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    // =====================================================================
    //  Ciclo de vida del formulario
    // =====================================================================

    /// <summary>Carga inicial: combos, suscripción a eventos propios y reloj.</summary>
    private void MainForm_Load(object sender, EventArgs e)
    {
        _suppressLanguageEvent = true;
        cmbLanguage.Items.Add(new ListItem<string>("es", "Español"));
        cmbLanguage.Items.Add(new ListItem<string>("en", "English"));
        cmbLanguage.SelectedIndex = Localizer.CurrentLanguage == "en" ? 1 : 0;
        _suppressLanguageEvent = false;

        dtpDay.Value = DateTime.Today;
        _services.Orders.OrderSaved += Orders_OrderSaved;
        _services.Settings.SettingsChanged += Settings_SettingsChanged;
        tmrClock.Start();
        UpdateClock();
        ShowDetail(null);
    }

    /// <summary>
    /// Al mostrarse por primera vez: avisa si la configuración no se pudo leer y si no hay conexión a SQL Server.
    /// </summary>
    private async void MainForm_Shown(object sender, EventArgs e)
    {
        if (_services.Settings.LastLoadError is { } loadError)
        {
            Dialogs.Warning(this, "Msg_SettingsLoadError", loadError);
        }

        string? connectionError = await _services.ConnectionFactory.TestConnectionAsync();
        if (connectionError is not null)
        {
            if (Dialogs.Confirm(this, "Msg_ConnectionFailed", connectionError))
            {
                OpenSettings();
            }

            return;
        }

        await LoadOrdersAsync();
    }

    /// <summary>Confirma la salida y libera las suscripciones a eventos.</summary>
    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && !Dialogs.Confirm(this, "Msg_ConfirmExit"))
        {
            e.Cancel = true;
            return;
        }

        tmrClock.Stop();
        _services.Orders.OrderSaved -= Orders_OrderSaved;
        _services.Settings.SettingsChanged -= Settings_SettingsChanged;
    }

    /// <summary>Atajos de teclado globales del tablero.</summary>
    private async void MainForm_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.F5:
                e.Handled = true;
                await LoadOrdersAsync();
                break;
            case Keys.F when e.Control:
                e.Handled = true;
                txtQuickFilter.Focus();
                txtQuickFilter.SelectAll();
                break;
            case Keys.Escape when txtQuickFilter.Focused && txtQuickFilter.TextLength > 0:
                e.Handled = true;
                txtQuickFilter.Clear();
                break;
        }
    }

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        base.ApplyLanguage();

        // Rellenar el combo dispara SelectedIndexChanged; se suprime para no recargar sin necesidad.
        _suppressViewEvent = true;
        ListItem<DashboardView>.Fill(cmbView, Enum.GetValues<DashboardView>());
        _suppressViewEvent = false;
        dtpDay.Enabled = ListItem<DashboardView>.SelectedValue(cmbView, DashboardView.OpenOrders) == DashboardView.DaySchedule;

        UpdateTitle();
        UpdateStatusBar();
        UpdateClock();
        ShowDetail(_selectedOrder);
        dgvOrders.Invalidate(); // Vuelve a formatear estatus y tipos traducidos.
    }

    // =====================================================================
    //  Carga y filtrado del tablero
    // =====================================================================

    /// <summary>Consulta las órdenes según la vista elegida y conserva la fila seleccionada.</summary>
    private async Task LoadOrdersAsync()
    {
        int? selectedId = _selectedOrder?.Id;
        DashboardView view = ListItem<DashboardView>.SelectedValue(cmbView, DashboardView.OpenOrders);

        await RunAsync(async () =>
        {
            IReadOnlyList<ServiceOrder> orders = view == DashboardView.OpenOrders
                ? await _services.Orders.GetOpenAsync()
                : await _services.Orders.GetByDayAsync(dtpDay.Value);
            _orders = [.. orders];
        });

        ApplyQuickFilter(selectedId);
    }

    /// <summary>
    /// Filtro en memoria en tiempo real por folio, cliente, vehículo/placas o técnico.
    /// </summary>
    /// <param name="selectId">Orden que se debe volver a seleccionar.</param>
    private void ApplyQuickFilter(int? selectId = null)
    {
        selectId ??= _selectedOrder?.Id;
        string term = txtQuickFilter.Text.Trim();
        List<ServiceOrder> filtered = term.Length == 0
            ? _orders
            : _orders.Where(o =>
                    o.Id.ToString(CultureInfo.InvariantCulture).Contains(term, StringComparison.Ordinal)
                    || o.CustomerName.Contains(term, StringComparison.CurrentCultureIgnoreCase)
                    || o.VehicleDescription.Contains(term, StringComparison.CurrentCultureIgnoreCase)
                    || o.TechnicianName.Contains(term, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

        _ordersSource.DataSource = filtered;
        SelectOrderRow(selectId);
        UpdateStatusBar();
    }

    /// <summary>Selecciona la fila de una orden (si sigue en la lista).</summary>
    private void SelectOrderRow(int? orderId)
    {
        dgvOrders.ClearSelection();
        foreach (DataGridViewRow row in dgvOrders.Rows)
        {
            if (row.DataBoundItem is ServiceOrder order && order.Id == orderId)
            {
                row.Selected = true;
                dgvOrders.CurrentCell = row.Cells[0];
                return;
            }
        }

        ShowDetail(null);
    }

    /// <summary>Cambia la vista del tablero y recarga las órdenes; el selector de día solo se activa en la agenda del día.</summary>
    private async void cmbView_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_suppressViewEvent)
        {
            return;
        }

        dtpDay.Enabled = ListItem<DashboardView>.SelectedValue(cmbView, DashboardView.OpenOrders) == DashboardView.DaySchedule;
        if (Visible)
        {
            await LoadOrdersAsync();
        }
    }

    /// <summary>Recarga la agenda al elegir otro día.</summary>
    private async void dtpDay_ValueChanged(object sender, EventArgs e)
    {
        if (Visible && dtpDay.Enabled)
        {
            await LoadOrdersAsync();
        }
    }

    /// <summary>Aplica el filtro rápido mientras se escribe.</summary>
    private void txtQuickFilter_TextChanged(object sender, EventArgs e) => ApplyQuickFilter();

    /// <summary>Vuelve a consultar las órdenes (F5).</summary>
    private async void tsbRefresh_Click(object sender, EventArgs e) => await LoadOrdersAsync();

    // =====================================================================
    //  Eventos de la tabla
    // =====================================================================

    /// <summary>
    /// Traduce estatus/tipo, formatea importes y pinta cada fila según la urgencia de la orden.
    /// </summary>
    private void dgvOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvOrders.Rows[e.RowIndex].DataBoundItem is not ServiceOrder order)
        {
            return;
        }

        string columnName = dgvOrders.Columns[e.ColumnIndex].Name;
        if (columnName == colStatus.Name || columnName == colServiceType.Name)
        {
            e.Value = e.Value is Enum value ? Localizer.EnumText(value) : e.Value;
            e.FormattingApplied = true;
        }
        else if (columnName == colTotal.Name)
        {
            e.Value = Localizer.Money(order.Total);
            e.FormattingApplied = true;
        }

        OrderUrgency urgency = ServiceOrderService.GetUrgency(order, DateTime.Now);
        e.CellStyle!.BackColor = UiTheme.UrgencyBackColor(urgency);
        e.CellStyle.ForeColor = UiTheme.UrgencyForeColor(urgency);
        if (urgency == OrderUrgency.Overdue)
        {
            e.CellStyle.Font = new Font(dgvOrders.Font, FontStyle.Bold);
        }
    }

    /// <summary>Al cambiar de fila se actualiza el panel lateral de detalle.</summary>
    private async void dgvOrders_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvOrders.SelectedRows.Count == 0 || dgvOrders.SelectedRows[0].DataBoundItem is not ServiceOrder summary)
        {
            ShowDetail(null);
            return;
        }

        // Se muestra de inmediato el resumen y luego se completan los renglones desde SQL Server.
        // El contador evita que una respuesta lenta sobrescriba la de una fila seleccionada después.
        int version = ++_detailRequestVersion;
        ShowDetail(summary);
        try
        {
            ServiceOrder? full = await _services.Orders.GetByIdAsync(summary.Id);
            if (version == _detailRequestVersion && full is not null)
            {
                ShowDetail(full);
            }
        }
        catch (Exception ex)
        {
            Dialogs.Error(this, ex);
        }
    }

    /// <summary>Doble clic en una orden la abre para editarla.</summary>
    private async void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await EditSelectedOrderAsync();
        }
    }

    /// <summary>Enter abre la orden seleccionada.</summary>
    private async void dgvOrders_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            await EditSelectedOrderAsync();
        }
    }

    /// <summary>Da formato de moneda al importe de los renglones del detalle.</summary>
    private void dgvDetailLines_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colLineTotal.Index && e.Value is decimal amount)
        {
            e.Value = Localizer.Money(amount);
            e.FormattingApplied = true;
        }
    }

    // =====================================================================
    //  Panel de detalle y cambios de estatus
    // =====================================================================

    /// <summary>Pinta el panel lateral con la orden indicada (o lo limpia).</summary>
    private void ShowDetail(ServiceOrder? order)
    {
        _selectedOrder = order;
        bool hasOrder = order is not null;

        lblDetailTitle.Text = hasOrder ? Localizer.F("Detail_Title", order!.Id) : Localizer.T("Detail_NoSelection");
        lblDetailCustomerValue.Text = order?.CustomerName ?? string.Empty;
        lblDetailVehicleValue.Text = order?.VehicleDescription ?? string.Empty;
        lblDetailTechnicianValue.Text = order?.TechnicianName ?? string.Empty;
        lblDetailScheduleValue.Text = hasOrder
            ? $"{order!.ScheduledStart:g} – {order.ScheduledEnd:t}"
            : string.Empty;
        lblDetailServiceTypeValue.Text = hasOrder ? Localizer.EnumText(order!.ServiceType) : string.Empty;
        lblDetailStatusValue.Text = hasOrder ? Localizer.EnumText(order!.Status) : string.Empty;
        lblDetailStatusValue.BackColor = hasOrder
            ? UiTheme.UrgencyBackColor(ServiceOrderService.GetUrgency(order!, DateTime.Now))
            : Color.Transparent;
        txtDetailDiagnosis.Text = order?.Diagnosis ?? string.Empty;
        dgvDetailLines.DataSource = order?.Lines.ToList();
        lblDetailTotalsValue.Text = hasOrder
            ? string.Join(Environment.NewLine,
                Localizer.F("Detail_Subtotal", Localizer.Money(order!.Subtotal)),
                Localizer.F("Detail_Discount", Localizer.Money(order.DiscountAmount)),
                Localizer.F("Detail_Surcharge", Localizer.Money(order.SurchargeAmount)),
                Localizer.F("Detail_Tax", Localizer.Money(order.TaxAmount)),
                Localizer.F("Detail_Total", Localizer.Money(order.Total)))
            : string.Empty;

        btnEditOrder.Enabled = hasOrder;
        btnStartOrder.Enabled = order?.Status == OrderStatus.Pending;
        btnCompleteOrder.Enabled = order?.CanChangeStatusTo(OrderStatus.Completed) == true && order.IsOpen;
        btnCancelOrder.Enabled = order?.IsOpen == true;
    }

    /// <summary>Abre la orden seleccionada.</summary>
    private async void btnEditOrder_Click(object sender, EventArgs e) => await EditSelectedOrderAsync();

    /// <summary>Pasa la orden seleccionada a En proceso.</summary>
    private async void btnStartOrder_Click(object sender, EventArgs e) => await ChangeSelectedStatusAsync(OrderStatus.InProgress, null);

    /// <summary>Finaliza la orden seleccionada, previa confirmación.</summary>
    private async void btnCompleteOrder_Click(object sender, EventArgs e) =>
        await ChangeSelectedStatusAsync(OrderStatus.Completed, "Msg_ConfirmComplete");

    /// <summary>Cancela la orden seleccionada, previa confirmación.</summary>
    private async void btnCancelOrder_Click(object sender, EventArgs e) =>
        await ChangeSelectedStatusAsync(OrderStatus.Cancelled, "Msg_ConfirmCancel");

    /// <summary>Cambia el estatus de la orden seleccionada, con confirmación opcional.</summary>
    private async Task ChangeSelectedStatusAsync(OrderStatus newStatus, string? confirmKey)
    {
        if (_selectedOrder is null || (confirmKey is not null && !Dialogs.Confirm(this, confirmKey, _selectedOrder.Id)))
        {
            return;
        }

        int orderId = _selectedOrder.Id;
        await RunAsync(() => _services.Orders.ChangeStatusAsync(orderId, newStatus));
    }

    /// <summary>Abre la orden seleccionada en el formulario de edición.</summary>
    private async Task EditSelectedOrderAsync()
    {
        if (_selectedOrder is null)
        {
            return;
        }

        ServiceOrder? order = null;
        int orderId = _selectedOrder.Id;
        if (await RunAsync(async () => order = await _services.Orders.GetByIdAsync(orderId)) && order is not null)
        {
            using ServiceOrderForm form = new(_services, order);
            form.ShowDialog(this);
        }
    }

    // =====================================================================
    //  Navegación entre módulos
    // =====================================================================

    /// <summary>Abre el formulario de orden nueva (Ctrl+N).</summary>
    private void NewOrder_Click(object sender, EventArgs e)
    {
        using ServiceOrderForm form = new(_services, null);
        form.ShowDialog(this);
    }

    /// <summary>Abre el módulo de clientes y vehículos (Ctrl+K).</summary>
    private void Customers_Click(object sender, EventArgs e)
    {
        using CustomersForm form = new(_services);
        form.ShowDialog(this);
    }

    /// <summary>Abre el catálogo (Ctrl+U).</summary>
    private void Catalog_Click(object sender, EventArgs e)
    {
        using CatalogForm form = new(_services);
        form.ShowDialog(this);
    }

    /// <summary>Abre los reportes (Ctrl+R).</summary>
    private void Reports_Click(object sender, EventArgs e)
    {
        using ReportsForm form = new(_services);
        form.ShowDialog(this);
    }

    /// <summary>Abre la configuración (Ctrl+,).</summary>
    private void mnuSettings_Click(object sender, EventArgs e) => OpenSettings();

    /// <summary>Cierra la aplicación.</summary>
    private void mnuExit_Click(object sender, EventArgs e) => Close();

    /// <summary>Muestra la ventana Acerca de (F1).</summary>
    private void mnuAbout_Click(object sender, EventArgs e) =>
        Dialogs.Info(this, "Msg_About",
            _services.Settings.Current.BusinessName,
            Application.ProductVersion.Split('+')[0],
            _services.Settings.FilePath);

    /// <summary>Abre el panel de configuración y recarga si se guardaron cambios.</summary>
    private async void OpenSettings()
    {
        using SettingsForm form = new(_services);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            await LoadOrdersAsync();
        }
    }

    // =====================================================================
    //  Idioma, eventos propios y reloj
    // =====================================================================

    /// <summary>Cambio de idioma en tiempo real (sin reiniciar).</summary>
    private void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_suppressLanguageEvent && cmbLanguage.SelectedItem is ListItem<string> item)
        {
            Localizer.SetLanguage(item.Value);
        }
    }

    /// <summary>Evento propio del servicio de órdenes: se guardó o cambió una orden.</summary>
    private async void Orders_OrderSaved(object? sender, ServiceOrderEventArgs e)
    {
        if (!IsDisposed)
        {
            await LoadOrdersAsync();
        }
    }

    /// <summary>Evento propio del servicio de configuración: se guardó appsettings.json.</summary>
    private void Settings_SettingsChanged(object? sender, SettingsChangedEventArgs e)
    {
        Localizer.CurrencyCode = e.Settings.Currency;
        UpdateTitle();
        UpdateStatusBar();
        dgvOrders.Invalidate();
    }

    /// <summary>Cada 30 s actualiza el reloj y vuelve a evaluar la urgencia (colores) de las órdenes.</summary>
    private void tmrClock_Tick(object sender, EventArgs e)
    {
        UpdateClock();
        dgvOrders.Invalidate();
    }

    /// <summary>Pone en el título el nombre del negocio y el de la ventana.</summary>
    private void UpdateTitle() => Text = $"{_services.Settings.Current.BusinessName} — {Localizer.T("MainForm")}";

    /// <summary>Muestra la fecha y hora actual en la barra de estado.</summary>
    private void UpdateClock() => tslStatusClock.Text = DateTime.Now.ToString("f", CultureInfo.CurrentCulture);

    /// <summary>Muestra en la barra de estado el negocio, las órdenes en pantalla y cuántas siguen abiertas.</summary>
    private void UpdateStatusBar()
    {
        tslStatusBusiness.Text = _services.Settings.Current.BusinessName;
        tslStatusOrders.Text = Localizer.F("Status_OrderCount", _ordersSource.Count, _orders.Count(o => o.IsOpen));
    }

    /// <summary>Pinta la leyenda con los mismos colores que usa la tabla.</summary>
    private void ColorLegend()
    {
        lblLegendOverdue.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.Overdue);
        lblLegendExpress.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.Express);
        lblLegendInProgress.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.InProgress);
        lblLegendSoon.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.Soon);
        lblLegendNormal.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.Normal);
        lblLegendDone.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.Done);
        lblLegendCancelled.BackColor = UiTheme.UrgencyBackColor(OrderUrgency.Cancelled);
    }
}
