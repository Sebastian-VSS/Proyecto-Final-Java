using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Import;
using TallerMecanico.UI.Infrastructure;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Asistente de importación CSV en tres pasos: seleccionar archivo → previsualizar y auditar
/// (filas válidas con su acción + bitácora de errores por línea) → sincronizar con SQL Server.
/// </summary>
public partial class CsvImportForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Resultado de la auditoría del archivo elegido; <c>null</c> si aún no se elige uno.</summary>
    private CsvAuditResult? _audit;

    /// <summary>
    /// Crea el formulario.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    public CsvImportForm(AppServices services)
    {
        _services = services;
        InitializeComponent();
        UiTheme.StyleGrid(dgvPreview);
        UiTheme.StyleGrid(dgvLog);
        UiTheme.StylePrimary(btnBrowse);
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        base.ApplyLanguage();
        ofdCsv.Title = Localizer.T("Csv_OpenTitle");
        UpdateSummary();
        dgvPreview.Invalidate();
        dgvLog.Invalidate();
    }

    /// <summary>Pasos 1 y 2: elegir archivo, auditarlo y reconciliarlo contra la base de datos (sin modificarla).</summary>
    private async void btnBrowse_Click(object sender, EventArgs e)
    {
        if (ofdCsv.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        txtFilePath.Text = ofdCsv.FileName;
        _audit = null;
        string path = ofdCsv.FileName;
        await RunAsync(async () => _audit = await _services.Catalog.PreviewImportAsync(path));

        dgvPreview.DataSource = _audit?.Rows.ToList();
        dgvLog.DataSource = _audit?.Log.ToList();
        UpdateSummary();
        btnApplyImport.Enabled = _audit?.Rows.Any(r => r.Action != ImportAction.NoChange) == true;
        UiTheme.StylePrimary(btnApplyImport);

        // Si hubo errores se muestra directamente la bitácora para que el usuario los revise.
        tabImport.SelectedTab = _audit?.ErrorCount > 0 && _audit.Rows.Count == 0 ? tabLog : tabPreview;
    }

    /// <summary>Paso 3: sincronización en una sola transacción.</summary>
    private async void btnApplyImport_Click(object sender, EventArgs e)
    {
        if (_audit is null)
        {
            return;
        }

        int changes = _audit.Rows.Count(r => r.Action != ImportAction.NoChange);
        if (_audit.ErrorCount > 0 && !Dialogs.Confirm(this, "Msg_ImportWithErrors", _audit.ErrorCount, changes))
        {
            return;
        }

        ImportSummary? summary = null;
        IReadOnlyList<CatalogImportRow> rows = _audit.Rows;
        btnApplyImport.Enabled = false;
        if (await RunAsync(async () => summary = await _services.Catalog.ApplyImportAsync(rows)) && summary is not null)
        {
            Dialogs.Info(this, "Msg_ImportDone", summary.Inserted, summary.Updated, summary.Unchanged);
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        btnApplyImport.Enabled = true;
    }

    /// <summary>Resumen de la auditoría en el idioma activo.</summary>
    private void UpdateSummary()
    {
        if (_audit is null)
        {
            lblSummary.Text = Localizer.T("Csv_SelectFile");
            return;
        }

        lblSummary.Text = Localizer.F("Csv_Summary",
            _audit.TotalLines,
            _audit.Rows.Count(r => r.Action == ImportAction.Insert),
            _audit.Rows.Count(r => r.Action == ImportAction.Update),
            _audit.Rows.Count(r => r.Action == ImportAction.NoChange),
            _audit.ErrorCount,
            _audit.WarningCount);
        lblSummary.ForeColor = _audit.ErrorCount > 0 ? UiTheme.Danger : UiTheme.Success;
    }

    /// <summary>Colorea cada fila según la acción (insertar/actualizar) y traduce enumeraciones e importes.</summary>
    private void dgvPreview_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPreview.Rows[e.RowIndex].DataBoundItem is not CatalogImportRow row)
        {
            return;
        }

        e.CellStyle!.BackColor = UiTheme.ImportActionColor(row.Action);
        if (e.Value is Enum value)
        {
            e.Value = Localizer.EnumText(value);
            e.FormattingApplied = true;
        }
        else if (e.Value is decimal amount)
        {
            e.Value = Localizer.Money(amount);
            e.FormattingApplied = true;
        }
    }

    /// <summary>Traduce el mensaje de la bitácora con su detalle; los errores en rojo.</summary>
    private void dgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvLog.Rows[e.RowIndex].DataBoundItem is not ImportLogEntry entry)
        {
            return;
        }

        e.CellStyle!.ForeColor = entry.Severity == LogSeverity.Error ? UiTheme.Danger : Color.DarkGoldenrod;
        if (e.ColumnIndex == colLogMessage.Index)
        {
            e.Value = Localizer.F(entry.MessageKey, entry.Detail);
            e.FormattingApplied = true;
        }
        else if (e.Value is Enum value)
        {
            e.Value = Localizer.EnumText(value);
            e.FormattingApplied = true;
        }
    }
}
