using TallerMecanico.Data;
using TallerMecanico.Data.Repositories;
using TallerMecanico.Services.Business;
using TallerMecanico.Services.Csv;
using TallerMecanico.Services.Settings;

namespace TallerMecanico.UI.Infrastructure;

/// <summary>
/// Raíz de composición: crea una sola vez los repositorios y servicios y los entrega a los formularios.
/// Es el único lugar de la UI que conoce las implementaciones concretas de la capa de datos.
/// </summary>
public sealed class AppServices
{
    private AppServices(JsonSettingsService settings)
    {
        Settings = settings;

        // La cadena se lee en cada conexión: si se cambia en Configuración aplica de inmediato.
        ConnectionFactory = new SqlConnectionFactory(() => Settings.Current.ConnectionString);

        CustomerRepository customerRepository = new(ConnectionFactory);
        VehicleRepository vehicleRepository = new(ConnectionFactory);
        ServiceOrderRepository orderRepository = new(ConnectionFactory);

        Customers = new CustomerService(customerRepository, vehicleRepository);
        Catalog = new CatalogService(new CatalogRepository(ConnectionFactory));
        Orders = new ServiceOrderService(orderRepository, new TechnicianRepository(ConnectionFactory), Settings);
        Reports = new ReportService(orderRepository);
    }

    /// <summary>Configuración (appsettings.json).</summary>
    public JsonSettingsService Settings { get; }

    /// <summary>Fábrica de conexiones a SQL Server.</summary>
    public SqlConnectionFactory ConnectionFactory { get; }

    /// <summary>Clientes y vehículos.</summary>
    public CustomerService Customers { get; }

    /// <summary>Catálogo e importación CSV.</summary>
    public CatalogService Catalog { get; }

    /// <summary>Órdenes de servicio y agenda.</summary>
    public ServiceOrderService Orders { get; }

    /// <summary>Reportes.</summary>
    public ReportService Reports { get; }

    /// <summary>Exportación CSV.</summary>
    public CsvExportService CsvExport { get; } = new();

    /// <summary>
    /// Carga la configuración y construye los servicios.
    /// </summary>
    /// <returns>Servicios listos para usarse.</returns>
    public static AppServices Create()
    {
        JsonSettingsService settings = new(ResolveSettingsPath());
        settings.Load();
        return new AppServices(settings);
    }

    /// <summary>
    /// Usa el <c>appsettings.json</c> junto al ejecutable si la carpeta permite escritura;
    /// si la aplicación está instalada en una carpeta protegida (Archivos de programa), usa una copia en
    /// <c>%LocalAppData%\TallerMecanico</c> para que el administrador pueda guardar cambios sin permisos elevados.
    /// </summary>
    /// <returns>Ruta del archivo de configuración.</returns>
    private static string ResolveSettingsPath()
    {
        string localPath = Path.Combine(AppContext.BaseDirectory, JsonSettingsService.DefaultFileName);
        if (CanWrite(AppContext.BaseDirectory))
        {
            return localPath;
        }

        string userDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TallerMecanico");
        Directory.CreateDirectory(userDirectory);
        string userPath = Path.Combine(userDirectory, JsonSettingsService.DefaultFileName);
        if (!File.Exists(userPath) && File.Exists(localPath))
        {
            File.Copy(localPath, userPath);
        }

        return userPath;
    }

    /// <summary>Comprueba si se puede escribir en una carpeta creando un archivo temporal.</summary>
    private static bool CanWrite(string directory)
    {
        try
        {
            string probe = Path.Combine(directory, $".write_test_{Guid.NewGuid():N}");
            using (File.Create(probe, 1, FileOptions.DeleteOnClose))
            {
            }

            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
