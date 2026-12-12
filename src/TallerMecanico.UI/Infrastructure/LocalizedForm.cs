using System.ComponentModel;

namespace TallerMecanico.UI.Infrastructure;

/// <summary>
/// Formulario base de la aplicación: aplica el estilo común y se suscribe al evento
/// <see cref="Localizer.LanguageChanged"/> para traducirse en tiempo real.
/// </summary>
public class LocalizedForm : Form
{
    /// <summary>
    /// Crea el formulario base con fuente y escalado comunes.
    /// </summary>
    public LocalizedForm()
    {
        Font = UiTheme.BaseFont;
        AutoScaleMode = AutoScaleMode.Dpi;
        KeyPreview = true; // Permite atajos de teclado a nivel formulario.
        if (UiTheme.AppIcon is not null)
        {
            Icon = UiTheme.AppIcon;
        }
    }

    /// <summary>
    /// Descripciones emergentes del formulario (se traducen junto con los controles).
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected virtual ToolTip? FormToolTip => null;

    /// <summary>
    /// Traduce los controles a partir de su nombre. Las clases derivadas la redefinen para
    /// traducir además contenidos dinámicos (combos de enumeraciones, etiquetas calculadas...).
    /// </summary>
    protected virtual void ApplyLanguage() => Localizer.Apply(this, FormToolTip);

    /// <summary>
    /// Evento de ciclo de vida: al cargar se traduce y se suscribe al cambio de idioma.
    /// </summary>
    /// <param name="e">Datos del evento.</param>
    protected override void OnLoad(EventArgs e)
    {
        if (!DesignMode)
        {
            ApplyLanguage();
            Localizer.LanguageChanged += OnLanguageChanged;
        }

        base.OnLoad(e);
    }

    /// <summary>
    /// Evento de ciclo de vida: al cerrar se cancela la suscripción para evitar fugas de memoria.
    /// </summary>
    /// <param name="e">Datos del evento.</param>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Localizer.LanguageChanged -= OnLanguageChanged;
        base.OnFormClosed(e);
    }

    /// <summary>
    /// Ejecuta una operación asíncrona mostrando el cursor de espera y atrapando errores.
    /// </summary>
    /// <param name="operation">Operación a ejecutar.</param>
    /// <param name="errorProvider">Proveedor de errores para validaciones.</param>
    /// <param name="fieldControls">Mapa propiedad → control.</param>
    /// <returns><c>true</c> si terminó sin errores.</returns>
    protected async Task<bool> RunAsync(
        Func<Task> operation,
        ErrorProvider? errorProvider = null,
        IReadOnlyDictionary<string, Control>? fieldControls = null)
    {
        ArgumentNullException.ThrowIfNull(operation);
        UseWaitCursor = true;
        try
        {
            await operation();
            errorProvider?.Clear();
            return true;
        }
        catch (Exception ex)
        {
            Dialogs.Error(this, ex, errorProvider, fieldControls);
            return false;
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    /// <summary>Manejador del evento global de cambio de idioma.</summary>
    private void OnLanguageChanged(object? sender, EventArgs e) => ApplyLanguage();
}
