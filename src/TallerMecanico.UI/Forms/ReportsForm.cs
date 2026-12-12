using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Csv;
using TallerMecanico.UI.Infrastructure;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Reportes de órdenes cerradas y corte de caja del día, con exportación a CSV.
/// Las columnas se generan según el reporte elegido y se traducen al idioma activo,
/// incluidos los encabezados del archivo exportado.
/// </summary>
public partial class ReportsForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Órdenes del último reporte de órdenes cerradas.</summary>
    private IReadOnlyList<ServiceOrder> _closedOrders = [];
    /// <summary>Renglones del último corte de caja.</summary>
    private IReadOnlyList<CashCutLine> _cashCut = [];
    /// <summary>Indica si el último reporte se generó bien y se puede exportar.</summary>
    private bool _hasData;

    /// <summary>
    /// Crea el formulario.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    public ReportsForm(AppServices services)
    {
        _services = services;
        InitializeComponent();
        UiTheme.StyleGrid(dgvReport);
        UiTheme.StylePrimary(btnGenerate);
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        base.ApplyLanguage();
        if (rbCashCut.Checked)
        {
            lblFrom.Text = Localizer.T("lblDay");
        }

        sfdExport.Title = Localizer.T("Report_SaveTitle");
        UpdateTotalLabel();
        dgvReport.Invalidate();
    }

    /// <summary>Propone la última semana como rango y configura las columnas.</summary>
    private void ReportsForm_Load(object sender, EventArgs e)
    {
        dtpFrom.Value = DateTime.Today.AddDays(-7);
        dtpTo.Value = DateTime.Today;
        ConfigureColumns();
    }

    /// <summary>El corte de caja es de un solo día: se oculta la fecha final.</summary>
    private void ReportType_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: false })
        {
            return;
        }

        bool isCashCut = rbCashCut.Checked;
        lblTo.Visible = !isCashCut;
        dtpTo.Visible = !isCashCut;
        lblFrom.Text = Localizer.T(isCashCut ? "lblDay" : "lblFrom");
        if (isCashCut)
        {
            dtpFrom.Value = DateTime.Today;
        }

        _hasData = false;
        ConfigureColumns();
    }

    /// <summary>Consulta el reporte elegido.</summary>
    private async void btnGenerate_Click(object sender, EventArgs e)
    {
        if (!rbCashCut.Checked && dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            Dialogs.Warning(this, "Val_DateRange");
            return;
        }

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;
        bool isCashCut = rbCashCut.Checked;
        _hasData = await RunAsync(async () =>
        {
            if (isCashCut)
            {
                _cashCut = await _services.Reports.GetCashCutAsync(from);
            }
            else
            {
                _closedOrders = await _services.Reports.GetClosedOrdersAsync(from, to);
            }
        });

        dgvReport.DataSource = isCashCut ? _cashCut.ToList() : _closedOrders.ToList();
        btnExportCsv.Enabled = _hasData && dgvReport.Rows.Count > 0;
        UpdateTotalLabel();
        if (_hasData && dgvReport.Rows.Count == 0)
        {
            Dialogs.Info(this, "Msg_ReportEmpty");
        }
    }

    /// <summary>Exporta el reporte mostrado a un archivo CSV con encabezados en el idioma activo.</summary>
    private async void btnExportCsv_Click(object sender, EventArgs e)
    {
        bool isCashCut = rbCashCut.Checked;
        sfdExport.FileName = isCashCut
            ? $"corte_caja_{dtpFrom.Value:yyyyMMdd}.csv"
            : $"ordenes_cerradas_{dtpFrom.Value:yyyyMMdd}_{dtpTo.Value:yyyyMMdd}.csv";
        if (sfdExport.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        string path = sfdExport.FileName;
        List<string> headers = dgvReport.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).ToList();
        bool exported = await RunAsync(async () =>
        {
            // El using garantiza que el archivo se cierre aun si ocurre un error al escribir.
            await using StreamWriter writer = CsvExportService.CreateFileWriter(path);
            if (isCashCut)
            {
                _services.CsvExport.WriteCashCut(writer, _cashCut, headers, t => Localizer.EnumText(t), Localizer.T("Report_TotalRow"));
            }
            else
            {
                _services.CsvExport.WriteClosedOrders(writer, _closedOrders, headers, t => Localizer.EnumText(t));
            }
        });

        if (exported)
        {
            Dialogs.Info(this, "Msg_ExportDone", path);
        }
    }

    /// <summary>Crea las columnas del reporte elegido (el orden coincide con el del CSV exportado).</summary>
    private void ConfigureColumns()
    {
        dgvReport.DataSource = null;
        dgvReport.Columns.Clear();
        btnExportCsv.Enabled = false;

        if (rbCashCut.Checked)
        {
            AddColumn("colServiceType", nameof(CashCutLine.ServiceType), fill: true);
            AddColumn("colOrderCount", nameof(CashCutLine.OrderCount));
            AddMoneyColumn("colSubtotal", nameof(CashCutLine.Subtotal));
            AddMoneyColumn("colDiscount", nameof(CashCutLine.Discounts));
            AddMoneyColumn("colSurcharge", nameof(CashCutLine.Surcharges));
            AddMoneyColumn("colTax", nameof(CashCutLine.Taxes));
            AddMoneyColumn("colTotal", nameof(CashCutLine.Total));
        }
        else
        {
            AddColumn("colOrderId", nameof(ServiceOrder.Id));
            AddColumn("colClosedAt", nameof(ServiceOrder.ClosedAt)).DefaultCellStyle.Format = "g";
            AddColumn("colCustomer", nameof(ServiceOrder.CustomerName), fill: true);
            AddColumn("colVehicle", nameof(ServiceOrder.VehicleDescription), fill: true);
            AddColumn("colTechnician", nameof(ServiceOrder.TechnicianName));
            AddColumn("colServiceType", nameof(ServiceOrder.ServiceType));
            AddMoneyColumn("colSubtotal", nameof(ServiceOrder.Subtotal));
            AddMoneyColumn("colDiscount", nameof(ServiceOrder.DiscountAmount));
            AddMoneyColumn("colSurcharge", nameof(ServiceOrder.SurchargeAmount));
            AddMoneyColumn("colTax", nameof(ServiceOrder.TaxAmount));
            AddMoneyColumn("colTotal", nameof(ServiceOrder.Total));
        }

        Localizer.Apply(dgvReport);
        UpdateTotalLabel();
    }

    /// <summary>Agrega a la tabla una columna de texto enlazada a una propiedad.</summary>
    private DataGridViewTextBoxColumn AddColumn(string name, string property, bool fill = false)
    {
        DataGridViewTextBoxColumn column = new()
        {
            Name = name,
            DataPropertyName = property,
            AutoSizeMode = fill ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.AllCells,
            // Sin mínimo, las columnas de relleno quedan casi invisibles cuando las demás ocupan el ancho.
            MinimumWidth = fill ? 160 : 5
        };
        dgvReport.Columns.Add(column);
        return column;
    }

    /// <summary>Agrega una columna de importe alineada a la derecha con dos decimales.</summary>
    private void AddMoneyColumn(string name, string property)
    {
        DataGridViewTextBoxColumn column = AddColumn(name, property);
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        column.DefaultCellStyle.Format = "N2";
    }

    /// <summary>
    /// Traduce el tipo de servicio al idioma activo; sin esto la tabla mostraría el nombre
    /// interno de la enumeración (Standard, Express, Warranty).
    /// </summary>
    private void dgvReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvReport.Columns[e.ColumnIndex].Name == "colServiceType" && e.Value is Enum value)
        {
            e.Value = Localizer.EnumText(value);
            e.FormattingApplied = true;
        }
    }

    /// <summary>Muestra el total cobrado del reporte.</summary>
    private void UpdateTotalLabel()
    {
        if (!_hasData)
        {
            lblReportTotal.Text = string.Empty;
            return;
        }

        decimal total = rbCashCut.Checked ? _cashCut.Sum(c => c.Total) : _closedOrders.Sum(o => o.Total);
        int count = rbCashCut.Checked ? _cashCut.Sum(c => c.OrderCount) : _closedOrders.Count;
        lblReportTotal.Text = Localizer.F("Report_Total", count, Localizer.Money(total));
    }
}