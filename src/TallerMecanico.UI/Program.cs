using TallerMecanico.UI.Forms;
using TallerMecanico.UI.Infrastructure;

namespace TallerMecanico.UI;

/// <summary>
/// Punto de entrada de la aplicación de escritorio.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Inicializa WinForms, lee <c>appsettings.json</c>, aplica el idioma por defecto
    /// y abre el tablero principal.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Ninguna excepción no controlada debe cerrar la aplicación sin explicación al usuario.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Dialogs.Error(null, e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                Dialogs.Error(null, ex);
            }
        };

        AppServices services = AppServices.Create();
        Localizer.CurrencyCode = services.Settings.Current.Currency;
        Localizer.SetLanguage(services.Settings.Current.DefaultLanguage);

        Application.Run(new MainForm(services));
    }
}
