using System.Globalization;
using System.Resources;
using TallerMecanico.Domain.Validation;

namespace TallerMecanico.UI.Infrastructure;

/// <summary>
/// Servicio de internacionalización en tiempo de ejecución.
/// Lee los textos de <c>Resources/Strings.resx</c> (español) y <c>Strings.en.resx</c> (inglés)
/// y notifica a todos los formularios abiertos cuando el idioma cambia.
/// </summary>
public static class Localizer
{
    /// <summary>Textos traducidos: Strings.resx (español) y Strings.en.resx (inglés).</summary>
    private static readonly ResourceManager _resources =
        new("TallerMecanico.UI.Resources.Strings", typeof(Localizer).Assembly);

    /// <summary>Cultura que se usa para fechas y moneda en cada idioma.</summary>
    private static readonly Dictionary<string, string> _cultureByLanguage = new()
    {
        ["es"] = "es-MX",
        ["en"] = "en-US"
    };

    /// <summary>
    /// Evento propio: se dispara después de cambiar el idioma. Cada formulario se suscribe
    /// para volver a traducir sus controles sin reiniciar la aplicación.
    /// </summary>
    public static event EventHandler? LanguageChanged;

    /// <summary>Código del idioma activo ("es" o "en").</summary>
    public static string CurrentLanguage { get; private set; } = "es";

    /// <summary>Código de moneda usado al formatear importes.</summary>
    public static string CurrencyCode { get; set; } = "MXN";

    /// <summary>
    /// Cambia el idioma de la interfaz y notifica a los suscriptores.
    /// </summary>
    /// <param name="language">"es" o "en".</param>
    public static void SetLanguage(string language)
    {
        if (!_cultureByLanguage.TryGetValue(language, out string? cultureName))
        {
            language = "es";
            cultureName = _cultureByLanguage[language];
        }

        CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;

        bool changed = language != CurrentLanguage;
        CurrentLanguage = language;
        if (changed)
        {
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Obtiene un texto traducido. Si la clave no existe devuelve la clave entre corchetes para detectarla.
    /// </summary>
    /// <param name="key">Clave del recurso.</param>
    /// <returns>Texto en el idioma activo.</returns>
    public static string T(string key) => TryGet(key) ?? $"[{key}]";

    /// <summary>
    /// Obtiene un texto traducido y le aplica formato.
    /// </summary>
    /// <param name="key">Clave del recurso.</param>
    /// <param name="args">Argumentos; enumeraciones y fechas se traducen/formatean automáticamente.</param>
    /// <returns>Texto formateado.</returns>
    public static string F(string key, params object[] args)
    {
        object[] localizedArgs = args.Select(LocalizeArgument).ToArray();
        return string.Format(CultureInfo.CurrentCulture, T(key), localizedArgs);
    }

    /// <summary>
    /// Intenta obtener un texto; devuelve <c>null</c> si la clave no existe.
    /// </summary>
    /// <param name="key">Clave del recurso.</param>
    /// <returns>Texto o <c>null</c>.</returns>
    public static string? TryGet(string? key) =>
        string.IsNullOrEmpty(key) ? null : _resources.GetString(key, CultureInfo.CurrentUICulture);

    /// <summary>
    /// Traduce el valor de una enumeración usando la clave <c>Tipo_Valor</c> (ej. <c>OrderStatus_Pending</c>).
    /// </summary>
    /// <param name="value">Valor de la enumeración.</param>
    /// <returns>Texto traducido.</returns>
    public static string EnumText(Enum value) =>
        TryGet($"{value.GetType().Name}_{value}") ?? value.ToString();

    /// <summary>
    /// Formatea un importe con símbolo y código de moneda: "$1,250.00 MXN".
    /// </summary>
    /// <param name="amount">Importe.</param>
    /// <returns>Texto formateado.</returns>
    public static string Money(decimal amount)
    {
        string symbol = CurrencyCode switch
        {
            "EUR" => "€",
            "MXN" or "USD" or "CAD" => "$",
            _ => string.Empty
        };
        string sign = amount < 0 ? "-" : string.Empty;
        return $"{sign}{symbol}{Math.Abs(amount).ToString("N2", CultureInfo.CurrentCulture)} {CurrencyCode}";
    }

    /// <summary>
    /// Convierte los errores de validación en un texto con viñetas en el idioma activo.
    /// </summary>
    /// <param name="result">Resultado de validación.</param>
    /// <returns>Mensaje listo para mostrarse.</returns>
    public static string Describe(ValidationResult result) =>
        string.Join(Environment.NewLine, result.Errors.Select(e => "• " + F(e.MessageKey, e.Args)));

    /// <summary>
    /// Aplica las traducciones a un control y a todos sus hijos usando su propiedad <c>Name</c> como clave.
    /// También traduce encabezados de columnas, elementos de menús/barras y descripciones emergentes
    /// (clave <c>Nombre_Tip</c>).
    /// </summary>
    /// <param name="root">Control raíz (normalmente el formulario).</param>
    /// <param name="toolTip">Componente de descripciones emergentes del formulario (opcional).</param>
    public static void Apply(Control root, ToolTip? toolTip = null)
    {
        ArgumentNullException.ThrowIfNull(root);
        ApplyToControl(root, toolTip);
    }

    /// <summary>Recorrido recursivo del árbol de controles.</summary>
    private static void ApplyToControl(Control control, ToolTip? toolTip)
    {
        // Los cuadros de texto y combos editables no se traducen: su Text es dato del usuario.
        bool holdsUserData = control is TextBoxBase or ComboBox or NumericUpDown or DateTimePicker;
        if (!holdsUserData && TryGet(control.Name) is { } text)
        {
            control.Text = text;
        }

        if (toolTip is not null && TryGet(control.Name + "_Tip") is { } tip)
        {
            toolTip.SetToolTip(control, tip);
        }

        switch (control)
        {
            case DataGridView grid:
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (TryGet(column.Name) is { } header)
                    {
                        column.HeaderText = header;
                    }
                }

                break;
            case ToolStrip strip:
                ApplyToItems(strip.Items);
                break;
        }

        foreach (Control child in control.Controls)
        {
            ApplyToControl(child, toolTip);
        }
    }

    /// <summary>Traduce elementos de menús, barras de herramientas y de estado (incluye submenús).</summary>
    private static void ApplyToItems(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            if (item is not ToolStripComboBox && TryGet(item.Name) is { } text)
            {
                item.Text = text;
            }

            if (TryGet(item.Name + "_Tip") is { } tip)
            {
                item.ToolTipText = tip;
            }

            if (item is ToolStripDropDownItem dropDown)
            {
                ApplyToItems(dropDown.DropDownItems);
            }
        }
    }

    /// <summary>Traduce enumeraciones y formatea fechas dentro de los argumentos de un mensaje.</summary>
    private static object LocalizeArgument(object argument) => argument switch
    {
        Enum value => EnumText(value),
        DateTime date => date.ToString("g", CultureInfo.CurrentCulture),
        _ => argument
    };
}
