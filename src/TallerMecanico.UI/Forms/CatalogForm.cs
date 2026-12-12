using TallerMecanico.Domain.Entities;
using TallerMecanico.UI.Infrastructure;

namespace TallerMecanico.UI.Forms;

/// <summary>
/// Consulta del catálogo de servicios y refacciones, con acceso a la importación masiva CSV.
/// </summary>
public partial class CatalogForm : LocalizedForm
{
    /// <summary>Servicios de la aplicación: repositorios, reglas de negocio y configuración.</summary>
    private readonly AppServices _services;
    /// <summary>Número de conceptos mostrados, para el contador.</summary>
    private int _itemCount;

    /// <summary>
    /// Crea el formulario.
    /// </summary>
    /// <param name="services">Servicios de la aplicación.</param>
    public CatalogForm(AppServices services)
    {
        _services = services;
        InitializeComponent();
        UiTheme.StyleGrid(dgvCatalog);
        UiTheme.StylePrimary(btnImportCsv);
    }

    /// <inheritdoc />
    protected override ToolTip? FormToolTip => ttpHelp;

    /// <inheritdoc />
    protected override void ApplyLanguage()
    {
        base.ApplyLanguage();
        lblCatalogCount.Text = Localizer.F("Catalog_Count", _itemCount);
        dgvCatalog.Invalidate();
    }

    /// <summary>Carga el catálogo al abrir la ventana.</summary>
    private async void CatalogForm_Load(object sender, EventArgs e) => await SearchAsync();

    /// <summary>Esc cierra, Ctrl+I importa.</summary>
    private void CatalogForm_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            Close();
        }
        else if (e.Control && e.KeyCode == Keys.I)
        {
            btnImportCsv.PerformClick();
        }
    }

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

    /// <summary>Busca conceptos con el texto capturado y actualiza la tabla y el contador.</summary>
    private async Task SearchAsync()
    {
        IReadOnlyList<CatalogItem> items = [];
        await RunAsync(async () => items = await _services.Catalog.SearchAsync(txtSearch.Text));
        dgvCatalog.DataSource = items.ToList();
        _itemCount = items.Count;
        lblCatalogCount.Text = Localizer.F("Catalog_Count", _itemCount);
    }

    /// <summary>Traduce los valores de enumeración y da formato de moneda al precio.</summary>
    private void dgvCatalog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is Enum value)
        {
            e.Value = Localizer.EnumText(value);
            e.FormattingApplied = true;
        }
        else if (e.ColumnIndex == colUnitPrice.Index && e.Value is decimal price)
        {
            e.Value = Localizer.Money(price);
            e.FormattingApplied = true;
        }
    }

    /// <summary>Abre el asistente de importación y recarga el catálogo si se sincronizó.</summary>
    private async void btnImportCsv_Click(object sender, EventArgs e)
    {
        using CsvImportForm form = new(_services);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            await SearchAsync();
        }
    }
}
