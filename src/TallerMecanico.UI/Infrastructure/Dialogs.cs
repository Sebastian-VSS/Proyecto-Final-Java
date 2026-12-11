using Microsoft.Data.SqlClient;
using TallerMecanico.Domain.Validation;

namespace TallerMecanico.UI.Infrastructure;

/// <summary>
/// Cuadros de diálogo (MessageBox) siempre traducidos al idioma activo.
/// Ningún formulario llama a <see cref="MessageBox"/> directamente con texto fijo.
/// </summary>
public static class Dialogs
{
    /// <summary>Muestra un mensaje informativo.</summary>
    /// <param name="owner">Ventana propietaria.</param>
    /// <param name="key">Clave del mensaje.</param>
    /// <param name="args">Argumentos del mensaje.</param>
    public static void Info(IWin32Window? owner, string key, params object[] args) =>
        MessageBox.Show(owner, Localizer.F(key, args), Localizer.T("Title_Info"), MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Muestra una advertencia.</summary>
    /// <param name="owner">Ventana propietaria.</param>
    /// <param name="key">Clave del mensaje.</param>
    /// <param name="args">Argumentos del mensaje.</param>
    public static void Warning(IWin32Window? owner, string key, params object[] args) =>
        MessageBox.Show(owner, Localizer.F(key, args), Localizer.T("Title_Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Pide confirmación Sí/No.</summary>
    /// <param name="owner">Ventana propietaria.</param>
    /// <param name="key">Clave del mensaje.</param>
    /// <param name="args">Argumentos del mensaje.</param>
    /// <returns><c>true</c> si el usuario eligió Sí.</returns>
    public static bool Confirm(IWin32Window? owner, string key, params object[] args) =>
        MessageBox.Show(owner, Localizer.F(key, args), Localizer.T("Title_Confirm"),
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>
    /// Muestra los errores de validación y marca los controles correspondientes con el <see cref="ErrorProvider"/>.
    /// </summary>
    /// <param name="owner">Ventana propietaria.</param>
    /// <param name="result">Errores de validación.</param>
    /// <param name="errorProvider">Proveedor de errores del formulario (opcional).</param>
    /// <param name="fieldControls">Mapa propiedad → control a marcar.</param>
    public static void Validation(
        IWin32Window? owner,
        ValidationResult result,
        ErrorProvider? errorProvider = null,
        IReadOnlyDictionary<string, Control>? fieldControls = null)
    {
        errorProvider?.Clear();
        if (errorProvider is not null && fieldControls is not null)
        {
            foreach (ValidationError error in result.Errors)
            {
                if (fieldControls.TryGetValue(error.Field, out Control? control))
                {
                    errorProvider.SetError(control, Localizer.F(error.MessageKey, error.Args));
                }
            }
        }

        MessageBox.Show(owner, Localizer.T("Msg_ValidationHeader") + Environment.NewLine + Environment.NewLine + Localizer.Describe(result),
            Localizer.T("Title_Validation"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>
    /// Muestra una excepción con un mensaje comprensible según su tipo.
    /// </summary>
    /// <param name="owner">Ventana propietaria.</param>
    /// <param name="exception">Excepción capturada.</param>
    /// <param name="errorProvider">Proveedor de errores (para validaciones).</param>
    /// <param name="fieldControls">Mapa propiedad → control.</param>
    public static void Error(
        IWin32Window? owner,
        Exception exception,
        ErrorProvider? errorProvider = null,
        IReadOnlyDictionary<string, Control>? fieldControls = null)
    {
        switch (exception)
        {
            case BusinessValidationException validation:
                Validation(owner, validation.Result, errorProvider, fieldControls);
                return;
            case SqlException sql:
                ShowError(owner, "Err_Database", sql.Message);
                return;
            case IOException or UnauthorizedAccessException:
                ShowError(owner, "Err_File", exception.Message);
                return;
            default:
                ShowError(owner, "Err_Unexpected", exception.Message);
                return;
        }
    }

    /// <summary>Muestra un error con la clave indicada.</summary>
    private static void ShowError(IWin32Window? owner, string key, params object[] args) =>
        MessageBox.Show(owner, Localizer.F(key, args), Localizer.T("Title_Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
}