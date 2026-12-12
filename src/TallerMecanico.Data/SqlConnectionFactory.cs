using Microsoft.Data.SqlClient;

namespace TallerMecanico.Data;

/// <summary>
/// Fábrica de conexiones a SQL Server. Centraliza la cadena de conexión leída de
/// <c>appsettings.json</c> para que ningún repositorio la conozca directamente.
/// </summary>
public sealed class SqlConnectionFactory
{
    /// <summary>Devuelve la cadena de conexión vigente, que puede cambiar desde la configuración.</summary>
    private readonly Func<string> _connectionStringProvider;

    /// <summary>
    /// Crea la fábrica con una cadena de conexión fija.
    /// </summary>
    /// <param name="connectionString">Cadena de conexión de Microsoft.Data.SqlClient.</param>
    /// <exception cref="ArgumentException">Si la cadena está vacía.</exception>
    public SqlConnectionFactory(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionStringProvider = () => connectionString;
    }

    /// <summary>
    /// Crea la fábrica con un proveedor de cadena de conexión: se consulta en cada apertura,
    /// así un cambio guardado en el panel de configuración aplica sin reiniciar la aplicación.
    /// </summary>
    /// <param name="connectionStringProvider">Función que devuelve la cadena vigente.</param>
    public SqlConnectionFactory(Func<string> connectionStringProvider)
    {
        ArgumentNullException.ThrowIfNull(connectionStringProvider);
        _connectionStringProvider = connectionStringProvider;
    }

    /// <summary>
    /// Crea y abre una conexión. El llamador es responsable de liberarla con <c>using</c>.
    /// </summary>
    /// <returns>Conexión abierta.</returns>
    public async Task<SqlConnection> OpenAsync()
    {
        SqlConnection connection = new(_connectionStringProvider());
        try
        {
            await connection.OpenAsync().ConfigureAwait(false);
            return connection;
        }
        catch
        {
            // Si la apertura falla, liberamos el objeto antes de propagar la excepción.
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>
    /// Verifica que el servidor y la base de datos sean accesibles.
    /// </summary>
    /// <returns><c>null</c> si la conexión es correcta; en otro caso el mensaje de error.</returns>
    public async Task<string?> TestConnectionAsync()
    {
        try
        {
            using SqlConnection connection = await OpenAsync().ConfigureAwait(false);
            using SqlCommand command = new("SELECT 1", connection);
            await command.ExecuteScalarAsync().ConfigureAwait(false);
            return null;
        }
        catch (SqlException ex)
        {
            return ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            return ex.Message;
        }
    }
}
