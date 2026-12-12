using TallerMecanico.Domain.Enums;
using TallerMecanico.Services.Business;

namespace TallerMecanico.UI.Infrastructure;

/// <summary>
/// Paleta y tipografía comunes. Los colores del tablero tienen buen contraste con texto oscuro
/// y además se acompañan de texto (estatus) para no depender solo del color.
/// </summary>
public static class UiTheme
{
    /// <summary>Fuente base de todos los formularios.</summary>
    public static readonly Font BaseFont = new("Segoe UI", 10F);

    /// <summary>Fuente para títulos de sección.</summary>
    public static readonly Font TitleFont = new("Segoe UI Semibold", 13F);

    /// <summary>Fuente para importes totales.</summary>
    public static readonly Font TotalFont = new("Segoe UI", 12F, FontStyle.Bold);

    /// <summary>Color de acento (botones principales, encabezados).</summary>
    public static readonly Color Accent = Color.FromArgb(31, 78, 121);

    /// <summary>Color de éxito.</summary>
    public static readonly Color Success = Color.FromArgb(25, 135, 84);

    /// <summary>Color de error.</summary>
    public static readonly Color Danger = Color.FromArgb(176, 42, 55);

    /// <summary>
    /// Ícono de la aplicación (el mismo del ejecutable), incrustado como recurso para que cada
    /// ventana use el tamaño adecuado en la barra de título y en la barra de tareas.
    /// </summary>
    public static readonly Icon? AppIcon = LoadAppIcon();

    /// <summary>Lee el ícono incrustado en el ensamblado; <c>null</c> si no se encuentra.</summary>
    private static Icon? LoadAppIcon()
    {
        using Stream? stream = typeof(UiTheme).Assembly.GetManifestResourceStream("TallerMecanico.UI.app.ico");
        return stream is null ? null : new Icon(stream);
    }

    /// <summary>
    /// Color de fondo de una fila según la urgencia de la orden.
    /// </summary>
    /// <param name="urgency">Urgencia calculada.</param>
    /// <returns>Color de fondo.</returns>
    public static Color UrgencyBackColor(OrderUrgency urgency) => urgency switch
    {
        OrderUrgency.Overdue => Color.FromArgb(248, 215, 218),
        OrderUrgency.Express => Color.FromArgb(255, 229, 204),
        OrderUrgency.InProgress => Color.FromArgb(214, 234, 248),
        OrderUrgency.Soon => Color.FromArgb(255, 243, 205),
        OrderUrgency.Done => Color.FromArgb(212, 237, 218),
        OrderUrgency.Cancelled => Color.FromArgb(226, 227, 229),
        _ => Color.White
    };

    /// <summary>
    /// Color de texto de una fila según la urgencia.
    /// </summary>
    /// <param name="urgency">Urgencia calculada.</param>
    /// <returns>Color de texto.</returns>
    public static Color UrgencyForeColor(OrderUrgency urgency) => urgency switch
    {
        OrderUrgency.Overdue => Color.FromArgb(114, 28, 36),
        OrderUrgency.Cancelled => Color.DimGray,
        _ => Color.Black
    };

    /// <summary>
    /// Color de fondo de una fila de la previsualización CSV según la acción decidida.
    /// </summary>
    /// <param name="action">Acción de reconciliación.</param>
    /// <returns>Color de fondo.</returns>
    public static Color ImportActionColor(ImportAction action) => action switch
    {
        ImportAction.Insert => Color.FromArgb(212, 237, 218),
        ImportAction.Update => Color.FromArgb(255, 243, 205),
        _ => Color.White
    };

    /// <summary>
    /// Aplica el estilo estándar a una tabla: selección por fila, sin edición, encabezados resaltados.
    /// </summary>
    /// <param name="grid">Tabla.</param>
    public static void StyleGrid(DataGridView grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Accent;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font(BaseFont, FontStyle.Bold);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 101, 164);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.RowTemplate.Height = 28;
    }

    /// <summary>
    /// Resalta un botón como acción principal.
    /// </summary>
    /// <param name="button">Botón.</param>
    public static void StylePrimary(Button button)
    {
        ArgumentNullException.ThrowIfNull(button);
        button.BackColor = Accent;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
    }
}
